table CUS_CustomerContact {
  Id int pk
  Name nvarchar(max)
  Email nvarchar(max)
  Phone nvarchar(max)
  Message nvarchar(max)
}

table SYS_Language {
  Id int pk
  Name nvarchar(max)
  FourDigitCode nvarchar(max)
  TwoDigitCode nvarchar(max)
  IsMainLanguage bool
  pathFlag nvarchar(max)
}

table CONF_WebsiteConfig {
  Id int pk
  cfPage nvarchar(max)
  cfConfigType nvarchar(max)
  ConfigName nvarchar(max)
  ConfigDescription nvarchar(max)
  ConfigKey nvarchar(max)
  ConfigValue nvarchar(max)
  pathGalerryArray nvarchar(max)
  IsActive bool
  IsUseForAllLanguage bool
}

table CONF_WebsiteConfig_Translator{
  Id int pk
  WebsiteConfigId int
  LanguageId int
  TranslateValue nvarchar(max)
  pathGalerryArray nvarchar(max)
}

table CATE_PostCategory{
  Id int pk
  Name nvarchar(max)
  Url nvarchar(max)
  cfPostCategoryType nvarchar(max)
  pathMenuIcon nvarchar(max)
  pathAvatarIcon nvarchar(max)
  pathBackground nvarchar(max)
  pathGalleryArray nvarchar(max)
  ParentId int
}

table CATE_PostCategory_Translator{
  Id int pk
  PostCategoryId int
  LanguageId int
  HeadingTitle nvarchar(max)
  Description nvarchar(max)
  ContentBody nvarchar(max)
  seoTitle nvarchar(max)
  seoDescription nvarchar(max)
  seoKeyword nvarchar(max)
  seoAuthorId int
  seoSchema nvarchar(max)
}

table CATE_ProductCategory {
  Id int pk
  Name nvarchar(max)
  Url nvarchar(max)
  cfProductCategoryType nvarchar(max)
  pathMenuIcon nvarchar(max)
  pathAvatarIcon nvarchar(max)
  pathBackground nvarchar(max)
  pathGalleryArray nvarchar(max)
  ParentId int
}

table CATE_ProductCategory_Translator {
  Id int pk
  ProductCategoryId int
  LanguageId int
  HeadingTitle nvarchar(max)
  Description nvarchar(max)
  ContentBody nvarchar(max)
  seoTitle nvarchar(max)
  seoDescription nvarchar(max)
  seoKeyword nvarchar(max)
  seoAuthorId int
  seoSchema nvarchar(max)
}

table PROD_Product {
  Id int pk
  Name nvarchar(max)
  Url nvarchar(max)
  pathAvatar nvarchar(max)
  pathGalleryArray nvarchar(max)
  cfProductType nvarchar(max)
  DefaultPrice decimal
  DiscountPrice decimal
  PriceAsCustomerPoint decimal
  Unit nvarchar(max)
  NumberOfStock decimal
  IsActive bool
  ParentId int
}

table PRO_Product_Translator {
  Id int pk
  ProductId int
  LanguageId int
  HeadingTitle nvarchar(max)
  Unit nvarchar(max)
  Description nvarchar(max)
  ContentBody nvarchar(max)
  IngredientArray nvarchar(max) // {ingredient: "", defaultChoosen: ""}
  DesignBlockArray nvarchar(max) //[{tit1le: "", description:"", galleryArray: "", group: ""}]
  seoTitle nvarchar(max)
  seoDescription nvarchar(max)
  seoKeyword nvarchar(max)
  seoAuthorId int
  seoSchema nvarchar(max)
}

table PRO_ProductInCategory {
  Id int pk
  ProductId int
  CategoryId int
  IsMainCategory bool
}

table POST_Post {
  Id int pk
  Name nvarchar(max)
  Url nvarchar(max)
  pathAvatar nvarchar(max)
  cfPostType nvarchar(max)
  IsActive bool
}

table POST_Post_Translator {
  Id int pk
  ProductId int
  LanguageId int
  HeadingTitle nvarchar(max)
  Description nvarchar(max)
  ContentBody nvarchar(max)
  DesignBlockArray nvarchar(max) //[{tit1le: "", description:"", galleryArray: "", group: ""}]
  seoTitle nvarchar(max)
  seoDescription nvarchar(max)
  seoKeyword nvarchar(max)
  seoAuthorId int
  seoSchema nvarchar(max)
}

table POST_PostInCategory {
  Id int pk
  PostId int
  PostCategoryId int
  IsMainCategory bool
}

