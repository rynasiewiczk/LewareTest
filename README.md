# LewareTest

Blazor application with MySQL database and Azure OpenAI integration.

## Docker Setup

This project uses Docker Compose to run the application with all its dependencies.

### Prerequisites

- Docker Desktop installed and running
- .NET 10.0 SDK (for local development without Docker)

### Configuration

All sensitive configuration is stored in the `.env` file, which is **not committed to git**.

#### 1. Create `.env` file

Copy the example file and fill in your values:

```bash
cp .env.example .env
```

#### 2. Configure `.env` file

Edit `.env` and set the following variables:

```env
# MySQL Database Configuration
MYSQL_ROOT_PASSWORD=your_secure_password
MYSQL_DATABASE=AgentDb

# Azure OpenAI Configuration
AZURE_OPENAI_API_KEY=your_azure_openai_api_key
AZURE_OPENAI_ENDPOINT=your_azure_openai_endpoint
AZURE_OPENAI_DEPLOYMENT=your_azure_openai_deployment
```

**Important:** Never commit the `.env` file to version control!

### How It Works

The configuration flow:

1. **`.env` file** → Contains all sensitive credentials (gitignored)
2. **`docker-compose.yaml`** → Reads variables from `.env` using `${VARIABLE}` syntax
3. **Container environment variables** → Override empty values in `appsettings.json`

### Building and Running

#### Start the application:

```bash
docker-compose up
```

This will:
- Start MySQL database on port 3306
- Build and start the Blazor application on port 8080
- Wait for MySQL to be healthy before starting the app
- Automatically create the database and seed initial data

#### Rebuild after code changes:

```bash
docker-compose up --build
```

#### Stop the application:

```bash
docker-compose down
```

#### Stop and remove volumes (delete database data):

```bash
docker-compose down -v
```

### Access the Application

- **Blazor App:** http://localhost:8080
- **MySQL Database:** localhost:3306
  - User: `root`
  - Password: (from your `.env` file)
  - Database: `AgentDb`