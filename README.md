# LewareTest

Blazor application with Azure MySQL database and Azure OpenAI integration.

## Docker Setup

This project uses Docker Compose to run the application, configured to connect to Azure MySQL.

### Prerequisites

- Docker Desktop installed and running
- .NET 10.0 SDK (for local development without Docker)
- Azure MySQL Flexible Server instance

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
# Azure MySQL Database Configuration
MYSQL_HOST=your-server.mysql.database.azure.com
MYSQL_DATABASE=AgentDb
MYSQL_USER=your_username
MYSQL_ROOT_PASSWORD=your_password

# Azure OpenAI Configuration
AZURE_OPENAI_API_KEY=your_azure_openai_api_key
AZURE_OPENAI_ENDPOINT=https://your-region.api.cognitive.microsoft.com/
AZURE_OPENAI_DEPLOYMENT=your_deployment_name
```

### Database Configuration

This project is configured to use **Azure MySQL Flexible Server** with SSL encryption.

#### Azure MySQL Requirements:
- SSL connection is enforced (configured in `Program.cs`)
- Ensure your Azure MySQL firewall allows connections from your IP address
- The database `AgentDb` will be created automatically if it doesn't exist
- Sample products are seeded on first run

#### Local MySQL (Optional):
If you want to use a local MySQL instance for development, uncomment the `mysql-db` service in `docker-compose.yaml` and update the `MYSQL_HOST` in your `.env` file to `mysql-db`.

### How It Works

The configuration flow:

1. **`.env` file** → Contains all sensitive credentials (gitignored)
2. **`docker-compose.yaml`** → Reads variables from `.env` using `${VARIABLE}` syntax
3. **Container environment variables** → Passed to the application
4. **Program.cs** → Builds connection string with SSL support for Azure MySQL

### Building and Running

#### Start the application:

```bash
docker-compose up
```

This will:
- Build and start the Blazor application on port 8080
- Connect to Azure MySQL using SSL
- Automatically create the database schema if needed
- Seed 10 sample products on first run

### Access the Application

- **Blazor App:** http://localhost:8080
- **Azure MySQL Database:** Managed in Azure Portal
  - Host: (from your `.env` file)
  - User: (from your `.env` file)
  - Database: `AgentDb`