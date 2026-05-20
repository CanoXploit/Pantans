# Documentació pantans - Jose Cano

# Primera part

Per començar el projecte, primer crearem una aplicació de consola anomenada `Implementacio`, encarregada del procés ETL de càrrega de dades.

Aquesta aplicació ens servirà per:

- llegir el fitxer `.csv`
- processar totes les files
- validar duplicats
- crear embassaments si no existeixen
- inserir les medicions a la base de dades

## Lectura del CSV

Per llegir el fitxer CSV utilitzarem la llibreria `CsvHelper`, ja que ens facilita:

- la lectura automàtica de fitxers CSV
- la conversió de cada fila a objectes C#
- la gestió de dates i decimals

Utilitzarem:

```csharp
using CsvHelper;
```

També utilitzarem la cultura invariant:

```csharp
CultureInfo.InvariantCulture
```

Això ens permetrà interpretar correctament els decimals amb punt (`.`).

## Funcionament de l'importador

L’aplicació farà el següent:

1. Obrir el fitxer `datos.csv`
2. Llegir totes les files
3. Comprovar si el `CsvId` ja existeix
4. Buscar l’embassament
5. Si no existeix, crear-lo
6. Crear la medició
7. Guardar les dades a PostgreSQL

Per evitar duplicats carregarem tots els `CsvId` a memòria utilitzant un `HashSet`.

```csharp
var csvIdsExistentes =
    db.Medicions
    .Select(m => m.CsvId)
    .ToHashSet();
```

D’aquesta manera podrem fer comprovacions molt ràpidament.

---

# Segona part

# Class Library - EmbassamentsDB

Crearem una `class library` anomenada `EmbassamentsDB`.

Aquesta llibreria contindrà:

- les entitats
- el `DbContext`
- la configuració de la base de dades

L’objectiu serà reutilitzar el mateix model tant a:

- l’importador
- l’API
- el MVC

## Entitats

## Embassament.cs

Aquesta entitat representarà la taula dels embassaments.

Contindrà:

- `Id`
- `Estacio`

Cada embassament podrà tenir múltiples medicions.

## Medicio.cs

Representarà les dades històriques dels embassaments.

Contindrà:

- `Dia`
- `Volum_embassat`
- `Percentatge_volum_embassat`
- `Nivell_absolut`
- `CsvId`
- `EmbassamentId`

## Relació entre taules

La relació serà:

```text
Embassament 1 ----- N Medicio
```

Això significa que:

- un embassament pot tenir moltes medicions
- cada medició només pertany a un embassament

## DbContext

El fitxer `EmbassamentConquesCtx.cs` heretarà de:

```csharp
DbContext
```

Dins del context definirem:

```csharp
DbSet<Embassament>
DbSet<Medicio>
```

També configurarem:

- la connexió a PostgreSQL
- les claus primàries
- les relacions
- les restriccions

## EnsureCreated

Per generar automàticament la base de dades utilitzarem:

```csharp
db.Database.EnsureCreated();
```

No utilitzarem migracions perquè el projecte és petit i encara està en desenvolupament.

## Solution

Per organitzar els projectes crearem una `solution`.

```bash
dotnet new sln
```

I afegirem els projectes:

```bash
dotnet sln add Implementacio
dotnet sln add EmbassamentsDB
```

Això ens permetrà compartir la mateixa llibreria entre tots els projectes.

---

# Tercera part

# API REST

Crearem una API REST utilitzant Minimal APIs de .NET.

Aquesta API ens permetrà consultar les dades dels embassaments.

## Endpoints implementats

## Llistat d’estacions

Endpoint:

```text
/api/estacions
```

Retornarà totes les estacions disponibles.

## Dades d’una estació

Endpoint:

```text
/api/estacions/{id}
```

Retornarà:

- última data disponible
- nivell absolut
- percentatge embassat
- volum embassat

## Consultes LINQ

Per obtenir les dades utilitzarem LINQ amb Entity Framework.

Exemple:

```csharp
db.Medicions
.OrderByDescending(m => m.Dia)
.FirstOrDefault()
```

## Avantatges de Minimal APIs

