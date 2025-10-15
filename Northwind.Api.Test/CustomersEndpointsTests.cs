using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Northwind.Api.Test;

// Test authentication handler for integration tests
public class TestAuthHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public TestAuthHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger, UrlEncoder encoder)
        : base(options, logger, encoder)
    {
    }

    protected override Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var authHeader = Request.Headers.Authorization.ToString();
        
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
        {
            return Task.FromResult(AuthenticateResult.NoResult());
        }

        var token = authHeader.Substring("Bearer ".Length).Trim();
        
        // Create claims based on token value
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, "testuser"),
            new Claim("sub", "testuser")
        };

        // Add role and scope based on token
        if (token == "test-read-token")
        {
            claims.Add(new Claim("scope", "customers:read"));
            claims.Add(new Claim(ClaimTypes.Role, "Staff"));
        }
        else if (token == "test-write-token")
        {
            // Write token includes both read and write scopes for full access
            claims.Add(new Claim("scope", "customers:read"));
            claims.Add(new Claim("scope", "customers:write"));
            claims.Add(new Claim(ClaimTypes.Role, "Staff"));
        }
        else if (token == "test-admin-token")
        {
            claims.Add(new Claim("scope", "customers:read"));
            claims.Add(new Claim("scope", "customers:write"));
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));
        }
        else
        {
            return Task.FromResult(AuthenticateResult.Fail("Invalid token"));
        }

        var identity = new ClaimsIdentity(claims, "Test");
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, "Test");

        return Task.FromResult(AuthenticateResult.Success(ticket));
    }
}

