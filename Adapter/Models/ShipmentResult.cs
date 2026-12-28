using System;
using System.Collections.Generic;
using System.Text;

namespace Adapter.Models
{
	public record ShipmentResult(bool IsSuccess, string? TrackingCode, string? ErrorMessage = null); // DTO
}
