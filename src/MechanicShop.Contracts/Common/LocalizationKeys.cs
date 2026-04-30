namespace MechanicShop.Contracts.Common;

/// <summary>
/// Central repository of strongly-typed localization keys used across all layers.
/// All Domain Errors, FluentValidation rules, and DataAnnotations MUST use these
/// constants. Magic strings are forbidden. Every key here MUST have a corresponding
/// entry in SharedResource.en.json and SharedResource.ar.json.
/// </summary>
public static class LocalizationKeys
{
    // ─── Domain Error Keys ────────────────────────────────────────────────────

    public static class Customer
    {
        public const string AlreadyExists = "Customer.AlreadyExists";
        public const string NameRequired = "Customer.Name.Required";
        public const string PhoneNumberInvalid = "Customer.PhoneNumber.Invalid";
        public const string EmailRequired = "Customer.Email.Required";
        public const string EmailInvalid = "Customer.Email.Invalid";
        public const string NotFound = "Customer.NotFound";
        public const string CannotDeleteHasWorkOrders = "Customer.CannotDelete.HasWorkOrders";
    }

    public static class Vehicle
    {
        public const string MakeRequired = "Vehicle.Make.Required";
        public const string ModelRequired = "Vehicle.Model.Required";
        public const string LicensePlateRequired = "Vehicle.LicensePlate.Required";
        public const string YearInvalid = "Vehicle.Year.Invalid";
        public const string NotFound = "Vehicle.NotFound";
    }

    public static class Employee
    {
        public const string IdRequired = "Employee.Id.Required";
        public const string FirstNameRequired = "Employee.FirstName.Required";
        public const string LastNameRequired = "Employee.LastName.Required";
        public const string RoleInvalid = "Employee.Role.Invalid";
        public const string LaborOccupied = "Employee.LaborOccupied";
        public const string LaborNotFound = "Employee.LaborNotFound";
    }

    public static class RepairTask
    {
        public const string DuplicateName = "RepairTask.DuplicateName";
        public const string NameRequired = "RepairTask.Name.Required";
        public const string LaborCostInvalid = "RepairTask.LaborCost.Invalid";
        public const string DurationInvalid = "RepairTask.Duration.Invalid";
        public const string NotFound = "RepairTask.NotFound";
        public const string InUse = "RepairTask.InUse";
        public const string AtLeastOneRequired = "RepairTask.AtLeastOneRequired";
    }

    public static class Part
    {
        public const string NameRequired = "Part.Name.Required";
        public const string CostInvalid = "Part.Cost.Invalid";
        public const string QuantityInvalid = "Part.Quantity.Invalid";
    }

    public static class WorkOrder
    {
        public const string IdRequired = "WorkOrder.Id.Required";
        public const string VehicleIdRequired = "WorkOrder.VehicleId.Required";
        public const string RepairTasksRequired = "WorkOrder.RepairTasks.Required";
        public const string LaborIdRequired = "WorkOrder.LaborId.Required";
        public const string InvalidTiming = "WorkOrder.InvalidTiming";
        public const string SpotInvalid = "WorkOrder.Spot.Invalid";
        public const string Readonly = "WorkOrder.Readonly";
        public const string TimingReadonly = "WorkOrder.TimingReadonly";
        public const string LaborIdEmpty = "WorkOrder.LaborId.Empty";
        public const string StateTransitionNotAllowed = "WorkOrder.StateTransition.NotAllowed";
        public const string InvalidStateTransition = "WorkOrder.StateTransition.Invalid";
        public const string RepairTaskAlreadyAdded = "WorkOrder.RepairTask.AlreadyAdded";
        public const string InvalidStateTransitionTime = "WorkOrder.StateTransition.TimeInvalid";
        public const string NotFound = "WorkOrder.NotFound";
        public const string OutsideOperatingHours = "WorkOrder.OutsideOperatingHours";
        public const string MustBeCompletedForInvoicing = "WorkOrder.InvoiceIssuance.InvalidState";
        public const string TooShort = "WorkOrder.TooShort";
    }

    public static class Invoice
    {
        public const string WorkOrderIdInvalid = "Invoice.WorkOrderId.Invalid";
        public const string LineItemsEmpty = "Invoice.LineItems.Empty";
        public const string Locked = "Invoice.Locked";
        public const string DiscountNegative = "Invoice.Discount.Negative";
        public const string DiscountExceedsSubtotal = "Invoice.Discount.ExceedsSubtotal";
        public const string NotFound = "Invoice.NotFound";
    }

    public static class InvoiceLineItem
    {
        public const string InvoiceIdRequired = "InvoiceLineItem.InvoiceId.Required";
        public const string LineNumberInvalid = "InvoiceLineItem.LineNumber.Invalid";
        public const string DescriptionRequired = "InvoiceLineItem.Description.Required";
        public const string QuantityInvalid = "InvoiceLineItem.Quantity.Invalid";
        public const string UnitPriceInvalid = "InvoiceLineItem.UnitPrice.Invalid";
    }

