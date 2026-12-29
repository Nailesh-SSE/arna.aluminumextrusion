namespace Arna.Aluminium.Extrusion.Share.Constants;

/// <summary>
/// Centralized StatusGroup and StatusCode constants matching StatusMaster seed data.
/// </summary>
public static class StatusConstants
{
    public static class Groups
    {
        public const string Machine = "MACHINE";
        public const string Route = "ROUTE";
        public const string Die = "DIE";
        public const string DieDevelopment = "DIE_DEVELOPMENT";
        public const string DiePreparation = "DIE_PREPARATION";
        public const string DieTrial = "DIE_TRIAL";
        public const string SalesOrder = "SALES_ORDER";
        public const string OrderItem = "ORDER_ITEM";
        public const string TechnicalReview = "TECHNICAL_REVIEW";
        public const string BomStatus = "BOM_STATUS";
        public const string ProductionOrder = "PRODUCTION_ORDER";
        public const string GoodsReceipt = "GOODS_RECEIPT";
        public const string MaterialRequest = "MATERIAL_REQUEST";
        public const string MaterialIssue = "MATERIAL_ISSUE";
        public const string MaterialReservation = "MATERIAL_RESERVATION";
        public const string LotStatus = "LOT_STATUS";
        public const string Quality = "QUALITY";
        public const string InwardReturn = "INWARD_RETURN";
        public const string ProductionOperation = "PRODUCTION_OPERATION";
        public const string JobCard = "JOB_CARD";
        public const string BilletHeating = "BILLET_HEATING";
        public const string ExtrusionRun = "EXTRUSION_RUN";
        public const string ProductionBatch = "PRODUCTION_BATCH";
        public const string ProductionOutput = "PRODUCTION_OUTPUT";

        // Modules 8–13
        public const string WipBatch = "WIP_BATCH";
        public const string WipTransfer = "WIP_TRANSFER";
        public const string ScrapRecovery = "SCRAP_RECOVERY";
        public const string AgeingPlan = "AGEING_PLAN";
        public const string AgeingBatch = "AGEING_BATCH";
        public const string QualityPlan = "QUALITY_PLAN";
        public const string QualityRelease = "QUALITY_RELEASE";
        public const string NonConformance = "NON_CONFORMANCE";
        public const string ReworkOrder = "REWORK_ORDER";
        public const string SurfaceTreatment = "SURFACE_TREATMENT";
        public const string PackingSpecification = "PACKING_SPECIFICATION";
        public const string PackingOrder = "PACKING_ORDER";
        public const string Bundle = "BUNDLE";
        public const string FinishedGoodsReceipt = "FG_RECEIPT";
        public const string MeltingBatch = "MELTING_BATCH";
        public const string CastingBatch = "CASTING_BATCH";
        public const string HomogenizationBatch = "HOMOGENIZATION_BATCH";
    }

    public static class Codes
    {
        // Shared / Generic
        public const string Pending = "PENDING";
        public const string Draft = "DRAFT";
        public const string Active = "ACTIVE";
        public const string InProgress = "IN_PROGRESS";
        public const string Completed = "COMPLETED";
        public const string Approved = "APPROVED";
        public const string Cancelled = "CANCELLED";
        public const string Rejected = "REJECTED";
        public const string OnHold = "ON_HOLD";
        public const string Hold = "HOLD";

        // Die & Tooling
        public const string Correction = "CORRECTION";
        public const string UnderCorrection = "UNDER_CORRECTION";
        public const string Trial = "TRIAL";
        public const string TrialReady = "TRIAL_READY";
        public const string Washing = "WASHING";
        public const string Broken = "BROKEN";
        public const string Repairing = "REPAIRING";
        public const string Retired = "RETIRED";
        public const string InDesign = "IN_DESIGN";
        public const string Pass = "PASS";
        public const string Conditional = "CONDITIONAL";
        public const string Fail = "FAIL";
        public const string Retrial = "RETRIAL";
        public const string RetestRequired = "RETEST_REQUIRED";

        // Sales & Technical Review
        public const string Confirmed = "CONFIRMED";
        public const string InProduction = "IN_PRODUCTION";
        public const string PendingReview = "PENDING_REVIEW";
        public const string FeasibilityApproved = "FEASIBILITY_APPROVED";
        public const string Manufacture = "MANUFACTURE";
        public const string BomApproved = "BOM_APPROVED";

        // Production & Inventory
        public const string Released = "RELEASED";
        public const string Submitted = "SUBMITTED";
        public const string Reserved = "RESERVED";
        public const string Fulfilled = "FULFILLED";
        public const string PartiallyIssued = "PARTIALLY_ISSUED";
        public const string Issued = "ISSUED";
        public const string Received = "RECEIVED";
        public const string PendingQa = "PENDING_QA";
        public const string PartialPosted = "PARTIAL_POSTED";
        public const string Posted = "POSTED";
        public const string QaRejected = "QA_REJECTED";
        public const string Consumed = "CONSUMED";
        public const string Returned = "RETURNED";
        public const string Scrapped = "SCRAPPED";
        public const string Passed = "PASSED";
        public const string PartialPass = "PARTIAL_PASS";

        // Module 07 Execution
        public const string NotStarted = "NOT_STARTED";
        public const string PartiallyCompleted = "PARTIALLY_COMPLETED";
        public const string Assigned = "ASSIGNED";
        public const string Heating = "HEATING";
        public const string Soaked = "SOAKED";
        public const string Running = "RUNNING";
        public const string Wip = "WIP";
        public const string QualityHold = "QUALITY_HOLD";
        public const string Staged = "STAGED";

        // Modules 8–13
        public const string Available = "AVAILABLE";
        public const string Closed = "CLOSED";
        public const string Dispatched = "DISPATCHED";
        public const string PartiallyReceived = "PARTIALLY_RECEIVED";
        public const string Rework = "REWORK";
        public const string Open = "OPEN";
        public const string InProcess = "IN_PROCESS";
        public const string Sealed = "SEALED";
        public const string Verified = "VERIFIED";
        public const string Obsolete = "OBSOLETE";
        public const string Poured = "POURED";
    }
}
