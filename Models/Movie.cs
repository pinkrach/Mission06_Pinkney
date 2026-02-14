using System.ComponentModel.DataAnnotations;

namespace Mission06_Pinkney.Models;

public class Movie
{
    //required fields
    [Key]
    [Required]
    public int MovieId { get; set; }
    
    [Required(ErrorMessage = "Title is required")]
    public string Title { get; set; }
    
    [Required(ErrorMessage = "Category is required")]
    public string Category { get; set; }
    
    [Required(ErrorMessage = "Year is required")]
    [Range(1888, 2100, ErrorMessage = "Year must be between 1888 and 2100.")]
    public int? Year { get; set; }
    
    [Required(ErrorMessage = "Director is required")]
    public string Director { get; set; }
   
    [Required(ErrorMessage = "Rating is required")]
    public string Rating { get; set; }
    
    //not required
    public bool? Edited  { get; set; }
    
    public string? Lent { get; set; }
    
    [MaxLength(25, ErrorMessage = "Notes cannot exceed 25 characters")]
    public string? Notes { get; set; }
    
}