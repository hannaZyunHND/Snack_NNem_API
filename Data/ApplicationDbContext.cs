using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Snack_NNem_BE.Models;

namespace Snack_NNem_BE.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {

        }

        public virtual DbSet<SYS_Config> SYS_Configs { get; set; }
        public virtual DbSet<CUS_CustomerContact> CUS_CustomerContacts { get; set; }
        public virtual DbSet<CUS_Customer> CUS_Customers { get; set; }
        public virtual DbSet<CUS_CustomerPoint_Transaction> CUS_CustomerPoint_Transactions { get; set; }
        public virtual DbSet<SYS_Language> SYS_Languages { get; set; }
        public virtual DbSet<CONF_WebsiteConfig> CONF_WebsiteConfigs { get; set; }
        public virtual DbSet<CONF_WebsiteConfig_Translator> CONF_WebsiteConfig_Translators { get; set; }
        public virtual DbSet<CATE_PostCategory> CATE_PostCategories { get; set; }
        public virtual DbSet<CATE_PostCategory_Translator> CATE_PostCategory_Translators { get; set; }
        public virtual DbSet<CATE_ProductCategory> CATE_ProductCategories { get; set; }
        public virtual DbSet<CATE_ProductCategory_Translator> CATE_ProductCategory_Translators { get; set; }
        public virtual DbSet<PROD_Product> PROD_Products { get; set; }
        public virtual DbSet<PRO_Product_Translator> PRO_Product_Translators { get; set; }
        public virtual DbSet<PRO_ProductInCategory> PRO_ProductInCategories { get; set; }
        public virtual DbSet<POST_Post> POST_Posts { get; set; }
        public virtual DbSet<POST_Post_Translator> POST_Post_Translators { get; set; }
        public virtual DbSet<POST_PostInCategory> POST_PostInCategories { get; set; }
        public virtual DbSet<SEO_Author> SEO_Authors { get; set; }
        public virtual DbSet<SEO_Author_Translator> SEO_Author_Translators { get; set; }
        public virtual DbSet<MENU_HeaderMenu> MENU_HeaderMenus { get; set; }
        public virtual DbSet<MENU_HeaderMenu_Translator> MENU_HeaderMenu_Translators { get; set; }
        public virtual DbSet<PRO_ComboInProduct> PRO_ComboInProducts { get; set; }
        public virtual DbSet<PRO_ComboInProduct_Translator> PRO_ComboInProduct_Translators { get; set; }
        public virtual DbSet<PRO_ComboInProductDetail> PRO_ComboInProductDetails { get; set; }
        public virtual DbSet<FAB_FoodMenu> FAB_FoodMenus { get; set; }
        public virtual DbSet<FAB_FoodMenu_Translator> FAB_FoodMenu_Translators { get; set; }
        public virtual DbSet<FAB_FoodMenuDetail> FAB_FoodMenuDetails { get; set; }
        public virtual DbSet<PRO_PromotionCampaign> PRO_PromotionCampaigns { get; set; }
        public virtual DbSet<PRO_PromotionCampaign_Translator> PRO_PromotionCampaign_Translators { get; set; }
        public virtual DbSet<VOU_VoucherGroup> VOU_VoucherGroups { get; set; }
        public virtual DbSet<VOU_VoucherItem> VOU_VoucherItems { get; set; }
        public virtual DbSet<VOU_VoucherUsedTransaction> VOU_VoucherUsedTransactions { get; set; }
        public virtual DbSet<ORD_Order> ORD_Orders { get; set; }
        public virtual DbSet<ORD_OrderDetail> ORD_OrderDetails { get; set; }
        public virtual DbSet<ORD_PaymentRef> ORD_PaymentRefs { get; set; }
    }
}
