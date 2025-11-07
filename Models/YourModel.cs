using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;



namespace YourNamespace.Models
{
    public class Comments
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("product_id")]
        public string? ProductId { get; set; }

        [Column("text")]
        public string? Text { get; set; }

        // Add other properties as needed
    }

    public class CommentDto
    {
        [Column("product_id")]
        public string? ProductId { get; set; }

        [Column("text")]
        public string? Text { get; set; }
    }

   
public class AddCompanyImageRequest
{
    public int CompanyId { get; set; }
    public string ImageUrl { get; set; }
}

    public class UserProfile
    {
        [Key]
        [Column("user_id")]
        public int UserId { get; set; }

        [Column("name")]
        public string? Name { get; set; }


        [Column("bio")]
        public string? Bio { get; set; }

        [Column("profile_image_url")]
        public string? ProfileImageUrl { get; set; }

        [Column("following")]
        public int? Following { get; set; }

        [Column("followers")]
        public int? Followers { get; set; }

        [Column("city")]
        public string? City { get; set; }

        [Column("country")]
        public string? Country { get; set; }

        [Column("phone")]
        public string? Phone { get; set; }

        [Column("email")]
        public string? Email { get; set; }

        [Column("birthday")]
        public DateTime? Birthday { get; set; }

        [Column("reviews")]
        public int? Reviews { get; set; }

        [Column("products_rated")]
        public int? ProductsRated { get; set; }
    }

    public class SocialPost
    {
        [Key]
        [Column("post_id")]
        public int PostId { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("post_header")]
        public string PostHeader { get; set; }

        [Column("content")]
        public string Content { get; set; }

        [Column("image_url")]
        public string ImageUrl { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }

        [Column("like_count")]
        public int LikeCount { get; set; }

        [Column("comment_count")]
        public int CommentCount { get; set; }

        [Column("bookmark_count")]
        public int BookmarkCount { get; set; }

        [Column("shares_count")]
        public int SharesCount { get; set; }
    }

public class ProductImage
{
    [Key]
    [Column("image_id")]
    public int ImageId { get; set; }

    [Column("image_url")]
    public string ImageUrl { get; set; }

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("product_id")]
    public int ProductId { get; set; }
}
public class AddProductImageRequest
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    public string ImageUrl { get; set; }
}

public class CreatePostRequest
{
    [Required]
    public string Header { get; set; }

    [Required]
    public string Content { get; set; }