Utilitzarem Minimal APIs perquè:

- necessiten menys configuració
- són més simples
- generen menys codi
- són ideals per APIs petites

---

# Quarta part

# Aplicació MVC

Crearem una aplicació MVC per mostrar les dades als usuaris.

El projecte contindrà:

- Models
- Views
- Controllers

També reutilitzarà la class library `EmbassamentsDB`.

## Controllers

Els controladors s’encarregaran de:

- fer consultes LINQ
- preparar dades
- enviar informació a les vistes

## Views

Les views `.cshtml` mostraran informació HTML dinàmica.

Crearem vistes per:

- Dashboard
- Llistat d’estacions
- Detall d’embassament

## Dashboard

El dashboard mostrarà:

- volum total embassat
- percentatge total
- resum general

## Llistat d’estacions

Mostrarem una taula amb totes les estacions disponibles.

Cada estació tindrà un enllaç al detall.

## Vista detall embassament

Mostrarem:

- dades actuals
- historial de medicions
- taula cronològica

## ViewModels

Utilitzarem `ViewModels` per no enviar directament les entitats a les vistes.

Això ens permetrà:

- separar persistència i presentació
- enviar només les dades necessàries
- mantenir millor el codi

---

# Cinquena part

# Fusió MVC + API

Finalment integrarem l’API dins del mateix projecte MVC.

En comptes de tenir:

- un servidor MVC
- un servidor API

ho tindrem tot dins de la mateixa aplicació.

## Organització dels endpoints

Crearem una carpeta:

```text
Endpoints/
```

Dins tindrem:

```text
EstacionsEndpoints.cs
```

## Program.cs

Registrarem els endpoints des del `Program.cs`.

```csharp
app.MapEstacionsEndpoints(connectionstring!);
```

## Prefix `/api`

Totes les APIs utilitzaran el prefix:

```text
/api/
```

Exemple:

```text
/api/estacions
```

Això evitarà conflictes amb les rutes MVC.

## Avantatges

Aquest sistema ens permetrà:

- tenir una sola aplicació
- reutilitzar serveis
- simplificar el desplegament
- compartir configuracions

---

# Sisena part

# Swagger

Afegirem Swagger per provar i documentar les APIs.

## Configuració

Afegirem:

```csharp
builder.Services.AddSwaggerGen();
```

I en desenvolupament:

```csharp
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
```

## Avantatges de Swagger

Swagger ens permetrà:

- provar endpoints
- veure documentació automàtica
- enviar peticions HTTP
- comprovar respostes JSON

---
# Procediment emmagatzemat

# Inserir_Medicio

Per evitar inserir dades incorrectes a la base de dades, crearem un procediment emmagatzemat anomenat:

```sql
Inserir_Medicio
```

Aquest procediment estarà programat en `PL/pgSQL` i centralitzarà totes les validacions abans d’inserir una nova medició.

L’objectiu serà assegurar que:

- no existeixin dades duplicades
- les dades siguin coherents
- els valors siguin vàlids
- no s’introdueixin errors a la base de dades

---

# Paràmetres del procediment

El procediment rebrà els següents paràmetres:

| Paràmetre | Descripció |
|---|---|
| `p_dia` | Data de la medició |
| `p_embassament_id` | Identificador de l’embassament |
| `p_nivell` | Nivell absolut de l’aigua |
| `p_percentatge` | Percentatge de volum embassat |
| `p_volum` | Volum embassat |
| `p_csv_id` | Identificador únic del CSV |

---

# Variables internes

Dins del procediment utilitzarem diverses variables auxiliars.

## v_ultima

```sql
v_ultima RECORD;
```

Guardarà l’última medició registrada de l’embassament.

---

## v_variacio

```sql
v_variacio NUMERIC;
```

Guardarà el càlcul de variació entre medicions.

---

## v_capacitat_estimada

```sql
v_capacitat_estimada NUMERIC;
```

Guardarà la capacitat estimada de l’embassament segons dades anteriors.

---

## v_capacitat_nova

```sql
v_capacitat_nova NUMERIC;
```

Guardarà la capacitat calculada amb les noves dades.

---

# Validacions implementades

