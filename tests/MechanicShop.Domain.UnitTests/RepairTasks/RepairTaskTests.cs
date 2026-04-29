using System.IO;

using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Enums;
using MechanicShop.Domain.RepairTasks.Parts;
using MechanicShop.Tests.Common.RepaireTasks;

using Xunit;

namespace MechanicShop.Domain.UnitTests.RepairTasks;

public class RepairTaskTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var id = Guid.NewGuid();
        const string nameEn = "SomeTask";
        const string nameAr = "مهمة ما";
        const decimal laborCost = 100m;
        const decimal partCost = 50m;
        const int partQuantity = 1;
        const RepairDurationInMinutes estimatedDurationInMin = RepairDurationInMinutes.Min30;
        List<Part> parts = [PartFactory.CreatePart(cost: partCost, quantity: partQuantity).Value];

        const decimal totalCost = (partCost * partQuantity) + laborCost;

        var result =
            RepairTask.Create(
                    id: id,
                    nameEn: nameEn,
                    nameAr: nameAr,
                    laborCost: laborCost,
                    estimatedDurationInMins: estimatedDurationInMin,
                    parts: parts);

        Assert.True(result.IsSuccess);

        var task = result.Value;

        Assert.Equal(id, task.Id);
        Assert.Equal(nameEn, task.Name.En);
        Assert.Equal(laborCost, task.LaborCost);
        Assert.Equal(estimatedDurationInMin, task.EstimatedDurationInMins);
        Assert.Single(task.Parts);
        Assert.Equal(totalCost, task.TotalCost);
    }

    [Fact]
    public void Create_WithEmptyName_ShouldFail()
    {
        const string nameEn = " ";

        var result = RepairTask.Create(
                    id: Guid.NewGuid(),
                    nameEn: nameEn,
                    nameAr: "مهمة",
                    laborCost: 100,
                    estimatedDurationInMins: RepairDurationInMinutes.Min30,
                    parts: [PartFactory.CreatePart().Value]);

        Assert.True(result.IsError);

        Assert.Equal(RepairTaskErrors.NameRequired.Code, result.TopError.Code);
    }

    [Fact]
    public void Create_WithInvalidLaborCost_ShouldFail()
    {
        const int laborCost = 0;

        var result = RepairTask.Create(
                    id: Guid.NewGuid(),
                    nameEn: "Brake Inspection",
                    nameAr: "فحص الفرامل",
                    laborCost: laborCost,
                    estimatedDurationInMins: RepairDurationInMinutes.Min30,
                    parts: [PartFactory.CreatePart().Value]);

        Assert.True(result.IsError);

        Assert.Equal(RepairTaskErrors.LaborCostInvalid.Code, result.TopError.Code);
    }

    [Fact]
    public void Create_WithInvalidDuration_ShouldFail()
    {
        const RepairDurationInMinutes invalidDurationValue = (RepairDurationInMinutes)999;

        var result = RepairTask.Create(
            id: Guid.NewGuid(),
            nameEn: "Brake Inspection",
            nameAr: "فحص الفرامل",
            laborCost: 100,
            estimatedDurationInMins: invalidDurationValue,
            parts: [PartFactory.CreatePart().Value]);

        Assert.True(result.IsError);

        Assert.Equal(RepairTaskErrors.DurationInvalid.Code, result.TopError.Code);
    }

    [Fact]
    public void UpsertParts_AddsNewPart_WhenNotExisting()
    {
        var task = RepairTaskFactory.CreateRepairTask().Value;
        var incoming = PartFactory.CreatePart().Value;

        var result = task.UpsertParts([incoming]);

        Assert.True(result.IsSuccess);
        Assert.Contains(incoming, task.Parts);
    }

    [Fact]
    public void UpsertParts_UpdatesExistingPart_WhenExisting()
    {
        var id = Guid.NewGuid();
        var original = PartFactory.CreatePart(id: id, nameEn: "Old", nameAr: "قديم", cost: 10, quantity: 2).Value;
        var task = RepairTaskFactory.CreateRepairTask(parts: [original]).Value;
        var incoming = PartFactory.CreatePart(id: id, nameEn: "New", nameAr: "جديد", cost: 20, quantity: 5).Value;

        var result = task.UpsertParts([incoming]);

        Assert.True(result.IsSuccess);
        var updated = task.Parts.First(p => p.Id == id);
        Assert.Equal("New", updated.Name.En);
        Assert.Equal(20m, updated.Cost);
        Assert.Equal(5, updated.Quantity);
    }

    [Fact]
    public void UpsertParts_RemovesMissingParts()
    {
        var keep = PartFactory.CreatePart().Value;
        var remove = PartFactory.CreatePart().Value;
        var task = RepairTaskFactory.CreateRepairTask(parts: [keep, remove]).Value;

        var result = task.UpsertParts([keep]);

        Assert.True(result.IsSuccess);
        Assert.Single(task.Parts, keep);
    }

    [Fact]
    public void Update_ShouldReturnSuccess_WithValidValues()
    {
        var task = RepairTaskFactory.CreateRepairTask().Value;

        var result = task.Update("Valid", "صالح", 123m, RepairDurationInMinutes.Min30);

        Assert.True(result.IsSuccess);
        Assert.Equal("Valid", task.Name.En);
        Assert.Equal(123m, task.LaborCost);
        Assert.Equal(RepairDurationInMinutes.Min30, task.EstimatedDurationInMins);
    }

    [Theory]
    [InlineData("", "عربي", 1, RepairDurationInMinutes.Min30, false)]
    [InlineData("  ", "عربي", 1, RepairDurationInMinutes.Min30, false)]
    [InlineData("Name", "عربي", 0, RepairDurationInMinutes.Min30, false)]
    [InlineData("Name", "عربي", 10001, RepairDurationInMinutes.Min30, false)]
    public void Update_ShouldReturnError_ForInvalidNameOrCost(string nameEn, string nameAr, decimal cost, RepairDurationInMinutes dur, bool expected)
    {
        var task = RepairTaskFactory.CreateRepairTask().Value;

        var result = task.Update(nameEn, nameAr, cost, dur);

        Assert.Equal(expected, result.IsSuccess);
    }

    [Fact]
    public void Update_ShouldReturnError_ForInvalidDuration()
    {
        var task = RepairTaskFactory.CreateRepairTask().Value;
        const RepairDurationInMinutes invalid = (RepairDurationInMinutes)999;

        var result = task.Update("Name", "اسم", 1m, invalid);

        Assert.False(result.IsSuccess);
        Assert.Equal(RepairTaskErrors.DurationInvalid.Code, result.TopError.Code);
    }
}