    public string ImageUrl { get; set; }
}
    public class FeedItemDto
    {
        [Column("name")]
        public string Name { get; set; }

        [Column("review_id")]
        public int? ReviewId { get; set; }

        [Column("rating")]
        public int Rating { get; set; }

        [Column("average_rating")]
        public decimal? AverageRating { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("image_url")]
        public string ImageUrl { get; set; }
        [Column("profile_image_url")]
        public string ProfileImageUrl { get; set; } // Add this property
        
        [Column("content")]
        public string Content { get; set; }

        public string ProductName { get; set; } // New field
        public string CompanyName { get; set; } // New field
        public string PostHeader { get; set; } // New field for post header

        [Column("like_count")]
        public int? LikeCount { get; set; }

        [Column("comment_count")]
        public int? CommentCount { get; set; }

        [Column("bookmark_count")]
        public int? BookmarkCount { get; set; }

        [Column("shares_count")]
        public int? SharesCount { get; set; }

        [Column("type")]
        public string Type { get; set; }

          // ***** Add this for the product description *****
    public string? Description { get; set; }

    }

    public class CompanyDistributorReview
    {
        [Key]
        [Column("review_id")]
        public int ReviewId { get; set; }

        [Column("company_distributor_id")]
        public int CompanyDistributorId { get; set; }

        [Column("review_text")]
        public string ReviewText { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("is_company")]
        public bool IsCompany { get; set; }

        [Column("environmental_rating")]
        public decimal EnvironmentalRating { get; set; }

        [Column("social_rating")]
        public decimal SocialRating { get; set; }

        [Column("governance_rating")]
        public decimal GovernanceRating { get; set; }

        [Column("environmental_comment")]
        public string EnvironmentalComment { get; set; }

        [Column("social_comment")]
        public string SocialComment { get; set; }

        [Column("governance_comment")]
        public string GovernanceComment { get; set; }

        [Column("bookmark_count")]
        public int? BookmarkCount { get; set; }

        [Column("like_count")]
        public int? LikeCount { get; set; }

        [Column("comment_count")]
        public int? CommentCount { get; set; }

        [Column("shares_count")]
        public int? SharesCount { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

         [Column("average_rating")]
        public decimal AverageRating { get; set; }
    }

    public class Reviews
    {
        [Key]
        [Column("review_id")]
        public int ReviewId { get; set; }

        [Column("product_id")]
        public int ProductId { get; set; }

        [Column("user_id")]
        public int UserId { get; set; }

        [Column("rating")]
        public int? Rating { get; set; }



        [Column("review_text")]
        public string ReviewText { get; set; }

        [Column("created_at")]

        public DateTime CreatedAt { get; set; }

        [Column("bookmark_count")]
        public int? BookmarkCount { get; set; }

        [Column("like_count")]
        public int? LikeCount { get; set; }

        [Column("comment_count")]
        public int? CommentCount { get; set; }

        [Column("shares_count")]
        public int? SharesCount { get; set; }

         // Additional sustainability rating columns
    [Column("environmental_footprint_rating", TypeName = "decimal(3, 1)")]
    public decimal? EnvironmentalFootprintRating { get; set; }

    [Column("materials_and_resource_use_rating", TypeName = "decimal(3, 1)")]
    public decimal? MaterialsAndResourceUseRating { get; set; }

    [Column("product_lifecycle_and_durability_rating", TypeName = "decimal(3, 1)")]
    public decimal? ProductLifecycleAndDurabilityRating { get; set; }

    [Column("chemical_and_health_safety_rating", TypeName = "decimal(3, 1)")]
    public decimal? ChemicalAndHealthSafetyRating { get; set; }

    [Column("packaging_and_waste_reduction_rating", TypeName = "decimal(3, 1)")]
    public decimal? PackagingAndWasteReductionRating { get; set; }

    // Additional sustainability comment columns
    [Column("environmental_footprint_comment")]
    public string EnvironmentalFootprintComment { get; set; }

    [Column("materials_and_resource_use_comment")]
    public string MaterialsAndResourceUseComment { get; set; }

    [Column("product_lifecycle_and_durability_comment")]
    public string ProductLifecycleAndDurabilityComment { get; set; }

    [Column("chemical_and_health_safety_comment")]
    public string ChemicalAndHealthSafetyComment { get; set; }
    }

    public class CompanyImage
    {
        [Key]
        [Column("image_id")]
        public int ImageId { get; set; }

        [Column("image_url")]
        [MaxLength(255)]
        public string ImageUrl { get; set; }

        [Column("created_at")]
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public DateTime CreatedAt { get; set; }

        [ForeignKey("Company")]
        [Column("company_id")]
        public int? CompanyId { get; set; }



    }

    public class Product
    {
        [Key]
    [Column("product_id")]
    public int ProductId { get; set; }

    [JsonProperty("ProductName")]
    [Column("product_name")]
    public string ProductName { get; set; }

    [JsonProperty("ProductDescription")]
    [Column("description")]
    public string ProductDescription { get; set; }

    [JsonProperty("Barcode")]
    [Column("barcode")]
    public string Barcode { get; set; }

    [JsonProperty("CompanyId")]
    [Column("company_id")]
    public int? CompanyId { get; set; }

    [JsonProperty("ProductCategory")]
    [Column("product_category")]
    public int? ProductCategory { get; set; }



     [JsonProperty("CreatedAt")]
    [Column("created_at")]
    [DatabaseGenerated(DatabaseGeneratedOption.Computed)] // This tells EF to skip this column on insert
       public DateTime CreatedAt { get; set; } = DateTime.UtcNow;


    [JsonProperty("Brand")]
    [Column("brand")]
    public string Brand { get; set; }

    [JsonProperty("Upc")]
    [Column("upc")]
    public string? Upc { get; set; }

    [JsonProperty("Ean")]
    [Column("ean")]
    public string? Ean { get; set; }

    [JsonProperty("Jan")]
    [Column("jan")]
    public string Jan { get; set; }

    [JsonProperty("isbn")]
    [Column("isbn")]
    public string Isbn { get; set; }

    [JsonProperty("Mpn")]
    [Column("mpn")]
    public string? Mpn { get; set; }

    // [JsonProperty("Title")]
    // [Column("title")]
    // public string Title { get; set; }

    // [JsonProperty("ProductLine")]
    // [Column("product_line")]
    // public string ProductLine { get; set; }

    // [JsonProperty("ProductType")]
    // [Column("product_type")]
    // public string ProductType { get; set; }

    [JsonProperty("ProductHighlight")]
    [Column("product_highlight")]
    public string ProductHighlight { get; set; }

    // [JsonProperty("ProductUrl")]
    // [Column("product_url")]
    // public string ProductUrl { get; set; }

    // [JsonProperty("RetailPrice")]
    // [Column("retail_price")]
    // public string RetailPrice { get; set; }

    }
    public class Company
    {
       [Key]
        [Column("company_id")]
        public int CompanyId { get; set; }

        [Column("company_name")]
        public string Name { get; set; }

        [Column("company_description")]
        public string Description { get; set; }

        [Column("esg_score")]
    [Precision(5, 2)]
    public decimal? EsgScore { get; set; }

    [Column("environmental_score")]
    [Precision(5, 2)]
    public decimal? EnvironmentalScore { get; set; }

    [Column("social_score")]
    [Precision(5, 2)]
    public decimal? SocialScore { get; set; }

    [Column("governance_score")]
    [Precision(5, 2)]
    public decimal? GovernanceScore { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("country")]
        public string Country { get; set; }

        [Column("company_vat_number")]
        public string CompanyVatNumber { get; set; }

        [Column("reg_number")]
        public string RegNumber { get; set; }

        [Column("company_adress")]
        public string CompanyAddress { get; set; }


       

        

       

        // Other company-specific properties can go here
    }

public class ProductAttribute
{
        [Key]
            public int AttributeID { get; set; }
    public string AttributeName { get; set; }
}

public class ProductAttributeValueDto
{
    public int ProductId { get; set; }
    public int AttributeId { get; set; }
    public string Value { get; set; }
}


public class ProductAttributeValue
{
    public int ProductAttributeValueID { get; set; }
    public int ProductID { get; set; }
    public int AttributeID { get; set; }
    public string Value { get; set; }
}
   public class CompanyDto
{
    public string CompanyName { get; set; }
    public string CompanyDescription { get; set; }
    public string Country { get; set; }
    public string CompanyVatNumber { get; set; }
    public string RegNumber { get; set; }
    public string CompanyAddress { get; set; }
     public DateTime CreatedAt { get; set; }
}

public class ProductWithAttributesDto
{
    public string ProductName { get; set; }
    public string Description { get; set; }
    public string Barcode { get; set; }
    public int CompanyId { get; set; }
    public string Brand { get; set; }
    public int CategoryId { get; set; }
    public string ProductHighlight { get; set; }
    public List<AttributeDto> Attributes { get; set; }
}

public class AttributeDto
{
    public string Name { get; set; }
    public string Value { get; set; }
}

public class ProductCategory
{
     [Key]
    public int CategoryID { get; set; }
    public string? CategoryName { get; set; }
    public DateTime CreatedAt { get; set; }}


}