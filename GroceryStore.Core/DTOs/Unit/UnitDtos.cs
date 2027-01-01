namespace GroceryStore.Core.DTOs.Unit;

public sealed record CreateUnitDto(string UnitName);
public sealed record UpdateUnitDto(string UnitName);
public sealed record UnitResponseDto(int UnitId, string UnitName);