El procediment farà múltiples comprovacions abans d’inserir dades.

---

# Comprovació d’existència de l’embassament

Primer comprovarem que l’embassament existeixi:

```sql
IF NOT EXISTS (
    SELECT 1
    FROM "Embassaments"
    WHERE "Id" = p_embassament_id
)
```

Si no existeix, retornarem:

```sql
RETURN 'ERROR: L''embassament no existeix';
```

---

# Control de duplicats

També comprovarem que no existeixi una medició pel mateix embassament i el mateix dia.

```sql
IF EXISTS (
    SELECT 1
    FROM "Medicions"
    WHERE "EmbassamentId" = p_embassament_id
    AND "Dia" = p_dia
)
```

Si ja existeix:

```sql
RETURN 'ERROR: Ja existeix una medició per aquest dia';
```

---

# Validació de dates

Validarem:

- que la data no sigui futura
- que la data no sigui massa antiga

## Data futura

```sql
IF p_dia > CURRENT_DATE THEN
```

Si es compleix:

```sql
RETURN 'ERROR: La data no pot ser futura';
```

---

## Data massa antiga

```sql
IF p_dia < DATE '2000-01-01' THEN
```

Si es compleix:

```sql
RETURN 'ERROR: La data és massa antiga';
```

---

# Validació de percentatge

Comprovarem que el percentatge estigui entre 0 i 100.

```sql
IF p_percentatge < 0 OR p_percentatge > 100 THEN
```

Si no és correcte:

```sql
RETURN 'ERROR: El percentatge ha d''estar entre 0 i 100';
```

---

# Validació del volum

El volum embassat no podrà ser negatiu.

```sql
IF p_volum < 0 THEN
```

Si és incorrecte:

```sql
RETURN 'ERROR: El volum no pot ser negatiu';
```

---

# Validació del nivell absolut

El nivell absolut haurà de ser positiu.

```sql
IF p_nivell <= 0 THEN
```

Si és incorrecte:

```sql
RETURN 'ERROR: El nivell absolut ha de ser positiu';
```

---

# Obtenció de l’última medició

Buscarem l’última medició disponible abans de la nova data.

```sql
SELECT *
INTO v_ultima
FROM "Medicions"
WHERE "EmbassamentId" = p_embassament_id
AND "Dia" < p_dia
ORDER BY "Dia" DESC
LIMIT 1;
```

Això ens permetrà comparar dades anteriors amb les noves.

---

# Validació de variacions

## Variació superior al 50% en menys d’un mes

Si entre dues medicions hi ha menys de 30 dies:

```sql
IF (p_dia - v_ultima."Dia") <= 30 THEN
```

calcularem la variació:

```sql
v_variacio :=
    ABS(p_volum - v_ultima."Volum_embassat")
    / v_ultima."Volum_embassat";
```

Si supera el 50%:

```sql
RETURN 'ERROR: Variació superior al 50% en menys d''1 mes';
```

---

# Variació superior al 75% en menys de 3 mesos

També comprovarem si la variació supera el 75% en menys de 90 dies.

```sql
IF (p_dia - v_ultima."Dia") <= 90 THEN
```

Si supera el límit:

```sql
RETURN 'ERROR: Variació superior al 75% en menys de 3 mesos';
```

---

# Control de coherència de dades

Calcularem una capacitat estimada segons dades anteriors.

```sql
("Volum_embassat" * 100.0)
/
NULLIF("Percentatge_volum_embassat", 0)
```

Després calcularem la nova capacitat amb les dades actuals.

```sql
(p_volum * 100.0)
/
NULLIF(p_percentatge, 0)
```

Si la diferència supera el 10%:

```sql
RETURN 'ERROR: Percentatge i volum incoherents';
```

Això permet detectar dades incorrectes o inconsistents.

---

# Inserció final

Si totes les validacions són correctes, inserirem la nova medició.

```sql
INSERT INTO "Medicions"
```

Guardarem:

- la data
- el volum
- el percentatge
- el nivell absolut
- l’identificador de l’embassament
- el CsvId

Finalment retornarem:

```sql
RETURN 'OK: Medició inserida correctament';
```