    public static class RefreshToken
    {
        public const string IdRequired = "RefreshToken.Id.Required";
        public const string TokenRequired = "RefreshToken.Token.Required";
        public const string UserIdRequired = "RefreshToken.UserId.Required";
        public const string ExpiryInvalid = "RefreshToken.Expiry.Invalid";
    }

    public static class Auth
    {
        public const string ExpiredAccessTokenInvalid = "Auth.ExpiredAccessToken.Invalid";
        public const string UserIdClaimInvalid = "Auth.UserIdClaim.Invalid";
        public const string RefreshTokenExpired = "Auth.RefreshToken.Expired";
        public const string UserNotFound = "Auth.User.NotFound";
        public const string TokenGenerationFailed = "Auth.TokenGeneration.Failed";
    }

    public static class VehicleScheduling
    {
        public const string Conflict = "Vehicle.Scheduling.Conflict";
    }

    // ─── Validation Message Keys (FluentValidation & DataAnnotations) ─────────

    public static class Validation
    {
        public const string EnglishNameRequired = "Validation.EnglishName.Required";
        public const string ArabicNameRequired = "Validation.ArabicName.Required";
        public const string EmailInvalid = "Validation.Email.Invalid";
        public const string EmailRequired = "Validation.Email.Required";
        public const string PhoneNumberRequired = "Validation.PhoneNumber.Required";
        public const string PhoneNumberFormat = "Validation.PhoneNumber.Format";
        public const string PasswordRequired = "Validation.Password.Required";
        public const string PasswordMinLength = "Validation.Password.MinLength";
        public const string VehicleListRequired = "Validation.VehicleList.Required";
        public const string AtLeastOneVehicle = "Validation.AtLeastOneVehicle";
        public const string MakeRequired = "Validation.Make.Required";
        public const string ModelRequired = "Validation.Model.Required";
        public const string YearRequired = "Validation.Year.Required";
        public const string SpotRequired = "Validation.Spot.Required";
        public const string SpotInvalid = "Validation.Spot.Invalid";
        public const string RangeInvalid = "Validation.Range.Invalid";
        public const string VehicleRequired = "Validation.Vehicle.Required";
        public const string LaborRequired = "Validation.Labor.Required";
        public const string StartAtRequired = "Validation.StartAt.Required";
        public const string StartAtFuture = "Validation.StartAt.Future";
        public const string AtLeastOneRepairTask = "Validation.AtLeastOneRepairTask";
        public const string LaborIdOptionalNotEmpty = "Validation.LaborId.OptionalNotEmpty";
        public const string WorkOrderIdRequired = "Validation.WorkOrderId.Required";
        public const string InvoiceIdRequired = "Validation.InvoiceId.Required";
        public const string CustomerIdRequired = "Validation.CustomerId.Required";
        public const string DateRequired = "Validation.Date.Required";
        public const string LaborCostPositive = "Validation.LaborCost.Positive";
        public const string LaborCostRange = "Validation.LaborCost.Range";
        public const string DurationRequired = "Validation.Duration.Required";
        public const string DurationInvalid = "Validation.Duration.Invalid";
        public const string PartListRequired = "Validation.PartList.Required";
        public const string AtLeastOnePart = "Validation.AtLeastOnePart";
        public const string PartEnglishNameRequired = "Validation.PartEnglishName.Required";
        public const string PartArabicNameRequired = "Validation.PartArabicName.Required";
        public const string PartCostPositive = "Validation.PartCost.Positive";
        public const string PartCostRange = "Validation.PartCost.Range";
        public const string PartQuantityPositive = "Validation.PartQuantity.Positive";
        public const string PartQuantityRange = "Validation.PartQuantity.Range";
        public const string RepairTaskIdRequired = "Validation.RepairTaskId.Required";
        public const string EnglishTaskNameRequired = "Validation.EnglishTaskName.Required";
        public const string ArabicTaskNameRequired = "Validation.ArabicTaskName.Required";
        public const string StatusInvalid = "Validation.Status.Invalid";
        public const string NewStartTimeFuture = "Validation.NewStartTime.Future";
        public const string AtLeastOneRepairTaskProvided = "Validation.AtLeastOneRepairTask.Provided";
        public const string LaborIdRequired = "Validation.LaborId.Required";
        public const string TimeZoneRequired = "Validation.TimeZone.Required";
        public const string InvalidTimeZone = "Validation.TimeZone.Invalid";
        public const string PageInvalid = "Validation.Page.Invalid";
        public const string PageSizeInvalid = "Validation.PageSize.Invalid";
    }

    public static class MechanicShop
    {
        public const string SpotFull = "MechanicShop.SpotFull";
    }
}
