using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Arna.Aluminium.Extrusion.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyIdFkToModules01To07AndAccessControl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Warehouse",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Uom",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "TreatmentMaster",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Temper",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "TechnicalFeasibilityReview",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Supplier",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "StretchingLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "StockBalance",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "StatusMaster",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "State",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "SalesOrder",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Role",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ReasonCode",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "RawMaterialLot",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProfileMaster",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProductionRejection",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProductionOutput",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProductionOrder",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProductionOperationOperator",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProductionOperation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProductionBatch",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProcessRouteMaster",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ProcessMaster",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "PackingType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "MaterialReservation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "MaterialRequest",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "MaterialIssue",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "MachineType",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "MachineProcessMapping",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Machine",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "JobCardWorker",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "JobCard",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ItemMaster",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "InwardReturn",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "InwardQualityCheck",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "GoodsReceipt",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "FinishMaster",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ExtrusionRunParameter",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "ExtrusionRun",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "DocumentSequence",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "DieTrial",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "DiePreparation",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "DieMaster",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "DieBluePrints",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "CuttingLogItem",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "CuttingLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "CustomerDeliveryAddress",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Customer",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "CoolingLog",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Configuration",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Category",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "BillOfMaterial",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "BilletHeatingCharge",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "CompanyId",
                table: "Alloy",
                type: "int",
                nullable: true);

            migrationBuilder.Sql(@"
DECLARE @fkName sysname, @tblName sysname, @newName sysname;
DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
    SELECT fk.name, OBJECT_NAME(fk.parent_object_id)
    FROM sys.foreign_keys fk
    INNER JOIN sys.foreign_key_columns fkc ON fk.object_id = fkc.constraint_object_id
    WHERE fk.name LIKE 'FK[_]%[_]Company'
      AND COL_NAME(fkc.parent_object_id, fkc.parent_column_id) = 'BranchId'
      AND OBJECT_NAME(fk.referenced_object_id) = 'Branch';
OPEN cur;
FETCH NEXT FROM cur INTO @fkName, @tblName;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @newName = N'FK_' + @tblName + N'_Branch';
    IF NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = @newName)
    BEGIN
        DECLARE @src nvarchar(300) = N'[dbo].' + QUOTENAME(@fkName);
        EXEC sp_rename @src, @newName, N'OBJECT';
    END
    FETCH NEXT FROM cur INTO @fkName, @tblName;
END
CLOSE cur;
DEALLOCATE cur;

DECLARE @idxName sysname, @idxTbl sysname, @newIdxName sysname;
DECLARE idxCur CURSOR LOCAL FAST_FORWARD FOR
    SELECT DISTINCT i.name, OBJECT_NAME(i.object_id)
    FROM sys.indexes i
    INNER JOIN sys.index_columns ic ON i.object_id = ic.object_id AND i.index_id = ic.index_id
    WHERE i.name = N'IX_' + OBJECT_NAME(i.object_id) + N'_CompanyId'
      AND COL_NAME(ic.object_id, ic.column_id) = 'BranchId';
OPEN idxCur;
FETCH NEXT FROM idxCur INTO @idxName, @idxTbl;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @newIdxName = N'IX_' + @idxTbl + N'_BranchId';
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = @newIdxName AND object_id = OBJECT_ID(N'[dbo].' + QUOTENAME(@idxTbl)))
    BEGIN
        DECLARE @idxSrc nvarchar(400) = N'[dbo].' + QUOTENAME(@idxTbl) + N'.' + QUOTENAME(@idxName);
        EXEC sp_rename @idxSrc, @newIdxName, N'INDEX';
    END
    FETCH NEXT FROM idxCur INTO @idxName, @idxTbl;
END
CLOSE idxCur;
DEALLOCATE idxCur;

UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Alloy] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[BilletHeatingCharge] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[BillOfMaterial] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Category] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Configuration] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[CoolingLog] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Customer] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[CustomerDeliveryAddress] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[CuttingLog] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[CuttingLogItem] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[DieBluePrints] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[DieMaster] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[DiePreparation] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[DieTrial] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[DocumentSequence] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ExtrusionRun] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ExtrusionRunParameter] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[FinishMaster] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[GoodsReceipt] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[InwardQualityCheck] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[InwardReturn] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ItemMaster] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[JobCard] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[JobCardWorker] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Machine] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[MachineProcessMapping] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[MachineType] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[MaterialIssue] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[MaterialRequest] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[MaterialReservation] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[PackingType] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ProcessMaster] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ProcessRouteMaster] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ProductionBatch] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ProductionOperation] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ProductionOperationOperator] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ProductionOrder] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ProductionOutput] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ProductionRejection] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ProfileMaster] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[RawMaterialLot] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[ReasonCode] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Role] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[SalesOrder] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[State] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[StatusMaster] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[StockBalance] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[StretchingLog] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Supplier] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[TechnicalFeasibilityReview] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Temper] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[TreatmentMaster] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Uom] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
UPDATE t SET t.CompanyId = b.CompanyId FROM [dbo].[Warehouse] t INNER JOIN [dbo].[Branch] b ON b.Id = t.BranchId WHERE t.CompanyId IS NULL AND b.CompanyId IS NOT NULL;
");

            migrationBuilder.CreateIndex(
                name: "IX_Warehouse_CompanyId",
                table: "Warehouse",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Uom_CompanyId",
                table: "Uom",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_TreatmentMaster_CompanyId",
                table: "TreatmentMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Temper_CompanyId",
                table: "Temper",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_TechnicalFeasibilityReview_CompanyId",
                table: "TechnicalFeasibilityReview",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Supplier_CompanyId",
                table: "Supplier",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StretchingLog_CompanyId",
                table: "StretchingLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StockBalance_CompanyId",
                table: "StockBalance",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_StatusMaster_CompanyId",
                table: "StatusMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_State_CompanyId",
                table: "State",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_SalesOrder_CompanyId",
                table: "SalesOrder",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Role_CompanyId",
                table: "Role",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ReasonCode_CompanyId",
                table: "ReasonCode",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_RawMaterialLot_CompanyId",
                table: "RawMaterialLot",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProfileMaster_CompanyId",
                table: "ProfileMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionRejection_CompanyId",
                table: "ProductionRejection",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOutput_CompanyId",
                table: "ProductionOutput",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOrder_CompanyId",
                table: "ProductionOrder",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperationOperator_CompanyId",
                table: "ProductionOperationOperator",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionOperation_CompanyId",
                table: "ProductionOperation",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProductionBatch_CompanyId",
                table: "ProductionBatch",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessRouteMaster_CompanyId",
                table: "ProcessRouteMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ProcessMaster_CompanyId",
                table: "ProcessMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_PackingType_CompanyId",
                table: "PackingType",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialReservation_CompanyId",
                table: "MaterialReservation",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialRequest_CompanyId",
                table: "MaterialRequest",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MaterialIssue_CompanyId",
                table: "MaterialIssue",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineType_CompanyId",
                table: "MachineType",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_MachineProcessMapping_CompanyId",
                table: "MachineProcessMapping",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Machine_CompanyId",
                table: "Machine",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCardWorker_CompanyId",
                table: "JobCardWorker",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_JobCard_CompanyId",
                table: "JobCard",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ItemMaster_CompanyId",
                table: "ItemMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_InwardReturn_CompanyId",
                table: "InwardReturn",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_InwardQualityCheck_CompanyId",
                table: "InwardQualityCheck",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_GoodsReceipt_CompanyId",
                table: "GoodsReceipt",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_FinishMaster_CompanyId",
                table: "FinishMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRunParameter_CompanyId",
                table: "ExtrusionRunParameter",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_ExtrusionRun_CompanyId",
                table: "ExtrusionRun",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentSequence_CompanyId",
                table: "DocumentSequence",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DieTrial_CompanyId",
                table: "DieTrial",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DiePreparation_CompanyId",
                table: "DiePreparation",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DieMaster_CompanyId",
                table: "DieMaster",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_DieBluePrints_CompanyId",
                table: "DieBluePrints",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLogItem_CompanyId",
                table: "CuttingLogItem",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CuttingLog_CompanyId",
                table: "CuttingLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerDeliveryAddress_CompanyId",
                table: "CustomerDeliveryAddress",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Customer_CompanyId",
                table: "Customer",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_CoolingLog_CompanyId",
                table: "CoolingLog",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Configuration_CompanyId",
                table: "Configuration",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Category_CompanyId",
                table: "Category",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BillOfMaterial_CompanyId",
                table: "BillOfMaterial",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_BilletHeatingCharge_CompanyId",
                table: "BilletHeatingCharge",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_Alloy_CompanyId",
                table: "Alloy",
                column: "CompanyId");

            migrationBuilder.AddForeignKey(
                name: "FK_Alloy_Company",
                table: "Alloy",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BilletHeatingCharge_Company",
                table: "BilletHeatingCharge",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_BillOfMaterial_Company",
                table: "BillOfMaterial",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Category_Company",
                table: "Category",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Configuration_Company",
                table: "Configuration",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CoolingLog_Company",
                table: "CoolingLog",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Customer_Company",
                table: "Customer",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerDeliveryAddress_Company",
                table: "CustomerDeliveryAddress",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CuttingLog_Company",
                table: "CuttingLog",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CuttingLogItem_Company",
                table: "CuttingLogItem",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DieBluePrints_Company",
                table: "DieBluePrints",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DieMaster_Company",
                table: "DieMaster",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DiePreparation_Company",
                table: "DiePreparation",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DieTrial_Company",
                table: "DieTrial",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentSequence_Company",
                table: "DocumentSequence",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtrusionRun_Company",
                table: "ExtrusionRun",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ExtrusionRunParameter_Company",
                table: "ExtrusionRunParameter",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_FinishMaster_Company",
                table: "FinishMaster",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_GoodsReceipt_Company",
                table: "GoodsReceipt",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_QualityCheck_Company",
                table: "InwardQualityCheck",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_InwardReturn_Company",
                table: "InwardReturn",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ItemMaster_Company",
                table: "ItemMaster",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobCard_Company",
                table: "JobCard",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_JobCardWorker_Company",
                table: "JobCardWorker",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Machine_Company",
                table: "Machine",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MachineProcessMapping_Company",
                table: "MachineProcessMapping",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MachineType_Company",
                table: "MachineType",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialIssue_Company",
                table: "MaterialIssue",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialRequest_Company",
                table: "MaterialRequest",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_MaterialReservation_Company",
                table: "MaterialReservation",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PackingType_Company",
                table: "PackingType",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessMaster_Company",
                table: "ProcessMaster",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProcessRouteMaster_Company",
                table: "ProcessRouteMaster",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionBatch_Company",
                table: "ProductionBatch",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionOperation_Company",
                table: "ProductionOperation",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionOperationOperator_Company",
                table: "ProductionOperationOperator",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionOrder_Company",
                table: "ProductionOrder",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionOutput_Company",
                table: "ProductionOutput",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProductionRejection_Company",
                table: "ProductionRejection",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ProfileMaster_Company",
                table: "ProfileMaster",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RawMaterialLot_Company",
                table: "RawMaterialLot",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_ReasonCode_Company",
                table: "ReasonCode",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Role_Company",
                table: "Role",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalesOrder_Company",
                table: "SalesOrder",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_State_Company",
                table: "State",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StatusMaster_Company",
                table: "StatusMaster",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StockBalance_Company",
                table: "StockBalance",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_StretchingLog_Company",
                table: "StretchingLog",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Supplier_Company",
                table: "Supplier",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TechnicalFeasibilityReview_Company",
                table: "TechnicalFeasibilityReview",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Temper_Company",
                table: "Temper",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_TreatmentMaster_Company",
                table: "TreatmentMaster",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Uom_Company",
                table: "Uom",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Warehouse_Company",
                table: "Warehouse",
                column: "CompanyId",
                principalTable: "Company",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Alloy_Company",
                table: "Alloy");

            migrationBuilder.DropForeignKey(
                name: "FK_BilletHeatingCharge_Company",
                table: "BilletHeatingCharge");

            migrationBuilder.DropForeignKey(
                name: "FK_BillOfMaterial_Company",
                table: "BillOfMaterial");

            migrationBuilder.DropForeignKey(
                name: "FK_Category_Company",
                table: "Category");

            migrationBuilder.DropForeignKey(
                name: "FK_Configuration_Company",
                table: "Configuration");

            migrationBuilder.DropForeignKey(
                name: "FK_CoolingLog_Company",
                table: "CoolingLog");

            migrationBuilder.DropForeignKey(
                name: "FK_Customer_Company",
                table: "Customer");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerDeliveryAddress_Company",
                table: "CustomerDeliveryAddress");

            migrationBuilder.DropForeignKey(
                name: "FK_CuttingLog_Company",
                table: "CuttingLog");

            migrationBuilder.DropForeignKey(
                name: "FK_CuttingLogItem_Company",
                table: "CuttingLogItem");

            migrationBuilder.DropForeignKey(
                name: "FK_DieBluePrints_Company",
                table: "DieBluePrints");

            migrationBuilder.DropForeignKey(
                name: "FK_DieMaster_Company",
                table: "DieMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_DiePreparation_Company",
                table: "DiePreparation");

            migrationBuilder.DropForeignKey(
                name: "FK_DieTrial_Company",
                table: "DieTrial");

            migrationBuilder.DropForeignKey(
                name: "FK_DocumentSequence_Company",
                table: "DocumentSequence");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtrusionRun_Company",
                table: "ExtrusionRun");

            migrationBuilder.DropForeignKey(
                name: "FK_ExtrusionRunParameter_Company",
                table: "ExtrusionRunParameter");

            migrationBuilder.DropForeignKey(
                name: "FK_FinishMaster_Company",
                table: "FinishMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_GoodsReceipt_Company",
                table: "GoodsReceipt");

            migrationBuilder.DropForeignKey(
                name: "FK_QualityCheck_Company",
                table: "InwardQualityCheck");

            migrationBuilder.DropForeignKey(
                name: "FK_InwardReturn_Company",
                table: "InwardReturn");

            migrationBuilder.DropForeignKey(
                name: "FK_ItemMaster_Company",
                table: "ItemMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_JobCard_Company",
                table: "JobCard");

            migrationBuilder.DropForeignKey(
                name: "FK_JobCardWorker_Company",
                table: "JobCardWorker");

            migrationBuilder.DropForeignKey(
                name: "FK_Machine_Company",
                table: "Machine");

            migrationBuilder.DropForeignKey(
                name: "FK_MachineProcessMapping_Company",
                table: "MachineProcessMapping");

            migrationBuilder.DropForeignKey(
                name: "FK_MachineType_Company",
                table: "MachineType");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialIssue_Company",
                table: "MaterialIssue");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialRequest_Company",
                table: "MaterialRequest");

            migrationBuilder.DropForeignKey(
                name: "FK_MaterialReservation_Company",
                table: "MaterialReservation");

            migrationBuilder.DropForeignKey(
                name: "FK_PackingType_Company",
                table: "PackingType");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessMaster_Company",
                table: "ProcessMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_ProcessRouteMaster_Company",
                table: "ProcessRouteMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionBatch_Company",
                table: "ProductionBatch");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionOperation_Company",
                table: "ProductionOperation");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionOperationOperator_Company",
                table: "ProductionOperationOperator");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionOrder_Company",
                table: "ProductionOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionOutput_Company",
                table: "ProductionOutput");

            migrationBuilder.DropForeignKey(
                name: "FK_ProductionRejection_Company",
                table: "ProductionRejection");

            migrationBuilder.DropForeignKey(
                name: "FK_ProfileMaster_Company",
                table: "ProfileMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_RawMaterialLot_Company",
                table: "RawMaterialLot");

            migrationBuilder.DropForeignKey(
                name: "FK_ReasonCode_Company",
                table: "ReasonCode");

            migrationBuilder.DropForeignKey(
                name: "FK_Role_Company",
                table: "Role");

            migrationBuilder.DropForeignKey(
                name: "FK_SalesOrder_Company",
                table: "SalesOrder");

            migrationBuilder.DropForeignKey(
                name: "FK_State_Company",
                table: "State");

            migrationBuilder.DropForeignKey(
                name: "FK_StatusMaster_Company",
                table: "StatusMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_StockBalance_Company",
                table: "StockBalance");

            migrationBuilder.DropForeignKey(
                name: "FK_StretchingLog_Company",
                table: "StretchingLog");

            migrationBuilder.DropForeignKey(
                name: "FK_Supplier_Company",
                table: "Supplier");

            migrationBuilder.DropForeignKey(
                name: "FK_TechnicalFeasibilityReview_Company",
                table: "TechnicalFeasibilityReview");

            migrationBuilder.DropForeignKey(
                name: "FK_Temper_Company",
                table: "Temper");

            migrationBuilder.DropForeignKey(
                name: "FK_TreatmentMaster_Company",
                table: "TreatmentMaster");

            migrationBuilder.DropForeignKey(
                name: "FK_Uom_Company",
                table: "Uom");

            migrationBuilder.DropForeignKey(
                name: "FK_Warehouse_Company",
                table: "Warehouse");

            migrationBuilder.DropIndex(
                name: "IX_Warehouse_CompanyId",
                table: "Warehouse");

            migrationBuilder.DropIndex(
                name: "IX_Uom_CompanyId",
                table: "Uom");

            migrationBuilder.DropIndex(
                name: "IX_TreatmentMaster_CompanyId",
                table: "TreatmentMaster");

            migrationBuilder.DropIndex(
                name: "IX_Temper_CompanyId",
                table: "Temper");

            migrationBuilder.DropIndex(
                name: "IX_TechnicalFeasibilityReview_CompanyId",
                table: "TechnicalFeasibilityReview");

            migrationBuilder.DropIndex(
                name: "IX_Supplier_CompanyId",
                table: "Supplier");

            migrationBuilder.DropIndex(
                name: "IX_StretchingLog_CompanyId",
                table: "StretchingLog");

            migrationBuilder.DropIndex(
                name: "IX_StockBalance_CompanyId",
                table: "StockBalance");

            migrationBuilder.DropIndex(
                name: "IX_StatusMaster_CompanyId",
                table: "StatusMaster");

            migrationBuilder.DropIndex(
                name: "IX_State_CompanyId",
                table: "State");

            migrationBuilder.DropIndex(
                name: "IX_SalesOrder_CompanyId",
                table: "SalesOrder");

            migrationBuilder.DropIndex(
                name: "IX_Role_CompanyId",
                table: "Role");

            migrationBuilder.DropIndex(
                name: "IX_ReasonCode_CompanyId",
                table: "ReasonCode");

            migrationBuilder.DropIndex(
                name: "IX_RawMaterialLot_CompanyId",
                table: "RawMaterialLot");

            migrationBuilder.DropIndex(
                name: "IX_ProfileMaster_CompanyId",
                table: "ProfileMaster");

            migrationBuilder.DropIndex(
                name: "IX_ProductionRejection_CompanyId",
                table: "ProductionRejection");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOutput_CompanyId",
                table: "ProductionOutput");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOrder_CompanyId",
                table: "ProductionOrder");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperationOperator_CompanyId",
                table: "ProductionOperationOperator");

            migrationBuilder.DropIndex(
                name: "IX_ProductionOperation_CompanyId",
                table: "ProductionOperation");

            migrationBuilder.DropIndex(
                name: "IX_ProductionBatch_CompanyId",
                table: "ProductionBatch");

            migrationBuilder.DropIndex(
                name: "IX_ProcessRouteMaster_CompanyId",
                table: "ProcessRouteMaster");

            migrationBuilder.DropIndex(
                name: "IX_ProcessMaster_CompanyId",
                table: "ProcessMaster");

            migrationBuilder.DropIndex(
                name: "IX_PackingType_CompanyId",
                table: "PackingType");

            migrationBuilder.DropIndex(
                name: "IX_MaterialReservation_CompanyId",
                table: "MaterialReservation");

            migrationBuilder.DropIndex(
                name: "IX_MaterialRequest_CompanyId",
                table: "MaterialRequest");

            migrationBuilder.DropIndex(
                name: "IX_MaterialIssue_CompanyId",
                table: "MaterialIssue");

            migrationBuilder.DropIndex(
                name: "IX_MachineType_CompanyId",
                table: "MachineType");

            migrationBuilder.DropIndex(
                name: "IX_MachineProcessMapping_CompanyId",
                table: "MachineProcessMapping");

            migrationBuilder.DropIndex(
                name: "IX_Machine_CompanyId",
                table: "Machine");

            migrationBuilder.DropIndex(
                name: "IX_JobCardWorker_CompanyId",
                table: "JobCardWorker");

            migrationBuilder.DropIndex(
                name: "IX_JobCard_CompanyId",
                table: "JobCard");

            migrationBuilder.DropIndex(
                name: "IX_ItemMaster_CompanyId",
                table: "ItemMaster");

            migrationBuilder.DropIndex(
                name: "IX_InwardReturn_CompanyId",
                table: "InwardReturn");

            migrationBuilder.DropIndex(
                name: "IX_InwardQualityCheck_CompanyId",
                table: "InwardQualityCheck");

            migrationBuilder.DropIndex(
                name: "IX_GoodsReceipt_CompanyId",
                table: "GoodsReceipt");

            migrationBuilder.DropIndex(
                name: "IX_FinishMaster_CompanyId",
                table: "FinishMaster");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRunParameter_CompanyId",
                table: "ExtrusionRunParameter");

            migrationBuilder.DropIndex(
                name: "IX_ExtrusionRun_CompanyId",
                table: "ExtrusionRun");

            migrationBuilder.DropIndex(
                name: "IX_DocumentSequence_CompanyId",
                table: "DocumentSequence");

            migrationBuilder.DropIndex(
                name: "IX_DieTrial_CompanyId",
                table: "DieTrial");

            migrationBuilder.DropIndex(
                name: "IX_DiePreparation_CompanyId",
                table: "DiePreparation");

            migrationBuilder.DropIndex(
                name: "IX_DieMaster_CompanyId",
                table: "DieMaster");

            migrationBuilder.DropIndex(
                name: "IX_DieBluePrints_CompanyId",
                table: "DieBluePrints");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLogItem_CompanyId",
                table: "CuttingLogItem");

            migrationBuilder.DropIndex(
                name: "IX_CuttingLog_CompanyId",
                table: "CuttingLog");

            migrationBuilder.DropIndex(
                name: "IX_CustomerDeliveryAddress_CompanyId",
                table: "CustomerDeliveryAddress");

            migrationBuilder.DropIndex(
                name: "IX_Customer_CompanyId",
                table: "Customer");

            migrationBuilder.DropIndex(
                name: "IX_CoolingLog_CompanyId",
                table: "CoolingLog");

            migrationBuilder.DropIndex(
                name: "IX_Configuration_CompanyId",
                table: "Configuration");

            migrationBuilder.DropIndex(
                name: "IX_Category_CompanyId",
                table: "Category");

            migrationBuilder.DropIndex(
                name: "IX_BillOfMaterial_CompanyId",
                table: "BillOfMaterial");

            migrationBuilder.DropIndex(
                name: "IX_BilletHeatingCharge_CompanyId",
                table: "BilletHeatingCharge");

            migrationBuilder.DropIndex(
                name: "IX_Alloy_CompanyId",
                table: "Alloy");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Warehouse");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Uom");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "TreatmentMaster");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Temper");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "TechnicalFeasibilityReview");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Supplier");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "StretchingLog");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "StockBalance");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "StatusMaster");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "State");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "SalesOrder");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Role");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ReasonCode");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "RawMaterialLot");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProfileMaster");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProductionRejection");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProductionOutput");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProductionOrder");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProductionOperationOperator");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProductionOperation");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProductionBatch");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProcessRouteMaster");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ProcessMaster");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "PackingType");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "MaterialReservation");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "MaterialRequest");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "MaterialIssue");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "MachineType");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "MachineProcessMapping");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Machine");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "JobCardWorker");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "JobCard");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ItemMaster");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "InwardReturn");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "InwardQualityCheck");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "GoodsReceipt");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "FinishMaster");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ExtrusionRunParameter");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "ExtrusionRun");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "DocumentSequence");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "DieTrial");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "DiePreparation");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "DieMaster");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "DieBluePrints");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "CuttingLogItem");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "CuttingLog");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "CustomerDeliveryAddress");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Customer");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "CoolingLog");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Configuration");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Category");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "BillOfMaterial");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "BilletHeatingCharge");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "Alloy");
        }
    }
}
