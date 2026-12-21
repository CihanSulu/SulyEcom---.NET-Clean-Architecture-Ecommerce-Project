using AutoMapper;
using SulyEcom.Application.DTO.Base;
using SulyEcom.Application.DTO.Features.Users;
using SulyEcom.Application.Interfaces.Authorization;
using SulyEcom.Application.Interfaces.Base;
using SulyEcom.Application.Interfaces.Features.Guest.Users;
using SulyEcom.Application.Interfaces.Repositories.Locations;
using SulyEcom.Application.Interfaces.Repositories.Users;
using SulyEcom.Application.Interfaces.UnitOfWork;
using SulyEcom.Application.Models.User;
using SulyEcom.Domain.Entities.Users;
using System.Net;

namespace SulyEcom.Application.Features.Guest.Users
{
    public class UserAddressService(
        IUserAddressRepository _UserAddressRepository,
        IUserAuthorizationService _UserAuthorizationService,
        IDistrictRepository _DistrictRepository,
        IUnitOfWork _UnitOfWork,
        IMapper _Mapper
        ) : IUserAddressService
    {
        public async Task<IBaseResult> GetAddresses()
        {
            var User = _UserAuthorizationService.GetUser();

            var Addresses = await _UserAddressRepository.GetAddresses(User!.UserID);
            var AddressesDto = _Mapper.Map<List<UserAddressDto>>(Addresses);
            return BaseResult<List<UserAddressDto>>.Success(AddressesDto);
        }

        public async Task<IBaseResult> GetAddress(int Id)
        {
            var User = _UserAuthorizationService.GetUser();

            var Address = await _UserAddressRepository.GetAddress(User!.UserID, Id);
            if (Address is null) return BaseResult.Fail("Adres bulunamadı.", HttpStatusCode.NotFound);

            var AddressDto = _Mapper.Map<UserAddressDto>(Address);
            return BaseResult<UserAddressDto>.Success(AddressDto);
        }

        public async Task<IBaseResult> CreateAddress(UserAddressRequest Request)
        {
            var User = _UserAuthorizationService.GetUser();

            if (!await _DistrictRepository.AnyAsync(_ => _.DistrictID == Request.ReceiverDistrictID && _.DistrictCityID == Request.ReceiverCityID))
                return BaseResult.Fail("Seçilen ilçe, seçilen ile ait değil.", HttpStatusCode.BadRequest);

            var NewAddress = _Mapper.Map<UserAddress>(Request);
            NewAddress.UserAddressUserID = User!.UserID;
            await _UserAddressRepository.AddAsync(NewAddress);
            await _UnitOfWork.CommitAsync();
            return BaseResult.Success("Adres başarıyla eklendi.");
        }

        public async Task<IBaseResult> UpdateAddress(UserAddressRequest Request, int Id)
        {
            var User = _UserAuthorizationService.GetUser();

            var Address = _UserAddressRepository.Where(_ => _.UserAddressID == Id && _.UserAddressUserID == User!.UserID);
            if (Address is null) return BaseResult.Fail("Adres bulunamadı.", HttpStatusCode.NotFound);

            if (!await _DistrictRepository.AnyAsync(_ => _.DistrictID == Request.ReceiverDistrictID && _.DistrictCityID == Request.ReceiverCityID))
                return BaseResult.Fail("Seçilen ilçe, seçilen ile ait değil.", HttpStatusCode.BadRequest);

            _Mapper.Map(Request, Address);
            await _UnitOfWork.CommitAsync();
            return BaseResult.Success("Adres başarıyla güncellendi.");
        }

        public async Task<IBaseResult> DeleteAddress(int Id)
        {
            var User = _UserAuthorizationService.GetUser();

            var Address = _UserAddressRepository.Where(_ => _.UserAddressID == Id && _.UserAddressUserID == User!.UserID);
            if (Address is null) return BaseResult.Fail("Adres bulunamadı.", HttpStatusCode.NotFound);

            _UserAddressRepository.Delete(Address);
            await _UnitOfWork.CommitAsync();
            return BaseResult.Success("Adres başarıyla silindi.");
        }
    }
}
