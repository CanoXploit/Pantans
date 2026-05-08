using Npgsql;
using EmbassamentClassLib; //Els models
using System.Text.Json.Serialization; // per utilitar el builder.Services

var builder = WebApplication.CreateBuilder(args);

//Configuració pels enums
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter());
});

var app = builder.Build();

//connection string del appsettings.json
var connectionstring = builder.Configuration.GetConnectionString("db");

//Endpoint 1, llistar tots els embassaments
app.MapGet("/estacions", () =>
{
    //llista per guardar tots els embassaments
    List<object> embassament = new();

    //obro la connexio a la bd
    using (NpgsqlConnection conn = new(connectionstring))
    {
        conn.Open();

        //query
        using (NpgsqlCommand comanda = new(
            "select m.id, m.estacio from \"Embassaments\" m",
            conn))
        {
            //execuio de la query
            using (var reader = comanda.ExecuteReader())
            {
                //llegeix totes les files
                while (reader.Read())
                {
                    embassament.Add(new
                    {
                        //guardem les dades seleccionades, GetOrdinal obté l'index de la columna pel nom
                        id = reader.GetInt32(reader.GetOrdinal("id")),
                        estacio = reader.GetString(reader.GetOrdinal("estacio"))
                    });
                }
            }
        }
    }

    return Results.Ok(embassament);
});

//Endpoint2, 3 ultimes metriques de dades de cada embassament
app.MapGet("/dades/{Id}",(int Id) =>
{
    //llista per guardar totes les dades dels embassaments
    List<object> DadesEmbassament = new();

    //obro la connexio a la bd
    using (NpgsqlConnection conn = new(connectionstring))
    {
        conn.Open();

        //query
        using (NpgsqlCommand comanda = new(
            "select m.id, m.dia, m.volum_embassat, m.percentatge_volum_embassat, "
            +"m.nivell_absolut, e.estacio from \"Medicions\" m join \"Embassaments\" "
            +"e on m.\"EmbassamentId\" = e.id where e.id = @id order by dia desc limit 3",
            conn))
        {
            //Parametre SQL pels ids
            comanda.Parameters.AddWithValue("@id", Id);

            //execuio de la query
            using (var reader = comanda.ExecuteReader())
            {
                //llegeix totes les files
                while (reader.Read())
                {
                    DadesEmbassament.Add(new
                    {
                        id = reader.GetInt32(reader.GetOrdinal("id")),
                        dia = reader.GetDateTime(reader.GetOrdinal("dia")),
                        volum_embassat = reader.GetDouble(reader.GetOrdinal("volum_embassat")),
                        percentatge_volum_embassat = reader.GetDouble(reader.GetOrdinal("percentatge_volum_embassat")),
                        nivell_absolut = reader.GetDouble(reader.GetOrdinal("nivell_absolut")),
                        Embassament = reader.GetString(reader.GetOrdinal("estacio"))

                    });
                }
            }
        }
    }

    return Results.Ok(DadesEmbassament);   
});

//Endpoint3, calcular el totalvolum d'aigua i el percentatge del volum embassat
app.MapGet("/dashboard", () =>
{
    double totalVolum = 0;
    double sumaPercentatges = 0;
    int totalPercentatges = 0;

    using (NpgsqlConnection conn = new(connectionstring))
    {
        conn.Open();

        using (NpgsqlCommand comanda = new(
            "select volum_embassat, percentatge_volum_embassat from \"Medicions\"",
            conn))
        {
            using (var reader = comanda.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (!reader.IsDBNull(reader.GetOrdinal("volum_embassat")))
                    {
                        totalVolum += reader.GetDouble(
                            reader.GetOrdinal("volum_embassat")
                        );
                    }

                    if (!reader.IsDBNull(reader.GetOrdinal("percentatge_volum_embassat")))
                    {
                        sumaPercentatges += reader.GetDouble(
                            reader.GetOrdinal("percentatge_volum_embassat")
                        );

                        totalPercentatges++;
                    }
                }
            }
        }
    }

    double percentatgeMitja = 0;

    if (totalPercentatges > 0)
    {
        percentatgeMitja = sumaPercentatges / totalPercentatges;
    }

    return Results.Ok(new
    {
        totalVolum,
        percentatgeMitja
    });
});

app.Run();
