using Arna.Aluminium.Extrusion.Application.Core.Supplier.Commands;
using Arna.Aluminium.Extrusion.Share.Dtos.CoreDtos;
using FluentValidation.TestHelper;
using Xunit;

namespace Arna.Aluminium.Extrusion.Test.Core.SupplierTests.Validation;

public class SupplierValidationTests
{
    private readonly CreateSupplierCommandValidator _createValidator = new();
    private readonly UpdateSupplierCommandValidator _updateValidator = new();

    [Fact]
    public void CreateSupplier_WhenCodeIsEmpty_ShouldHaveValidationError()
    {
        var command = new CreateSupplierCommand(new CreateSupplierDto
        {
            BranchId = 1,
            SupplierCode = "",
            SupplierName = "Valid Name"
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.SupplierCode);
    }

    [Fact]
    public void CreateSupplier_WhenNameIsEmpty_ShouldHaveValidationError()
    {
        var command = new CreateSupplierCommand(new CreateSupplierDto
        {
            BranchId = 1,
            SupplierCode = "SUP-01",
            SupplierName = ""
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.SupplierName);
    }

    [Fact]
    public void CreateSupplier_WhenEmailIsInvalid_ShouldHaveValidationError()
    {
        var command = new CreateSupplierCommand(new CreateSupplierDto
        {
            BranchId = 1,
            SupplierCode = "SUP-01",
            SupplierName = "Valid Name",
            Email = "invalid-email-address"
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Email);
    }

    [Fact]
    public void CreateSupplier_WhenValid_ShouldNotHaveAnyErrors()
    {
        var command = new CreateSupplierCommand(new CreateSupplierDto
        {
            BranchId = 1,
            SupplierCode = "SUP-01",
            SupplierName = "Valid Vendor Name",
            ContactPerson = "Rajesh Sharma",
            Email = "valid@vendor.com",
            Phone = "+91 9876543210",
            Address = "Plot 42, GIDC Estate, Vatva, Ahmedabad, Gujarat 382445",
            GstNumber = "24AAACV1234F1Z5",
            PaymentTerms = "Net 30 Days"
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void CreateSupplier_WhenContactPersonOrAddressOrGstEmpty_ShouldHaveValidationErrors()
    {
        var command = new CreateSupplierCommand(new CreateSupplierDto
        {
            BranchId = 1,
            SupplierCode = "SUP-01",
            SupplierName = "Valid Name",
            ContactPerson = "",
            Email = "valid@vendor.com",
            Phone = "",
            Address = "",
            GstNumber = "",
            PaymentTerms = ""
        });

        var result = _createValidator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Dto.ContactPerson);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Phone);
        result.ShouldHaveValidationErrorFor(x => x.Dto.Address);
        result.ShouldHaveValidationErrorFor(x => x.Dto.GstNumber);
        result.ShouldHaveValidationErrorFor(x => x.Dto.PaymentTerms);
    }
}

