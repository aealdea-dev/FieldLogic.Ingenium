# Ingenium Engine: PARA AI-Node Service

**Ingenium Engine** is a high-performance C# backend designed to implement the **PARA** (Projects, Areas, Resources, Archives) productivity framework with **Vector Intelligence**.

Unlike traditional note-taking backends, Ingenium treats information as a multi-dimensional graph. By utilizing **PostgreSQL** and the **pgvector** extension, every "Intelligence Node" is mapped into a 1536-dimensional vector space. This architecture enables the engine to perform semantic searches, automated content classification, and "hidden" relationship discovery between disparate pieces of data.

## 🚀 The Stack

* **Core:** .NET 10 Web API
* **Database:** PostgreSQL + pgvector extension
* **ORM:** Entity Framework Core (Npgsql)
* **Serialization:** System.Text.Json with Custom Helpers
* **Vector Specs:** 1536 Dimensions (Standardized for OpenAI/Llama embeddings)

---

## 🛠️ Infrastructure Setup: Vector DB

Getting a Vector Database operational in .NET 10 requires specific configuration to ensure the API and Database speak the same language.

### 1. Database Extension
The PostgreSQL instance must be prepared to handle vector math. Run this in your tool of choice (pgAdmin, psql, etc.):

    CREATE EXTENSION IF NOT EXISTS vector;

### 2. Modern Npgsql Data Source
Following the Npgsql 8.0+ standards, we transitioned away from global type mapping to a dedicated **DataSource** pattern. This explicitly configures the connection "pipe":
* **Vector Support:** Enabled via dataSourceBuilder.UseVector().
* **Dynamic JSON:** Enabled via dataSourceBuilder.EnableDynamicJson() to allow C# Dictionaries to map to PostgreSQL jsonb.

---

## 🔧 Troubleshooting & Architectural Hurdles

During development, we encountered and resolved several critical integration errors:

### 1. NMake & pgvector Compilation (Windows)
* **Problem:** Standard 'make' commands fail on Windows environments when attempting to install pgvector.
* **Solution:** Utilized the Visual Studio Developer Command Prompt and 'nmake' to compile the extension. Ensured the Postgres 'include' and 'lib' paths were correctly mapped in the environment variables.

### 2. The Deserialization "Ghost"
* **Problem:** System.NotSupportedException. The API could not transform a JSON array from a request into a Pgvector.Vector object because the type lacks a parameterless constructor.
* **Solution:** Authored a custom VectorJsonConverter. This helper manually intercepts the JSON float array and constructs the Vector object before it reaches the Controller.

### 3. The JSONB Type-Mismatch
* **Problem:** System.InvalidCastException. Npgsql refused to save the Metadata dictionary to the jsonb column.
* **Solution:** Opted into the NpgsqlDataSourceBuilder to provide explicit instructions for dynamic JSON serialization.

### 4. The EF Core Model Mapping
* **Problem:** System.InvalidOperationException. EF Core did not recognize the vector(1536) column type despite the driver being configured.
* **Solution:** Updated the DbContext registration with .UseNpgsql(dataSource, o => o.UseVector()) to ensure the internal EF Core model-builder recognizes the vector plugin.

---

## 📖 How to Run

1. **Clone the Repository**
2. **Configure Database:** Update the DefaultConnection in appsettings.json.
3. **Apply Migrations:**
   dotnet ef database update
4. **Launch the Engine:**
   dotnet run --project Ingenium.Api

---

## 🎯 Current Roadmap
* [x] CRUD Operations for Intelligence Nodes.
* [x] Custom Vector Serialization (JSON to C#).
* [x] Dynamic Metadata Support (JSONB).
* [ ] **Next:** Implementation of Cosine Similarity for Vector Search.

---

### ⚠️ A Note on Security
This project uses appsettings.Development.json for local environment variables. Ensure no sensitive connection strings or database credentials are pushed to public repositories.