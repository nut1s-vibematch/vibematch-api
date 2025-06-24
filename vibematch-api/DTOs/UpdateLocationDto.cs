using System.ComponentModel.DataAnnotations;

namespace vibematch_api.DTOs;

public class UpdateLocationDto
{
    [Range(-90, 90, ErrorMessage = "Latitude should be between -90 and 90")]
    public float Latitude { get; set; }

    [Range(-180, 180, ErrorMessage = "Longitude should be between -180 to 180")]
    public float Longitude { get; set; }
}