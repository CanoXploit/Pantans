using Npgsql;

namespace MVCEmbassaments.Endpoints;

//Aqui definim tots els endpoints de la API
public static class EstacionsEndpoints
{
    public static void MapEstacionsEndpoints(
        this WebApplication app,
        string connectionstring)
    {
        // Endpoint 1
        //Retorna tots els emabassaments
        app.MapGet("/api/estacions", () =>
        {
            List<object> embassaments = new();

            using (NpgsqlConnection conn =
                   new(connectionstring))
            {
                conn.Open();

                using (NpgsqlCommand comanda = new(
                    "select m.\"Id\", m.\"Estacio\" from \"Embassaments\" m",
                    conn))
                {
                    using (var reader = comanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            embassaments.Add(new
                            {
                                id = reader.GetInt32(
                                    reader.GetOrdinal("Id")),

                                estacio = reader.GetString(
                                    reader.GetOrdinal("Estacio"))
                            });
                        }
                    }
                }
            }

            return Results.Ok(embassaments);
        });


        // Endpoint 2
        // Retorna les ultimes tres medicions d'un embassament concret
        app.MapGet("/api/dades/{Id}", (int Id) =>
        {
            List<object> dadesEmbassament = new();

            using (NpgsqlConnection conn =
                   new(connectionstring))
            {
                conn.Open();

                using (NpgsqlCommand comanda = new(
                    "select m.\"Id\", m.\"Dia\", m.\"Volum_embassat\", "
                    + "m.\"Percentatge_volum_embassat\", "
                    + "m.\"Nivell_absolut\", e.\"Estacio\" "
                    + "from \"Medicions\" m "
                    + "join \"Embassaments\" e "
                    + "on m.\"EmbassamentId\" = e.\"Id\" "
                    + "where e.\"Id\" = @id "
                    + "order by m.\"Dia\" desc limit 3",
                    conn))
                {
                    comanda.Parameters.AddWithValue("@id", Id);

                    using (var reader = comanda.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dadesEmbassament.Add(new
                            {
                                id = reader.GetInt32(
                                    reader.GetOrdinal("Id")),

                                dia = reader.GetDateTime(
                                    reader.GetOrdinal("Dia")),

                                volum_embassat = reader.GetDouble(
                                    reader.GetOrdinal("Volum_embassat")),

                                percentatge_volum_embassat =
                                    reader.GetDouble(
                                        reader.GetOrdinal(
                                            "Percentatge_volum_embassat")),

                                nivell_absolut = reader.GetDouble(
                                    reader.GetOrdinal("Nivell_absolut")),

                                embassament = reader.GetString(
                                    reader.GetOrdinal("Estacio"))
                            });
                        }
                    }
                }
            }

            return Results.Ok(dadesEmbassament);
        });
    }
}