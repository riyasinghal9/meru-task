# File Ingestion and Processing System

A comprehensive file ingestion and processing system built with .NET Web API, Angular frontend, and a background processing console application. The system supports CSV, XLSX, and JSON file uploads with schema-based field mapping and asynchronous processing.

## 🏗️ Architecture Overview

The system follows a clean architecture pattern with clear separation of concerns:

```
FileIngestionSystem/
├── Backend/                 # .NET Web API
│   ├── Controllers/         # API endpoints
│   ├── Models/             # Entity models
│   ├── Services/           # Business logic
│   ├── Data/              # Database context
│   └── DTOs/              # Data transfer objects
├── Frontend/               # Web frontend
│   └── file-ingestion-frontend/
│       ├── index.html      # Main application
│       └── app.js         # Frontend logic
└── BackgroundProcessor/    # Console application
    ├── Services/          # Processing services
    └── Models/           # DTOs for API communication
```

## 🚀 Features

### Frontend (Web Interface)
- **File Upload**: Drag-and-drop or browse file upload with progress tracking
- **Schema Management**: Create, edit, and delete data schemas with field definitions
- **Field Mapping**: Map uploaded file columns to schema fields
- **File Tracking**: View all uploaded files with status and error details
- **Real-time Status**: Monitor file processing status (Pending, Processing, Completed, Failed)
- **Responsive Design**: Modern Bootstrap-based UI with mobile support

### Backend (Web API)
- **RESTful API**: Complete CRUD operations for schemas and files
- **File Storage**: Secure file storage with unique naming to prevent conflicts
- **Validation**: Comprehensive input validation and sanitization
- **Error Handling**: Detailed error logging and user-friendly error messages
- **CORS Support**: Configured for frontend integration

### Background Processor
- **Asynchronous Processing**: Polls for pending files and processes them in the background
- **Multi-format Support**: Handles CSV, XLSX, and JSON files
- **Field Mapping**: Applies user-defined field mappings during processing
- **Status Updates**: Updates file status via API calls
- **Error Recovery**: Robust error handling with detailed logging

## 🛠️ Technology Stack

| Layer | Technology |
|-------|------------|
| Frontend | HTML5, CSS3, JavaScript, Bootstrap 5 |
| Backend API | .NET 8, ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Database | SQL Server (LocalDB) |
| File Processing | CsvHelper, EPPlus |
| Background Processing | .NET Console Application |

## 📋 Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB is acceptable)
- Node.js (for frontend development server)
- Git

## 🔧 Setup Instructions

### 1. Clone the Repository

```bash
git clone <repository-url>
cd FileIngestionSystem
```

### 2. Backend Setup

```bash
cd Backend

# Restore packages
dotnet restore

# Update database connection string in appsettings.json if needed
# Default: Server=(localdb)\\mssqllocaldb;Database=FileIngestionSystem;Trusted_Connection=true

# Run the application
dotnet run
```

The API will be available at `https://localhost:7000` (or the port shown in the console).

**Backend Dependencies:**
- .NET 8 SDK
- SQL Server LocalDB (included with Visual Studio)
- Entity Framework Core packages (automatically restored)

### 3. Frontend Setup

```bash
cd Frontend/file-ingestion-frontend

# Start the development server
npm start
# or
python3 -m http.server 4200
```

The frontend will be available at `http://localhost:4200`.

**Frontend Dependencies:**
- Node.js (for npm) or Python 3 (for http.server)
- Modern web browser with JavaScript enabled

### 4. Background Processor Setup

```bash
cd BackgroundProcessor

# Restore packages
dotnet restore

# Update API URL in appsettings.json if needed
# Default: https://localhost:7000

# Run the processor
dotnet run
```

**Background Processor Dependencies:**
- .NET 8 SDK
- HTTP client libraries (automatically restored)
- Access to the Backend API

## 🔄 How to Run the Background Processor

The background processor is a console application that continuously polls for pending files and processes them asynchronously.

### Starting the Background Processor

1. **Ensure the Backend API is running** on `https://localhost:7000`
2. **Navigate to the BackgroundProcessor directory**:
   ```bash
   cd BackgroundProcessor
   ```
3. **Run the processor**:
   ```bash
   dotnet run
   ```

### Background Processor Behavior

- **Polling Interval**: Checks for pending files every 5 seconds
- **Processing Order**: Processes files in the order they were uploaded
- **Status Updates**: Updates file status through API calls
- **Error Handling**: Logs detailed error information for failed processing
- **Graceful Shutdown**: Press `Ctrl+C` to stop the processor

### Configuration

The processor configuration is in `appsettings.json`:

```json
{
  "ApiBaseUrl": "https://localhost:7000",
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning",
      "Microsoft.Hosting.Lifetime": "Information"
    }
  }
}
```

### Monitoring the Processor

- **Console Output**: All processing activities are logged to the console
- **File Status**: Check the Files section in the frontend to monitor processing status
- **Error Details**: Failed processing includes detailed error messages in the file metadata

### Running Multiple Instances

**Note**: The current implementation is designed for single-instance processing. Running multiple instances may cause conflicts.

## 🗄️ Database Configuration

The system uses Entity Framework Core with SQL Server LocalDB by default. The database will be created automatically on first run.

### Connection String Configuration

Update `appsettings.json` in the Backend project:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=FileIngestionSystem;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### Database Tables

- **Schemas**: Stores schema definitions with metadata
- **SchemaFields**: Stores field definitions for each schema
- **FileMetadata**: Stores file information and processing status

## 🔒 Security Features