---

# Control d’errors

El procediment també incorpora un bloc `EXCEPTION` per capturar errors inesperats.

```sql
EXCEPTION
    WHEN OTHERS THEN
```

Si es produeix qualsevol error, retornarà:

```sql
RETURN 'ERROR inesperat: ' || SQLERRM;
```

Això ajuda a detectar problemes durant l’execució del procediment.

---

# Avantatges del procediment emmagatzemat

Aquest sistema ens permetrà:

- centralitzar validacions
- evitar dades incorrectes
- reduir errors
- protegir la integritat de la base de dades
- reutilitzar la mateixa lògica des de qualsevol aplicació
- millorar el manteniment del sistema

---

# Codi complet

```sql
CREATE OR REPLACE FUNCTION Inserir_Medicio(
    p_dia DATE,
    p_embassament_id INT,
    p_nivell NUMERIC(10,2),
    p_percentatge NUMERIC(5,2),
    p_volum NUMERIC(10,2),
    p_csv_id TEXT
)
RETURNS TEXT
LANGUAGE plpgsql
AS $$
DECLARE
    v_ultima RECORD;
    v_variacio NUMERIC;
    v_capacitat_estimada NUMERIC;
    v_capacitat_nova NUMERIC;

BEGIN

    IF NOT EXISTS (
        SELECT 1
        FROM "Embassaments"
        WHERE "Id" = p_embassament_id
    ) THEN
        RETURN 'ERROR: L''embassament no existeix';
    END IF;

    IF EXISTS (
        SELECT 1
        FROM "Medicions"
        WHERE "EmbassamentId" = p_embassament_id
        AND "Dia" = p_dia
    ) THEN
        RETURN 'ERROR: Ja existeix una medició per aquest dia';
    END IF;

    IF p_dia > CURRENT_DATE THEN
        RETURN 'ERROR: La data no pot ser futura';
    END IF;

    IF p_dia < DATE '2000-01-01' THEN
        RETURN 'ERROR: La data és massa antiga';
    END IF;

    IF p_percentatge < 0 OR p_percentatge > 100 THEN
        RETURN 'ERROR: El percentatge ha d''estar entre 0 i 100';
    END IF;

    IF p_volum < 0 THEN
        RETURN 'ERROR: El volum no pot ser negatiu';
    END IF;

    IF p_nivell <= 0 THEN
        RETURN 'ERROR: El nivell absolut ha de ser positiu';
    END IF;

    SELECT *
    INTO v_ultima
    FROM "Medicions"
    WHERE "EmbassamentId" = p_embassament_id
    AND "Dia" < p_dia
    ORDER BY "Dia" DESC
    LIMIT 1;

    IF FOUND THEN

        IF (p_dia - v_ultima."Dia") <= 30 THEN

            IF v_ultima."Volum_embassat" > 0 THEN

                v_variacio :=
                    ABS(p_volum - v_ultima."Volum_embassat")
                    / v_ultima."Volum_embassat";

                IF v_variacio > 0.5 THEN
                    RETURN 'ERROR: Variació superior al 50% en menys d''1 mes';
                END IF;

            END IF;

        END IF;

        IF (p_dia - v_ultima."Dia") <= 90 THEN

            IF v_ultima."Volum_embassat" > 0 THEN

                v_variacio :=
                    ABS(p_volum - v_ultima."Volum_embassat")
                    / v_ultima."Volum_embassat";

                IF v_variacio > 0.75 THEN
                    RETURN 'ERROR: Variació superior al 75% en menys de 3 mesos';
                END IF;

            END IF;

        END IF;

    END IF;

    SELECT
        ("Volum_embassat" * 100.0)
        / NULLIF("Percentatge_volum_embassat", 0)
    INTO v_capacitat_estimada
    FROM "Medicions"
    WHERE "EmbassamentId" = p_embassament_id
    AND "Percentatge_volum_embassat" > 0
    ORDER BY "Dia" DESC
    LIMIT 1;

    IF v_capacitat_estimada IS NOT NULL THEN

        v_capacitat_nova :=
            (p_volum * 100.0)
            / NULLIF(p_percentatge, 0);

        IF ABS(v_capacitat_nova - v_capacitat_estimada)
           / v_capacitat_estimada > 0.10 THEN

            RETURN 'ERROR: Percentatge i volum incoherents';

        END IF;

    END IF;

    INSERT INTO "Medicions" (
        "Dia",
        "Volum_embassat",
        "Percentatge_volum_embassat",
        "Nivell_absolut",
        "EmbassamentId",
        "CsvId"
    )
    VALUES (
        p_dia,
        p_volum,
        p_percentatge,
        p_nivell,
        p_embassament_id,
        p_csv_id
    );

    RETURN 'OK: Medició inserida correctament';

EXCEPTION
    WHEN OTHERS THEN
        RETURN 'ERROR inesperat: ' || SQLERRM;

END;
$$;
```
---