table SEO_Author {
  Id int pk
  Name nvarchar(max)
  Url nvarchar(max)
  pathAvatar nvarchar(max)
  IsActive bool
}

table SEO_Author_Translator {
  Id int pk
  AuthorId int 
  LanguageId int
  HeadingTitle nvarchar(max)
  Description nvarchar(max)
  ContentBody nvarchar(max)
  DesignBlockArray nvarchar(max) //[{tit1le: "", description:"", galleryArray: "", group: ""}]
  seoTitle nvarchar(max)
  seoDescription nvarchar(max)
  seoKeyword nvarchar(max)
  seoSchema nvarchar(max)
}

table MENU_HeaderMenu {
  Id int pk
  Name nvarchar(max)
  Url nvarchar(max)
  pathIcon nvarchar(max)
  ParentId int 
}
table MENU_HeaderMenu_Translator{
  Id int pk
  Title nvarchar(max)
  LanguageId int
  MenuId int
}

table PRO_ComboInProduct {
  Id int pk
  Name nvarchar(max)
  Url nvarchar(max)
  ProductId int
  pathGalleryArray nvarchar(max)
  DefaultPrice decimal
  DiscountPrice decimal
  PriceAsCustomerPoint decimal
  IsActive bool
}

table PRO_ComboInProduct_Translator {
  Id int pk
  ComboId int
  LanguageId int
  HeadingTitle nvarchar(max)
  Unit nvarchar(max)
  Description nvarchar(max)
}

table PRO_ComboInProductDetail {
  Id int pk
  ComboId int
  ProductItemId int
  Quantity decimal
  DefaultPrice decimal
  DiscountPrice decimal
  PriceAsCustomerPoint decimal
}


Ref: "SYS_Language"."Id" < "CONF_WebsiteConfig_Translator"."LanguageId"

Ref: "CONF_WebsiteConfig"."Id" < "CONF_WebsiteConfig_Translator"."WebsiteConfigId"

Ref: "SYS_Language"."Id" < "CATE_PostCategory_Translator"."LanguageId"

Ref: "CATE_PostCategory"."Id" < "CATE_PostCategory_Translator"."PostCategoryId"

Ref: "PROD_Product"."Id" < "PRO_Product_Translator"."ProductId"

Ref: "SYS_Language"."Id" < "PRO_Product_Translator"."LanguageId"

Ref: "SYS_Language"."Id" < "CATE_ProductCategory_Translator"."LanguageId"

Ref: "CATE_ProductCategory"."Id" < "CATE_ProductCategory_Translator"."ProductCategoryId"

Ref: "CATE_ProductCategory"."Id" < "PRO_ProductInCategory"."CategoryId"

Ref: "PROD_Product"."Id" < "PRO_ProductInCategory"."ProductId"

Ref: "POST_Post"."Id" < "POST_PostInCategory"."PostId"

Ref: "CATE_PostCategory"."Id" < "POST_PostInCategory"."PostCategoryId"

Ref: "SEO_Author"."Id" < "SEO_Author_Translator"."AuthorId"

Ref: "PROD_Product"."Id" < "PRO_ComboInProduct"."ProductId"

Ref: "PRO_ComboInProduct"."Id" < "PRO_ComboInProduct_Translator"."ComboId"

Ref: "SYS_Language"."Id" < "PRO_ComboInProduct_Translator"."LanguageId"

Ref: "PRO_ComboInProduct"."Id" < "PRO_ComboInProductDetail"."ComboId"

Ref: "PROD_Product"."Id" < "PRO_ComboInProductDetail"."ProductItemId"

table FAB_FoodMenu {
  Id int pk
  Name nvarchar(max)
  Url nvarchar(max)
  IsShowHomePage bool
  pathGalleryArray nvarchar(max)
}

table FAB_FoodMenu_Translator {
  Id int pk
  LanguageId int
  FoodMenuId int
  HeadingTitle nvarchar(max)
  Description nvarchar(max)
  Content nvarchar(max)
  seoTitle nvarchar(max)
  seoDescription nvarchar(max)
  seoKeyword nvarchar(max)
  seoSeoAuthor nvarchar(max)
  seoSchema nvarchar(max)
}

table FAB_FoodMenuDetail {
  Id int pk
  FoodMenuId int
  ProductId int
  DisplayOrder int
  IsActive bool
}

Ref: "FAB_FoodMenu"."Id" < "FAB_FoodMenu_Translator"."FoodMenuId"

Ref: "SYS_Language"."Id" < "FAB_FoodMenu_Translator"."LanguageId"

Ref: "FAB_FoodMenu"."Id" < "FAB_FoodMenuDetail"."FoodMenuId"

