using System;
using System.Collections.Generic;
using System.Text;

namespace Store.Entities.Enums
{
    enum OrderStatus : int
    {
        PendingPayment,
        Processing,
        Shipped,
        Delivered
    }
}