# Sistemes empresarials

# Odoo amb Docker

En aquesta part muntarem un sistema complet amb Docker format per:

- un contenidor PostgreSQL
- un contenidor Odoo
- una xarxa interna
- persistència amb volums
- desplegament amb Docker Compose

L’objectiu serà tenir un sistema funcional on Odoo pugui connectar-se correctament a PostgreSQL.

---

# Primera part - Muntatge manual del sistema

## Creació de la xarxa interna

Primer crearem una xarxa Docker perquè els contenidors es puguin comunicar entre ells.

```bash
docker network create jose_network
```

Aquesta xarxa ens permetrà:

- comunicar contenidors internament
- evitar utilitzar `--link`
- resoldre serveis pel nom del contenidor

Podrem comprovar les xarxes amb:

```bash
docker network ls
```

---

# Creació dels volums de persistència

Crearem dos volums Docker:

```bash
docker volume create cano_db
docker volume create cano_web
```

## cano_db

Aquest volum guardarà:

- bases de dades
- taules
- configuracions de PostgreSQL

## cano_web

Aquest volum guardarà:

- fitxers d’Odoo
- configuracions
- dades persistents

Podrem veure els volums amb:

```bash
docker volume ls
```

---

# Execució manual de PostgreSQL

Executarem PostgreSQL amb:

```bash
docker run -d \
  --name db \
  --network jose_network \
  -e POSTGRES_USER=odoo \
  -e POSTGRES_PASSWORD=odoo \
  -e POSTGRES_DB=postgres \
  -v cano_db:/var/lib/postgresql/data \
  postgres:15
```

## Explicació dels paràmetres

### `docker run`

Crea i executa un contenidor.

### `-d`

Executa el contenidor en segon pla.

### `--name db`

Assigna el nom `db`.

### `--network jose_network`

Connecta el contenidor a la xarxa interna.

### `-e POSTGRES_USER=odoo`

Defineix l’usuari de PostgreSQL.

### `-e POSTGRES_PASSWORD=odoo`

Defineix la contrasenya.

### `-e POSTGRES_DB=postgres`

Defineix la base de dades inicial.

### `-v cano_db:/var/lib/postgresql/data`

Munta el volum persistent.

### `postgres:15`

Utilitza PostgreSQL 15.

---

# Execució manual d’Odoo

Executarem Odoo amb:

```bash
docker run -d \
  --name odoo \
  --network jose_network \
  -p 8069:8069 \
  -v cano_web:/var/lib/odoo \
  -e HOST=db \
  -e USER=odoo \
  -e PASSWORD=odoo \
  odoo
```

## Explicació dels paràmetres

### `--network jose_network`

Connecta Odoo a la mateixa xarxa que PostgreSQL.

### `-p 8069:8069`

Exposa el port 8069.

### `-v cano_web:/var/lib/odoo`

Munta el volum persistent d’Odoo.

### `-e HOST=db`

Indica el servidor PostgreSQL.

### `-e USER=odoo`

Defineix l’usuari de PostgreSQL.

### `-e PASSWORD=odoo`

Defineix la contrasenya de PostgreSQL.

---

# Verificació dels contenidors

Podrem comprovar els contenidors amb:

```bash
docker ps
```

També podrem veure els logs:

```bash
docker logs db
docker logs odoo
```

---

# Verificació de la connexió

