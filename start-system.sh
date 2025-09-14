#!/bin/bash

# File Ingestion System Startup Script
# This script helps start all components of the system

echo "🚀 Starting File Ingestion System..."
echo "=================================="

# Check if .NET is installed
if ! command -v dotnet &> /dev/null; then
    echo "❌ .NET SDK not found. Please install .NET 8 SDK first."
    exit 1
fi

# Check if Node.js is installed
if ! command -v node &> /dev/null; then
    echo "❌ Node.js not found. Please install Node.js first."
    exit 1
fi

echo "✅ Prerequisites check passed"
echo ""

# Function to start backend
start_backend() {
    echo "🔧 Starting Backend API..."
    cd Backend
    dotnet run &
    BACKEND_PID=$!
    echo "Backend started with PID: $BACKEND_PID"
    cd ..
    sleep 5
}

# Function to start frontend
start_frontend() {
    echo "🌐 Starting Frontend..."
    cd Frontend/file-ingestion-frontend
    python3 -m http.server 4200 &
    FRONTEND_PID=$!
    echo "Frontend started with PID: $FRONTEND_PID"
    cd ../..
    sleep 2
}

# Function to start background processor
start_processor() {
    echo "⚙️  Starting Background Processor..."
    cd BackgroundProcessor
    dotnet run &
    PROCESSOR_PID=$!
    echo "Background processor started with PID: $PROCESSOR_PID"
    cd ..
}

# Function to cleanup on exit
cleanup() {
    echo ""
    echo "🛑 Shutting down system..."
    if [ ! -z "$BACKEND_PID" ]; then
        kill $BACKEND_PID 2>/dev/null
        echo "Backend stopped"
    fi
    if [ ! -z "$FRONTEND_PID" ]; then
        kill $FRONTEND_PID 2>/dev/null
        echo "Frontend stopped"
    fi
    if [ ! -z "$PROCESSOR_PID" ]; then
        kill $PROCESSOR_PID 2>/dev/null
        echo "Background processor stopped"
    fi
    echo "✅ System shutdown complete"
    exit 0
}

# Set up signal handlers
trap cleanup SIGINT SIGTERM

# Start all components
start_backend
start_frontend
start_processor

echo ""
echo "🎉 File Ingestion System is running!"
echo "=================================="
echo "Frontend: http://localhost:4200"
echo "Backend API: https://localhost:7000"
echo "Swagger UI: https://localhost:7000/swagger"
echo ""
echo "Press Ctrl+C to stop all services"

# Wait for user interrupt
wait
