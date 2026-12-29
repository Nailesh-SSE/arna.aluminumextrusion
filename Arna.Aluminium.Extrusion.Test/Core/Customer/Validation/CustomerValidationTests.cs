using Arna.Aluminium.Extrusion.Application.Core.Customer.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.Customer.Validation;

public class CustomerValidationTests
{
    private readonly CreateCustomerCommandValidator _createCustomerValidator = new();
    private readonly UpdateCustomerCommandValidator _updateCustomerValidator = new();
    private readonly CreateCustomerDeliveryAddressCommandValidator _createAddressValidator = new();
    private readonly UpdateCustomerDeliveryAddressCommandValidator _updateAddressValidator = new();

    [Fact]
    public void CreateCustomer_WhenValid_ShouldPassValidation()
    {
        var command = new CreateCustomerCommand(new CreateCustomerDto
        {
            BranchId = 1,
            BusinessName = "Apex Aluminium Fabricators",
            ContactPersonName = "Rajesh Patel",
            CustomerCode = "CUST-APEX-01",
            Email = "rajesh@apexalu.com",
            PhoneNo = "+91 9876543210",
            GSTNo = "24AAACA1234F1Z5",
            IsActive = true
        });

        var result = _createCustomerValidator.Validate(command);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void CreateCustomer_WhenRequiredFieldsMissing_ShouldFail()
    {
        var command = new CreateCustomerCommand(new CreateCustomerDto
        {
            BranchId = 0,
            BusinessName = "",
            ContactPersonName = "",
            CustomerCode = "",
            Email = "",
            PhoneNo = "",
            GSTNo = ""
        });

        var result = _createCustomerValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BranchId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BusinessName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ContactPersonName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("CustomerCode"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Email"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("PhoneNo"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("GSTNo"));
    }

    [Fact]
    public void CreateCustomer_WhenEmailOrLengthsInvalid_ShouldFail()
    {
        var command = new CreateCustomerCommand(new CreateCustomerDto
        {
            BranchId = 1,
            BusinessName = new string('A', 201),
            ContactPersonName = new string('B', 201),
            CustomerCode = new string('C', 51),
            Email = "invalid-email-format",
            PhoneNo = "+91 9876543210",
            GSTNo = "24AAACA1234F1Z5"
        });

        var result = _createCustomerValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Email"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("BusinessName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("ContactPersonName"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("CustomerCode"));
    }

    [Fact]
    public void CreateDeliveryAddress_WhenValid_ShouldPassValidation()
    {
        var command = new CreateCustomerDeliveryAddressCommand(new CreateCustomerDeliveryAddressDto
        {
            BranchId = 1,
            CustomerId = 1,
            AddressType = "SHIPPING",
            Address = "Plot 42, GIDC Industrial Estate",
            City = "Ahmedabad",
            StateId = 1,
            Country = "India",
            Pincode = "382445",
            IsDefault = true
        });

        var result = _createAddressValidator.Validate(command);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void CreateDeliveryAddress_WhenRequiredFieldsMissing_ShouldFail()
    {
        var command = new CreateCustomerDeliveryAddressCommand(new CreateCustomerDeliveryAddressDto
        {
            CustomerId = 0,
            AddressType = "",
            Address = "",
            City = ""
        });

        var result = _createAddressValidator.Validate(command);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("CustomerId"));
        Assert.Contains(result.Errors, e => e.PropertyName.Contains("Address"));
    }
}
