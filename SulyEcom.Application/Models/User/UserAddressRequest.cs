namespace SulyEcom.Application.Models.User;
public record UserAddressRequest(
    string UserAddressTitle,
    string ReceiverName,
    string ReceiverSurname,
    string ReceiverPhone,
    string ReceiverEmailAddress,
    int ReceiverCityID,
    int ReceiverDistrictID,
    string ReceiverFullAddress
);