public class CustomersEndpointsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;
    private readonly HttpClient _authenticatedClient;
    private readonly HttpClient _adminClient;

    public CustomersEndpointsTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Replace JWT Bearer with test authentication
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "Test";
                    options.DefaultChallengeScheme = "Test";
                })
                .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>("Test", options => { });
            });
        });

        _client = _factory.CreateClient();
        
        _authenticatedClient = _factory.CreateClient();
        _authenticatedClient.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", "test-write-token");
        
        _adminClient = _factory.CreateClient();
        _adminClient.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", "test-admin-token");
    }

    [Fact]
    public async Task GetAllCustomers_WithoutAuth_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/customers");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetCustomerById_WithoutAuth_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.GetAsync("/customers/ALFKI");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateCustomer_WithoutAuth_ReturnsUnauthorized()
    {
        // Arrange
        var newCustomer = new CreateCustomerDto(
            "TEST1",
            "Test Company",
            "John Doe",
            "Manager",
            "123 Test St",
            "Test City",
            "Test Region",
            "12345",
            "Test Country",
            "123-456-7890",
            "123-456-7891"
        );

        // Act
        var response = await _client.PostAsJsonAsync("/customers", newCustomer);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_WithoutAuth_ReturnsUnauthorized()
    {
        // Arrange
        var updateCustomer = new UpdateCustomerDto(
            "Updated Company",
            "Jane Doe",
            "Senior Manager",
            "456 Updated St",
            "Updated City",
            "Updated Region",
            "54321",
            "Updated Country",
            "987-654-3210",
            "987-654-3211"
        );

        // Act
        var response = await _client.PutAsJsonAsync("/customers/ALFKI", updateCustomer);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task DeleteCustomer_WithoutAuth_ReturnsUnauthorized()
    {
        // Act
        var response = await _client.DeleteAsync("/customers/ALFKI");

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task SwaggerEndpoint_ReturnsSuccess()
    {
        // Act
        var response = await _client.GetAsync("/swagger/v1/swagger.json");

        // Assert
        response.EnsureSuccessStatusCode();
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task GetAllCustomers_WithAuth_ReturnsSuccess()
    {
        // Arrange
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", "test-read-token");

        // Act
        var response = await client.GetAsync("/customers");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var customers = await response.Content.ReadFromJsonAsync<List<CustomerDto>>();
        Assert.NotNull(customers);
        Assert.NotEmpty(customers);
    }

    [Fact]
    public async Task GetCustomerById_ExistingCustomer_ReturnsCustomer()
    {
        // Arrange
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", "test-read-token");

        // Act
        var response = await client.GetAsync("/customers/ALFKI");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();
        Assert.NotNull(customer);
        Assert.Equal("ALFKI", customer.CustomerID);
    }

    [Fact]
    public async Task GetCustomerById_NonExistingCustomer_ReturnsNotFound()
    {
        // Arrange
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", "test-read-token");

        // Act
        var response = await client.GetAsync("/customers/XXXXX");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateCustomer_ValidData_ReturnsCreated()
    {
        // Arrange
        var customerId = $"TST{Guid.NewGuid().ToString().Substring(0, 2).ToUpper()}";
        var newCustomer = new CreateCustomerDto(
            customerId,
            "Test Company Ltd",
            "John Doe",
            "Manager",
            "123 Test Street",
            "Test City",
            "Test Region",
            "12345",
            "Test Country",
            "123-456-7890",
            "123-456-7891"
        );

        // Act
        var response = await _authenticatedClient.PostAsJsonAsync("/customers", newCustomer);

        // Assert
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var customer = await response.Content.ReadFromJsonAsync<CustomerDto>();
        Assert.NotNull(customer);
        Assert.Equal(customerId, customer.CustomerID);
        Assert.Equal("Test Company Ltd", customer.CompanyName);

        // Cleanup
        await _authenticatedClient.DeleteAsync($"/customers/{customerId}");
    }

    [Fact]
    public async Task CreateCustomer_DuplicateId_ReturnsConflict()
    {
        // Arrange
        var customerId = $"DUP{Guid.NewGuid().ToString().Substring(0, 2).ToUpper()}";
        var newCustomer = new CreateCustomerDto(
            customerId,
            "Test Company",
            "John Doe",
            "Manager",
            "123 Test St",
            "Test City",
            null,
            "12345",
            "Test Country",
            "123-456-7890",
            null
        );

        // Create first customer
        var createResponse = await _authenticatedClient.PostAsJsonAsync("/customers", newCustomer);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        // Act - Try to create duplicate
        var duplicateResponse = await _authenticatedClient.PostAsJsonAsync("/customers", newCustomer);

        // Assert
        Assert.Equal(HttpStatusCode.Conflict, duplicateResponse.StatusCode);
        var errorMessage = await duplicateResponse.Content.ReadAsStringAsync();
        Assert.Contains(customerId, errorMessage);

        // Cleanup
        await _authenticatedClient.DeleteAsync($"/customers/{customerId}");
    }

    [Fact]
    public async Task CreateCustomer_WithReadOnlyScope_ReturnsForbidden()
    {
        // Arrange
        var client = _factory.CreateClient();
        client.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", "test-read-token");

        var newCustomer = new CreateCustomerDto(
            "TEST1",
            "Test Company",
            "John Doe",
            "Manager",
            "123 Test St",
            "Test City",
            "Test Region",
            "12345",
            "Test Country",
            "123-456-7890",
            "123-456-7891"
        );

        // Act
        var response = await client.PostAsJsonAsync("/customers", newCustomer);

        // Assert
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_ExistingCustomer_ReturnsNoContent()
    {
        // Arrange
        var customerId = $"UPD{Guid.NewGuid().ToString().Substring(0, 2).ToUpper()}";
        var newCustomer = new CreateCustomerDto(
            customerId,
            "Original Company",
            "John Doe",
            "Manager",
            "123 Test St",
            "Test City",
            null,
            "12345",
            "Test Country",
            "123-456-7890",
            null
        );

        await _authenticatedClient.PostAsJsonAsync("/customers", newCustomer);

        var updateCustomer = new UpdateCustomerDto(
            "Updated Company",
            "Jane Doe",
            "Senior Manager",
            "456 Updated St",
            "Updated City",
            "Updated Region",
            "54321",
            "Updated Country",
            "987-654-3210",
            "987-654-3211"
        );

        // Act
        var response = await _authenticatedClient.PutAsJsonAsync($"/customers/{customerId}", updateCustomer);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify update
        var getResponse = await _authenticatedClient.GetAsync($"/customers/{customerId}");
        var customer = await getResponse.Content.ReadFromJsonAsync<CustomerDto>();
        Assert.Equal("Updated Company", customer!.CompanyName);
        Assert.Equal("Jane Doe", customer.ContactName);

        // Cleanup
        await _authenticatedClient.DeleteAsync($"/customers/{customerId}");
    }

    [Fact]
    public async Task UpdateCustomer_NonExistingCustomer_ReturnsNotFound()
    {
        // Arrange
        var updateCustomer = new UpdateCustomerDto(
            "Updated Company",
            "Jane Doe",
            "Senior Manager",
            "456 Updated St",
            "Updated City",
            "Updated Region",
            "54321",
            "Updated Country",
            "987-654-3210",
            "987-654-3211"
        );

        // Act
        var response = await _authenticatedClient.PutAsJsonAsync("/customers/XXXXX", updateCustomer);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task DeleteCustomer_ExistingCustomer_ReturnsNoContent()
    {
        // Arrange
        var customerId = $"DEL{Guid.NewGuid().ToString().Substring(0, 2).ToUpper()}";
        var newCustomer = new CreateCustomerDto(
            customerId,
            "To Be Deleted",
            "John Doe",
            "Manager",
            "123 Test St",
            "Test City",
            null,
            "12345",
            "Test Country",
            "123-456-7890",
            null
        );

        await _authenticatedClient.PostAsJsonAsync("/customers", newCustomer);

        // Act
        var response = await _authenticatedClient.DeleteAsync($"/customers/{customerId}");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        // Verify deletion
        var getResponse = await _authenticatedClient.GetAsync($"/customers/{customerId}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task DeleteCustomer_NonExistingCustomer_ReturnsNotFound()
    {
        // Act
        var response = await _authenticatedClient.DeleteAsync("/customers/XXXXX");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AdminRole_CanAccessAllEndpoints()
    {
        // Test that Admin role can access write endpoints even with read scope
        var customerId = $"ADM{Guid.NewGuid().ToString().Substring(0, 2).ToUpper()}";
        var newCustomer = new CreateCustomerDto(
            customerId,
            "Admin Test Company",
            "Admin User",
            "Administrator",
            "123 Admin St",
            "Admin City",
            null,
            "12345",
            "Admin Country",
            "123-456-7890",
            null
        );

        // Act - Admin can create
        var createResponse = await _adminClient.PostAsJsonAsync("/customers", newCustomer);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        // Admin can read
        var getResponse = await _adminClient.GetAsync($"/customers/{customerId}");
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        // Admin can delete
        var deleteResponse = await _adminClient.DeleteAsync($"/customers/{customerId}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
    }
}