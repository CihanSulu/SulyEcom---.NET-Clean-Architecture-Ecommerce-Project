using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SulyEcom.Persistence.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tbl_categories",
                columns: table => new
                {
                    category_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    category_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    category_slug = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    category_cover_image = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    category_parentid = table.Column<int>(type: "int", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_categories", x => x.category_id);
                    table.ForeignKey(
                        name: "FK_tbl_categories_tbl_categories_category_parentid",
                        column: x => x.category_parentid,
                        principalTable: "tbl_categories",
                        principalColumn: "category_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_coupons",
                columns: table => new
                {
                    coupon_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    coupon_code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    coupon_description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    coupon_type = table.Column<int>(type: "int", nullable: false),
                    coupon_value = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    coupon_min_cart_total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    coupon_max_cart_total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    coupon_is_member_only = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    coupon_usage_limit_per_user = table.Column<int>(type: "int", nullable: true),
                    coupon_is_active = table.Column<bool>(type: "bit", nullable: false),
                    coupon_total_usage_limit = table.Column<int>(type: "int", nullable: true),
                    coupon_start_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    coupon_end_date = table.Column<DateTime>(type: "datetime2", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_coupons", x => x.coupon_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_location_cities",
                columns: table => new
                {
                    city_id = table.Column<int>(type: "int", nullable: false),
                    city_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_location_cities", x => x.city_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_products",
                columns: table => new
                {
                    product_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    product_name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    product_slug = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    product_description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    product_price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    product_stock = table.Column<int>(type: "int", nullable: false),
                    product_is_popular = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_products", x => x.product_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_siteconfig",
                columns: table => new
                {
                    config_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    config_sitename = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConfigSiteFavicon = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_logo1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_logo2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_footerdescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_aboutdescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_phone1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_phone2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_emailaddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_address1 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_address2 = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_whatsapp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_facebookurl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_instagramurl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_xurl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_youtubeurl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    config_telegramurl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_siteconfig", x => x.config_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_sliders",
                columns: table => new
                {
                    slider_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    slider_title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    slider_description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    slider_url = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    SliderRanking = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_sliders", x => x.slider_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_users",
                columns: table => new
                {
                    user_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    user_surname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    user_email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    user_phone_number = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    user_password_hash = table.Column<string>(type: "varchar(256)", unicode: false, maxLength: 256, nullable: false),
                    user_role = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_users", x => x.user_id);
                });

            migrationBuilder.CreateTable(
                name: "tbl_coupon_categories",
                columns: table => new
                {
                    coupon_category_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    coupon_id = table.Column<int>(type: "int", nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_coupon_categories", x => x.coupon_category_id);
                    table.ForeignKey(
                        name: "FK_tbl_coupon_categories_tbl_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "tbl_categories",
                        principalColumn: "category_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_coupon_categories_tbl_coupons_coupon_id",
                        column: x => x.coupon_id,
                        principalTable: "tbl_coupons",
                        principalColumn: "coupon_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_location_districts",
                columns: table => new
                {
                    district_id = table.Column<int>(type: "int", nullable: false),
                    district_city_id = table.Column<int>(type: "int", nullable: false),
                    district_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_location_districts", x => x.district_id);
                    table.ForeignKey(
                        name: "FK_tbl_location_districts_tbl_location_cities_district_city_id",
                        column: x => x.district_city_id,
                        principalTable: "tbl_location_cities",
                        principalColumn: "city_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_product_categories",
                columns: table => new
                {
                    product_category_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    category_id = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_product_categories", x => x.product_category_id);
                    table.ForeignKey(
                        name: "FK_tbl_product_categories_tbl_categories_category_id",
                        column: x => x.category_id,
                        principalTable: "tbl_categories",
                        principalColumn: "category_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_product_categories_tbl_products_product_id",
                        column: x => x.product_id,
                        principalTable: "tbl_products",
                        principalColumn: "product_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_product_comments",
                columns: table => new
                {
                    product_comment_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    comment_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    comment_surname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    comment_star = table.Column<int>(type: "int", nullable: false),
                    comment_content = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_product_comments", x => x.product_comment_id);
                    table.ForeignKey(
                        name: "FK_tbl_product_comments_tbl_products_product_id",
                        column: x => x.product_id,
                        principalTable: "tbl_products",
                        principalColumn: "product_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_product_discounts",
                columns: table => new
                {
                    product_discount_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    product_discount_type = table.Column<int>(type: "int", nullable: false),
                    product_discount_value = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_product_discounts", x => x.product_discount_id);
                    table.ForeignKey(
                        name: "FK_tbl_product_discounts_tbl_products_product_id",
                        column: x => x.product_id,
                        principalTable: "tbl_products",
                        principalColumn: "product_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_product_images",
                columns: table => new
                {
                    product_image_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    product_image_original = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: false),
                    product_image_medium = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: false),
                    product_image_large = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: false),
                    product_image_original_thumbnail = table.Column<string>(type: "varchar(300)", unicode: false, maxLength: 300, nullable: false),
                    product_image_is_cover = table.Column<bool>(type: "bit", nullable: false),
                    product_image_ranking = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_product_images", x => x.product_image_id);
                    table.ForeignKey(
                        name: "FK_tbl_product_images_tbl_products_product_id",
                        column: x => x.product_id,
                        principalTable: "tbl_products",
                        principalColumn: "product_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_user_carts",
                columns: table => new
                {
                    user_cart_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    cart_quantity = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_user_carts", x => x.user_cart_id);
                    table.ForeignKey(
                        name: "FK_tbl_user_carts_tbl_products_product_id",
                        column: x => x.product_id,
                        principalTable: "tbl_products",
                        principalColumn: "product_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_user_carts_tbl_users_user_id",
                        column: x => x.user_id,
                        principalTable: "tbl_users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_user_refresh_tokens",
                columns: table => new
                {
                    user_refresh_token_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    refresh_token = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    refresh_token_expire_minute = table.Column<int>(type: "int", nullable: false),
                    refresh_token_expire_date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_user_refresh_tokens", x => x.user_refresh_token_id);
                    table.ForeignKey(
                        name: "FK_tbl_user_refresh_tokens_tbl_users_user_id",
                        column: x => x.user_id,
                        principalTable: "tbl_users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_user_wish_lists",
                columns: table => new
                {
                    user_wish_list_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_user_wish_lists", x => x.user_wish_list_id);
                    table.ForeignKey(
                        name: "FK_tbl_user_wish_lists_tbl_products_product_id",
                        column: x => x.product_id,
                        principalTable: "tbl_products",
                        principalColumn: "product_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_user_wish_lists_tbl_users_user_id",
                        column: x => x.user_id,
                        principalTable: "tbl_users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_user_addresses",
                columns: table => new
                {
                    user_address_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    user_id = table.Column<int>(type: "int", nullable: false),
                    user_address_title = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    receiver_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    receiver_surname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    receiver_phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    receiver_email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    receiver_city_id = table.Column<int>(type: "int", nullable: false),
                    receiver_district_id = table.Column<int>(type: "int", nullable: false),
                    receiver_full_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_user_addresses", x => x.user_address_id);
                    table.ForeignKey(
                        name: "FK_tbl_user_addresses_tbl_location_cities_receiver_city_id",
                        column: x => x.receiver_city_id,
                        principalTable: "tbl_location_cities",
                        principalColumn: "city_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_user_addresses_tbl_location_districts_receiver_district_id",
                        column: x => x.receiver_district_id,
                        principalTable: "tbl_location_districts",
                        principalColumn: "district_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_user_addresses_tbl_users_user_id",
                        column: x => x.user_id,
                        principalTable: "tbl_users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_orders",
                columns: table => new
                {
                    order_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    order_code = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    order_cart_total = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    order_payment_type = table.Column<int>(type: "int", nullable: false),
                    order_status = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: true),
                    user_address_id = table.Column<int>(type: "int", nullable: true),
                    order_note = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    order_coupon_id = table.Column<int>(type: "int", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    receiver_name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    receiver_surname = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    receiver_phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    receiver_email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    receiver_city_id = table.Column<int>(type: "int", nullable: false),
                    receiver_district_id = table.Column<int>(type: "int", nullable: false),
                    receiver_full_address = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_orders", x => x.order_id);
                    table.ForeignKey(
                        name: "FK_tbl_orders_tbl_coupons_order_coupon_id",
                        column: x => x.order_coupon_id,
                        principalTable: "tbl_coupons",
                        principalColumn: "coupon_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_orders_tbl_location_cities_receiver_city_id",
                        column: x => x.receiver_city_id,
                        principalTable: "tbl_location_cities",
                        principalColumn: "city_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_orders_tbl_location_districts_receiver_district_id",
                        column: x => x.receiver_district_id,
                        principalTable: "tbl_location_districts",
                        principalColumn: "district_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_orders_tbl_user_addresses_user_address_id",
                        column: x => x.user_address_id,
                        principalTable: "tbl_user_addresses",
                        principalColumn: "user_address_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_orders_tbl_users_user_id",
                        column: x => x.user_id,
                        principalTable: "tbl_users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_coupon_logs",
                columns: table => new
                {
                    coupon_log_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    coupon_id = table.Column<int>(type: "int", nullable: false),
                    order_id = table.Column<int>(type: "int", nullable: false),
                    user_id = table.Column<int>(type: "int", nullable: true),
                    is_deleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    updated_at = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_coupon_logs", x => x.coupon_log_id);
                    table.ForeignKey(
                        name: "FK_tbl_coupon_logs_tbl_coupons_coupon_id",
                        column: x => x.coupon_id,
                        principalTable: "tbl_coupons",
                        principalColumn: "coupon_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_coupon_logs_tbl_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "tbl_orders",
                        principalColumn: "order_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_coupon_logs_tbl_users_user_id",
                        column: x => x.user_id,
                        principalTable: "tbl_users",
                        principalColumn: "user_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tbl_order_items",
                columns: table => new
                {
                    order_item_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    order_id = table.Column<int>(type: "int", nullable: false),
                    product_id = table.Column<int>(type: "int", nullable: false),
                    order_item_price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    order_item_quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tbl_order_items", x => x.order_item_id);
                    table.ForeignKey(
                        name: "FK_tbl_order_items_tbl_orders_order_id",
                        column: x => x.order_id,
                        principalTable: "tbl_orders",
                        principalColumn: "order_id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tbl_order_items_tbl_products_product_id",
                        column: x => x.product_id,
                        principalTable: "tbl_products",
                        principalColumn: "product_id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_categories_category_parentid",
                table: "tbl_categories",
                column: "category_parentid");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_categories_category_slug",
                table: "tbl_categories",
                column: "category_slug",
                unique: true,
                filter: "[category_slug] IS NOT NULL AND [is_deleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_coupon_categories_category_id",
                table: "tbl_coupon_categories",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_coupon_categories_coupon_id_category_id",
                table: "tbl_coupon_categories",
                columns: new[] { "coupon_id", "category_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_coupon_logs_coupon_id_user_id",
                table: "tbl_coupon_logs",
                columns: new[] { "coupon_id", "user_id" });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_coupon_logs_order_id",
                table: "tbl_coupon_logs",
                column: "order_id",
                unique: true,
                filter: "[is_deleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_coupon_logs_user_id",
                table: "tbl_coupon_logs",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_coupons_coupon_code",
                table: "tbl_coupons",
                column: "coupon_code",
                unique: true,
                filter: "[is_deleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_location_cities_city_name",
                table: "tbl_location_cities",
                column: "city_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_location_districts_district_city_id_district_name",
                table: "tbl_location_districts",
                columns: new[] { "district_city_id", "district_name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_order_items_order_id",
                table: "tbl_order_items",
                column: "order_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_order_items_product_id",
                table: "tbl_order_items",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_orders_order_code",
                table: "tbl_orders",
                column: "order_code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_orders_order_coupon_id",
                table: "tbl_orders",
                column: "order_coupon_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_orders_order_status_created_at",
                table: "tbl_orders",
                columns: new[] { "order_status", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_orders_receiver_city_id",
                table: "tbl_orders",
                column: "receiver_city_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_orders_receiver_district_id",
                table: "tbl_orders",
                column: "receiver_district_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_orders_user_address_id",
                table: "tbl_orders",
                column: "user_address_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_orders_user_id_created_at",
                table: "tbl_orders",
                columns: new[] { "user_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "IX_tbl_product_categories_category_id",
                table: "tbl_product_categories",
                column: "category_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_product_categories_product_id_category_id",
                table: "tbl_product_categories",
                columns: new[] { "product_id", "category_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_product_comments_product_id",
                table: "tbl_product_comments",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_product_discounts_product_id",
                table: "tbl_product_discounts",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_product_images_product_id",
                table: "tbl_product_images",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_products_product_slug",
                table: "tbl_products",
                column: "product_slug",
                unique: true,
                filter: "[is_deleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_addresses_receiver_city_id",
                table: "tbl_user_addresses",
                column: "receiver_city_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_addresses_receiver_district_id",
                table: "tbl_user_addresses",
                column: "receiver_district_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_addresses_user_id",
                table: "tbl_user_addresses",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_carts_product_id",
                table: "tbl_user_carts",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_carts_user_id_product_id",
                table: "tbl_user_carts",
                columns: new[] { "user_id", "product_id" },
                unique: true,
                filter: "[is_deleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_refresh_tokens_refresh_token",
                table: "tbl_user_refresh_tokens",
                column: "refresh_token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_refresh_tokens_user_id",
                table: "tbl_user_refresh_tokens",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_wish_lists_product_id",
                table: "tbl_user_wish_lists",
                column: "product_id");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_user_wish_lists_user_id_product_id",
                table: "tbl_user_wish_lists",
                columns: new[] { "user_id", "product_id" },
                unique: true,
                filter: "[is_deleted] = 0");

            migrationBuilder.CreateIndex(
                name: "IX_tbl_users_user_email",
                table: "tbl_users",
                column: "user_email",
                unique: true,
                filter: "[is_deleted] = 0");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tbl_coupon_categories");

            migrationBuilder.DropTable(
                name: "tbl_coupon_logs");

            migrationBuilder.DropTable(
                name: "tbl_order_items");

            migrationBuilder.DropTable(
                name: "tbl_product_categories");

            migrationBuilder.DropTable(
                name: "tbl_product_comments");

            migrationBuilder.DropTable(
                name: "tbl_product_discounts");

            migrationBuilder.DropTable(
                name: "tbl_product_images");

            migrationBuilder.DropTable(
                name: "tbl_siteconfig");

            migrationBuilder.DropTable(
                name: "tbl_sliders");

            migrationBuilder.DropTable(
                name: "tbl_user_carts");

            migrationBuilder.DropTable(
                name: "tbl_user_refresh_tokens");

            migrationBuilder.DropTable(
                name: "tbl_user_wish_lists");

            migrationBuilder.DropTable(
                name: "tbl_orders");

            migrationBuilder.DropTable(
                name: "tbl_categories");

            migrationBuilder.DropTable(
                name: "tbl_products");

            migrationBuilder.DropTable(
                name: "tbl_coupons");

            migrationBuilder.DropTable(
                name: "tbl_user_addresses");

            migrationBuilder.DropTable(
                name: "tbl_location_districts");

            migrationBuilder.DropTable(
                name: "tbl_users");

            migrationBuilder.DropTable(
                name: "tbl_location_cities");
        }
    }
}
