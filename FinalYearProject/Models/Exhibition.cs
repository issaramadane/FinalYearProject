using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace FinalYearProject.Models
{
    public class Exhibition
    {
        public int Id { get; set; }

        [ValidateNever]
        public string UserId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter exhibition name.")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter exhibition location.")]
        public string Location { get; set; }

        [Required(ErrorMessage = "Please select start date and time.")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "Please select end date and time.")]
        public DateTime EndDate { get; set; }

        public string? Description { get; set; }

        public bool IsPublished { get; set; } = false;

        public string? ImageUrl { get; set; }

        // Room size - entered when creating the exhibition
        [Range(1, 500)]
        public double RoomLength { get; set; } = 30; // in meters, e.g. 40

        [Range(1, 500)]
        public double RoomWidth { get; set; } = 30; // in meters, e.g. 30

        [Range(1, 100)]
        public double RoomHeight { get; set; } = 5; // in meters, e.g. 5 - for volume / decoration cost
    }
}