Per comprovar que Odoo i PostgreSQL treballen conjuntament verificarem:

- que Odoo arrenca correctament
- que no hi ha errors de connexió
- que es pot crear la base de dades
- que es pot accedir al panell web

---

# Inicialització d’Odoo

Accedirem a:

```text
http://localhost:8069
```

I configurarem:

- nom de la base de dades
- usuari administrador
- contrasenya
- idioma

![Inicialització Odoo](CapturesDePantalla/Odoo/inicialitzacioOdoo.png)

---

# Instal·lació de mòduls

Instal·larem:

- Vendes
- Facturació

![Instal·lació mòduls](CapturesDePantalla/Odoo/instalacioModuls.png)

---

# Creació de dades de prova

Crearem el client:

```text
Cendrassos
```

![Client Cendrassos](CapturesDePantalla/Odoo/creacioCendrassos.png)

---

# Creació d’una factura

Crearem una factura pels serveis realitzats al projecte.

![Factura Cendrassos](CapturesDePantalla/Odoo/facturaCendrassos.png)

---

# Comprovació de persistència

Per comprovar la persistència eliminarem els contenidors:

```bash
docker rm -f db odoo
```

I els tornarem a crear.

Les dades continuaran existint gràcies als volums Docker.

Això demostrarà que:

- PostgreSQL conserva les dades
- Odoo conserva la configuració
- la informació no depèn del contenidor

---

# Segona part - Docker Compose

# docker-compose.yml

```yaml
services:

  db:
    image: postgres:15
    container_name: db

    environment:
      POSTGRES_USER: odoo
      POSTGRES_PASSWORD: odoo
      POSTGRES_DB: postgres

    volumes:
      - cano_db:/var/lib/postgresql/data

    networks:
      - jose_network

    healthcheck:
      test: ["CMD-SHELL", "pg_isready -U odoo"]
      interval: 10s
      timeout: 5s
      retries: 5

  odoo:
    image: odoo
    container_name: odoo

    depends_on:
      db:
        condition: service_healthy

    ports:
      - "8069:8069"

    environment:
      HOST: db
      USER: odoo
      PASSWORD: odoo

    volumes:
      - cano_web:/var/lib/odoo

    networks:
      - jose_network

networks:
  jose_network:

volumes:
  cano_db:
    external: true

  cano_web:
    external: true
```

---

# Explicació del Docker Compose

## services

Defineix els serveis del sistema.

## db

Servei PostgreSQL.

## image

Defineix la imatge Docker.

## environment

Configura les variables de PostgreSQL.

## volumes

Munta el volum persistent.

## networks

Connecta el servei a la xarxa interna.

## healthcheck

Comprova que PostgreSQL està preparat abans d’iniciar Odoo.

---

## odoo

Servei Odoo.

## depends_on

Fa que Odoo depengui de PostgreSQL.

Amb `service_healthy`, Odoo esperarà fins que PostgreSQL estigui preparat.

## ports

Exposa el port 8069.

## environment

Configura la connexió amb PostgreSQL.

## volumes

Munta el volum persistent d’Odoo.

---

# Xarxes

## jose_network

Xarxa interna entre contenidors.

---

# Volums

## cano_db

Volum persistent de PostgreSQL.

## cano_web

Volum persistent d’Odoo.

## external: true

Indica que els volums ja existeixen.

Això evita perdre dades.

---

# Execució del Docker Compose

Per iniciar el sistema:

```bash
docker compose up -d
```

Per aturar-lo:

```bash
docker compose down
```

Per veure els contenidors:

```bash
docker ps
```

---

# Manual de desplegament

## Crear volums

```bash
docker volume create cano_db
docker volume create cano_web
```

## Arrencar sistema

```bash
docker compose up -d
```

## Verificar funcionament

```bash
docker ps
docker logs odoo
```

## Accedir a Odoo

```text
http://IP_SERVIDOR:8069
```

---

# Manual bàsic d’ús d’Odoo

## Accedir a Odoo

Entrarem a:

```text
http://localhost:8069
```

Introduirem:

- usuari administrador
- contrasenya

---

# Crear clients

Anirem a:

