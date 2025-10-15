#!/bin/bash

# Generate JWT tokens for testing with different roles and permissions
# The tokens will be automatically inserted into local-test.http file

# Configuration
API_PORT=5117  # HTTP port for the API

echo -e "\033[0;32mGenerating JWT tokens for Northwind API testing...\033[0m"
echo ""

# Create local-test.http from template if it doesn't exist
if [ ! -f "local-test.http" ]; then
    cp local-test-template.http local-test.http
    echo -e "\033[0;33mCreated local-test.http from template\033[0m"
fi

# Navigate to API project
cd Northwind.Api

# Staff with read permission
echo -e "\033[0;36mCreating token for Staff with read permission...\033[0m"
STAFF_READ_OUTPUT=$(dotnet user-jwts create --role Staff --scope "customers:read" 2>&1)
STAFF_READ_TOKEN=$(echo "$STAFF_READ_OUTPUT" | grep -o 'Token: .*' | sed 's/Token: //')

# Staff with write permission
echo -e "\033[0;36mCreating token for Staff with write permission...\033[0m"
STAFF_WRITE_OUTPUT=$(dotnet user-jwts create --role Staff --scope "customers:write" 2>&1)
STAFF_WRITE_TOKEN=$(echo "$STAFF_WRITE_OUTPUT" | grep -o 'Token: .*' | sed 's/Token: //')

# Admin with read permission
echo -e "\033[0;36mCreating token for Admin with read permission...\033[0m"
ADMIN_READ_OUTPUT=$(dotnet user-jwts create --role Admin --scope "customers:read" 2>&1)
ADMIN_READ_TOKEN=$(echo "$ADMIN_READ_OUTPUT" | grep -o 'Token: .*' | sed 's/Token: //')

# Admin with write permission
echo -e "\033[0;36mCreating token for Admin with write permission...\033[0m"
ADMIN_WRITE_OUTPUT=$(dotnet user-jwts create --role Admin --scope "customers:write" 2>&1)
ADMIN_WRITE_TOKEN=$(echo "$ADMIN_WRITE_OUTPUT" | grep -o 'Token: .*' | sed 's/Token: //')

cd ..

# Update local-test.http file with tokens
sed -i '' "s|@STAFF_READ_TOKEN=.*|@STAFF_READ_TOKEN=$STAFF_READ_TOKEN|g" local-test.http
sed -i '' "s|@STAFF_WRITE_TOKEN=.*|@STAFF_WRITE_TOKEN=$STAFF_WRITE_TOKEN|g" local-test.http
sed -i '' "s|@ADMIN_READ_TOKEN=.*|@ADMIN_READ_TOKEN=$ADMIN_READ_TOKEN|g" local-test.http
sed -i '' "s|@ADMIN_WRITE_TOKEN=.*|@ADMIN_WRITE_TOKEN=$ADMIN_WRITE_TOKEN|g" local-test.http

# Update port in local-test.http file
sed -i '' "s|localhost:[0-9]\{4\}|localhost:$API_PORT|g" local-test.http

echo ""
echo -e "\033[0;32m✓ All tokens generated successfully!\033[0m"
echo ""
echo -e "\033[0;32mTokens have been updated in local-test.http\033[0m"
echo -e "\033[0;33mYou can now test the API using VS Code REST Client extension\033[0m"
echo -e "\033[0;36mAPI Port configured: $API_PORT\033[0m"