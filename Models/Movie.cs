using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Mission06_Pinkney.Models;

public partial class Movie
{
    [Key]
    [Required]
    public int MovieId { get; set; }

    public int? CategoryId { get; set; }
    
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; } = null!;
    
    //Set the range of year to reasonable values
    [Required(ErrorMessage = "Year is required")]
    [Range(1888, 2100, ErrorMessage = "Year must be between 1888 and 2100.")]
    public int Year { get; set; }

    public string? Director { get; set; }

    public string? Rating { get; set; }

    [Required(ErrorMessage = "Edited is required")]
    public int Edited { get; set; }

    public string? LentTo { get; set; }

    [Required(ErrorMessage = "Copied To Plex is required")] 
    public int CopiedToPlex { get; set; }

    public string? Notes { get; set; }

    public virtual Category? Category { get; set; }
}
