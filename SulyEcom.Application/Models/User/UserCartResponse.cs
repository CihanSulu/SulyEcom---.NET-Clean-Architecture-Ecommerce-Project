namespace SulyEcom.Application.Models.User;
public record UserCartResponse(
    int AddedCount,
    int UpdatedCount,
    int RemovedCount,
    List<int> NotFoundProductIDs
);