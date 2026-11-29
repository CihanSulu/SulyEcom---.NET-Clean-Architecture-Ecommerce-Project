using SulyEcom.Application.Interfaces.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SulyEcom.Application.Interfaces.Features.Guest.Enums
{
    public interface IEnumService
    {
        IBaseResult GetDiscountTypes();
        IBaseResult GetOrderTypes();
        IBaseResult GetOrderPaymentTypes();
        IBaseResult GetProductCommentStars();
        IBaseResult GetUserRoles();
    }
}