```text
Vendes → Clients
```

I crearem un nou client.

---

# Crear factures

Anirem a:

```text
Facturació → Factures
```

Crearem:

- client
- servei
- import
- validació

---

# Mòduls instal·lats

Instal·larem:

- Vendes
- Facturació

---
# Desplegament del projecte a AWS

# Arquitectura utilitzada

S’ha utilitzat la següent arquitectura:

```txt
Usuari
   ↓
ASP.NET MVC (EC2 Ubuntu)
   ↓
PostgreSQL (AWS RDS)
```

Tecnologies utilitzades:

- ASP.NET Core MVC
- Entity Framework Core
- PostgreSQL
- AWS
- Ubuntu Server

---

# 1. Creació de la base de dades PostgreSQL

Primer s’ha creat una instància PostgreSQL utilitzant el servei RDS d’AWS.

Durant la configuració:

- motor PostgreSQL
- accés públic activat
- usuari administrador
- configuració Free Tier

![Creació base de dades](CapturesDePantalla/AWS/creacioBaseDeDades.png)

---

# 2. Configuració de les regles de la base de dades

Per permetre que la màquina EC2 es pugui connectar a PostgreSQL, s’ha configurat el Security Group de la base de dades.

S’ha obert el port:

```txt
5432
```

Protocol:

```txt
TCP
```

Això permet connexions remotes a PostgreSQL.

![Regles base de dades](CapturesDePantalla/AWS/relgesGrupBaseDeDades.png)

---

# 3. Creació de la instància EC2

Posteriorment s’ha creat una instància EC2 amb Ubuntu Server.

Configuració utilitzada:

- Ubuntu Server
- tipus t2.micro
- accés SSH
- IP pública

![Creació instància](CapturesDePantalla/AWS/creacioInstancia.png)

---

# 4. Configuració de les regles de la instància

S’han configurat les regles de seguretat de la instància EC2 per permetre:

| Servei | Port |
|---|---|
| SSH | 22 |
| HTTP | 80 |
| ASP.NET MVC | 5000 |

Això permet accedir remotament a l’aplicació web.

![Regles instància](CapturesDePantalla/AWS/reglesInstancia.png)

---

# 5. Publicació de l’aplicació MVC

L’aplicació MVC s’ha publicat utilitzant:

```bash
dotnet publish -c Release
```

Aquesta comanda genera els fitxers necessaris dins de:

```txt
bin/Release/net8.0/publish/
```

---

# 6. Compartir els fitxers amb Ubuntu

Els fitxers publicats s’han copiat a la instància Ubuntu mitjançant `scp`.

Exemple:

```bash
scp -i clau.pem -r publish/* ubuntu@IP:/home/ubuntu/app
```

![Compartir release](CapturesDePantalla/AWS/compartirReleaseAmbUbuntu.png)

---

# 7. Execució de l’aplicació MVC

Un cop copiats els fitxers, s’ha executat l’aplicació amb:

```bash
dotnet MVCEmbassaments.dll --urls=http://0.0.0.0:5000
```

És important utilitzar:

```txt
0.0.0.0
```

per permetre connexions externes.

Quan l’aplicació arrenca correctament apareix:

```txt
Now listening on: http://0.0.0.0:5000
```

![Execució MVC](CapturesDePantalla/AWS/execucioMVC.png)
 
---

# 8. Funcionament final

Finalment, l’aplicació queda accessible des del navegador utilitzant la IP pública de la instància EC2.

Exemple:

```txt
http://IP_PUBLICA:5000
```

L’aplicació funciona correctament i es connecta a PostgreSQL allotjat a AWS RDS.

![Funcionament final](CapturesDePantalla/AWS/capturaFuncionament.png)

---
# Conclusions

Aquest projecte ens haurà permès treballar:

- Entity Framework
- PostgreSQL
- LINQ
- Minimal APIs
- MVC
- ETL
- Docker
- Docker Compose
- Swagger
- Procediments emmagatzemats
- Odoo

També haurem treballat:

- separació en capes
- reutilització de codi
- desplegament de serveis
- persistència amb Docker
- arquitectura .NET
- tractament de dades realsx