Ref: "PROD_Product"."Id" < "FAB_FoodMenuDetail"."ProductId"

table PRO_PromotionCampaign {
  Id int pk
  Name nvarchar(max)
  Url nvarchar(max)
  UrlLandingPage nvarchar(max)
  TotalPush int
  TotalSeen int
  pathBanner nvarchar(max)
  pathGalleryArray nvarchar(max)
  DisplayPosition int
  StartDate datetime
  EndDate datetime
  IsActive bool
}

table PRO_PromotionCampaign_Translator {
  Id int pk
  PromotionCampaignId int
  LanguageId int
  HeadingTitle nvarchar(max)
  Description nvarchar(max)
  ContentBody nvarchar(max)
  DesignBlockArray nvarchar(max)
  seoTitle nvarchar(max)
  seoDescription nvarchar(max)
  seoKeyword nvarchar(max)
  seoSeoAuthor nvarchar(max)
  seoSchema nvarchar(max)
}

Ref: "PRO_PromotionCampaign"."Id" < "PRO_PromotionCampaign_Translator"."PromotionCampaignId"

Ref: "SYS_Language"."Id" < "PRO_PromotionCampaign_Translator"."LanguageId"

table VOU_VoucherGroup {
  Id int pk
  Name nvarchar(max)
  StartDate datetime
  EndDate datetime
  PromotionCampaignId int
  QuantityItem int
  TotalUsageLimit int
  LimitPerCustomer int
  DiscountType int
  DiscountValue decimal
  MaxDiscountValueAsCash decimal
  IsActive bool
}

table VOU_VoucherItem {
  Id int pk
  VoucherGroupId int
  ItemCode nvarchar(max)
  IsAllowMultipleUsed bool
  IsShareToCustomer bool
  SharingMethod int
  NumberOfUsed int
  IsActive bool
}

table VOU_VoucherUsedTransaction {
  Id int pk
  OrderId int
  CustomerId int
  VoucherGroupId int
  VoucherItemCode nvarchar(max)
  UsedTime datetime
  DiscountAmount decimal
}

Ref: "PRO_PromotionCampaign"."Id" < "VOU_VoucherGroup"."PromotionCampaignId"

Ref: "VOU_VoucherGroup"."Id" < "VOU_VoucherItem"."VoucherGroupId"

Ref: "VOU_VoucherGroup"."Id" < "VOU_VoucherUsedTransaction"."VoucherGroupId"

table CUS_Customer {
  Id int pk
  Name nvarchar(max)
  EmailAddress nvarchar(max)
  pathAvatar nvarchar(max)
  PhoneNumber nvarchar(max)
  CustomerPointLog decimal
  UserId int
  RegisterMethod int
}

table ORD_Order {
  Id int pk
  OrderCode nvarchar(max)
  CustomerId int
  LanguageId int
  LogPriceAsCash decimal
  LogPriceAsCustomerPoint decimal
  ShippingAddress nvarchar(max)
  OrderNode nvarchar(max)
  PaymentMethod nvarchar(max)
  PaymentStatus int
  PaymentRefKey nvarchar(max)
  CalculateCustomerPoint decimal
  VoucherGroupUsedId int
  VoucherItemCode nvarchar(max)
}

table ORD_OrderDetail {
  Id int pk
  OrderId int
  ProductId int
  ComboId int
  ChoosenIngredientArray nvarchar(max)
  Quantity decimal
  LogPrice decimal
  VoucherGroupUsedId int
  VoucherItemCode nvarchar(max)
}

table ORD_PaymentRef {
  Id int pk
  PaymentRef nvarchar(max)
  PaymentObject nvarchar(max)
}

table CUS_CustomerPoint_Transaction {
  Id int pk
  CustomerId int
  TransactionCode nvarchar(max)
  OrderId int
  Operator int
  PointLog decimal
}

Ref: "CUS_Customer"."Id" < "ORD_Order"."CustomerId"

Ref: "SYS_Language"."Id" < "ORD_Order"."LanguageId"

Ref: "ORD_Order"."Id" < "ORD_OrderDetail"."OrderId"

Ref: "PROD_Product"."Id" < "ORD_OrderDetail"."ProductId"

Ref: "PRO_ComboInProduct"."Id" < "ORD_OrderDetail"."ComboId"

Ref: "VOU_VoucherGroup"."Id" < "ORD_Order"."VoucherGroupUsedId"

Ref: "CUS_Customer"."Id" < "CUS_CustomerPoint_Transaction"."CustomerId"

Ref: "ORD_Order"."Id" < "CUS_CustomerPoint_Transaction"."OrderId"