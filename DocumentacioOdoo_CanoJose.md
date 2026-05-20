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

## Instal·lar Docker

Ubuntu:

```bash
sudo apt update
sudo apt install docker.io docker-compose-plugin -y
```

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