### Input Validation
- File name validation (prevents path traversal)
- File size limits (10MB maximum)
- File type validation (CSV, XLSX, JSON only)
- Schema and field name validation
- Input sanitization to prevent XSS

### Secure File Storage
- Unique file naming to prevent conflicts
- File type verification
- Secure file path handling

### API Security
- CORS configuration
- Input validation on all endpoints
- Error message sanitization
- Comprehensive logging

## 📊 API Endpoints

### Schemas
- `GET /api/schemas` - Get all schemas
- `GET /api/schemas/{id}` - Get schema by ID
- `POST /api/schemas` - Create new schema
- `PUT /api/schemas/{id}` - Update schema
- `DELETE /api/schemas/{id}` - Delete schema

### Files
- `GET /api/files` - Get all files (with optional status filter)
- `GET /api/files/{id}` - Get file by ID
- `POST /api/files/upload` - Upload new file
- `GET /api/files/{id}/download` - Download file
- `DELETE /api/files/{id}` - Delete file

### Background Jobs
- `GET /api/backgroundjobs/pending` - Get pending files
- `PUT /api/backgroundjobs/{id}/status` - Update file status

## 🔄 File Processing Workflow

1. **Upload**: User uploads file with schema selection and field mapping
2. **Validation**: System validates file type, size, and name
3. **Storage**: File is stored with unique name and metadata is saved
4. **Status**: File status is set to "Pending"
5. **Processing**: Background processor picks up pending files
6. **Status Update**: Processor updates status to "Processing"
7. **Parsing**: File is parsed according to schema and field mappings
8. **Completion**: Status is updated to "Completed" or "Failed"

## 🚦 File Status Workflow

| Status | Description |
|--------|-------------|
| Pending | File uploaded; metadata stored; waiting for processing |
| Processing | Console app picked up the file; importing data |
| Completed | File successfully parsed and imported |
| Failed | Processing failed; error details logged |

## 🧪 Testing the System

### 1. Create a Schema
1. Navigate to the Schemas section
2. Click "Create Schema"
3. Add fields with appropriate data types
4. Save the schema

### 2. Upload a File
1. Go to the Upload section
2. Select the created schema
3. Choose a CSV, XLSX, or JSON file
4. Map file columns to schema fields
5. Upload the file

### 3. Monitor Processing
1. Go to the Files section
2. Watch the file status change from Pending → Processing → Completed
3. Check for any error messages if processing fails

## 🐛 Troubleshooting

### Common Issues

**Database Connection Issues**
- Ensure SQL Server LocalDB is installed
- Check connection string in appsettings.json
- Verify database permissions

**File Upload Issues**
- Check file size (must be under 10MB)
- Verify file type (CSV, XLSX, JSON only)
- Ensure file name doesn't contain special characters

**Background Processor Issues**
- Verify API URL in appsettings.json
- Check that the backend API is running
- Review processor logs for detailed error messages

**Frontend Issues**
- Ensure backend API is running on the correct port
- Check browser console for JavaScript errors
- Verify CORS configuration

### Logs

- Backend logs: Check console output when running `dotnet run`
- Background processor logs: Check console output for processing details
- Frontend errors: Check browser developer console

## ⚠️ Assumptions and Known Limitations

### Current Assumptions
- **Single User System**: No authentication/authorization implemented
- **Local Development**: Designed for local development and testing
- **File Size Limits**: Maximum file size of 10MB per upload
- **Supported Formats**: Only CSV, XLSX, and JSON files are supported
- **Database**: Uses SQL Server LocalDB (development database)
- **File Storage**: Files stored locally in the `FileStorage` directory
- **Single Instance**: Background processor runs as a single instance

### Known Limitations
- **No Authentication**: System is open to anyone with access to the URL
- **No Data Persistence**: Processed data is not stored in database (only metadata)
- **No Concurrent Processing**: Background processor handles one file at a time
- **No File Cleanup**: Uploaded files are not automatically cleaned up
- **No Data Validation**: No business rule validation on processed data
- **No Error Recovery**: Failed processing requires manual intervention
- **No Load Balancing**: Not designed for high-volume production use
- **No Backup Strategy**: No automated backup of uploaded files or database

### Production Considerations
- Implement proper authentication and authorization
- Use production-grade database (SQL Server, PostgreSQL, etc.)
- Implement cloud storage for file persistence
- Add comprehensive logging and monitoring
- Implement proper error handling and recovery mechanisms
- Add data validation and business rules
- Consider horizontal scaling for background processing
- Implement proper backup and disaster recovery

## 🔮 Future Enhancements

- **Authentication/Authorization**: Add user authentication and role-based access
- **Cloud Storage**: Extend file storage to support Azure Blob Storage or AWS S3
- **Real-time Updates**: Implement SignalR for real-time status updates
- **Advanced File Types**: Support for additional file formats
- **Data Export**: Export processed data to various formats
- **Batch Processing**: Support for processing multiple files simultaneously
- **Data Validation**: Advanced data validation rules
- **Audit Trail**: Complete audit logging for all operations

## 📝 Development Notes

### Code Quality
- Follows SOLID principles
- Implements dependency injection
- Uses async/await patterns
- Comprehensive error handling
- Input validation and sanitization

### Extensibility
- Modular architecture allows easy extension
- Interface-based design for testability
- Configuration-driven behavior
- Pluggable file storage providers

## 📄 License

This project is licensed under the ISC License.

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Add tests if applicable
5. Submit a pull request

## 📞 Support

For issues and questions, please create an issue in the repository or contact the development team.
