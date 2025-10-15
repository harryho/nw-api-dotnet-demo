#!/bin/bash

# Generate test coverage report for Northwind API

echo "🧪 Running tests with code coverage..."
echo ""

# Run tests with coverage collection
dotnet test --collect:"XPlat Code Coverage" --results-directory:"./TestResults"

if [ $? -ne 0 ]; then
    echo "❌ Tests failed!"
    exit 1
fi

echo ""
echo "📊 Generating coverage report..."

# Check if reportgenerator is installed
if ! command -v reportgenerator &> /dev/null; then
    echo "⚠️  ReportGenerator not found. Installing..."
    dotnet tool install -g dotnet-reportgenerator-globaltool
    
    if [ $? -ne 0 ]; then
        echo "❌ Failed to install ReportGenerator"
        exit 1
    fi
fi

# Generate HTML report
reportgenerator \
  -reports:"TestResults/**/coverage.cobertura.xml" \
  -targetdir:"TestResults/CoverageReport" \
  -reporttypes:"Html;JsonSummary;Badges"

if [ $? -ne 0 ]; then
    echo "❌ Failed to generate coverage report"
    exit 1
fi

echo ""
echo "✅ Coverage report generated!"
echo ""
echo "📁 Report location: TestResults/CoverageReport/index.html"
echo ""

# Extract coverage percentage from JSON summary
if [ -f "TestResults/CoverageReport/Summary.json" ]; then
    COVERAGE=$(cat TestResults/CoverageReport/Summary.json | grep -o '"linecoverage":"[^"]*"' | cut -d'"' -f4)
    echo "📈 Line Coverage: $COVERAGE%"
    echo ""
fi

# Ask user if they want to open the report
read -p "🌐 Open coverage report in browser? (y/n) " -n 1 -r
echo ""

if [[ $REPLY =~ ^[Yy]$ ]]; then
    if [[ "$OSTYPE" == "darwin"* ]]; then
        # macOS
        open TestResults/CoverageReport/index.html
    elif [[ "$OSTYPE" == "linux-gnu"* ]]; then
        # Linux
        xdg-open TestResults/CoverageReport/index.html
    else
        echo "ℹ️  Please open TestResults/CoverageReport/index.html manually"
    fi
fi

echo ""
echo "✨ Done!"
