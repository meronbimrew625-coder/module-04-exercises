namespace AddisEats.Api.Results;

public static class ErrorCatalogue
{
    public static readonly Error RestaurantNotFound =
        new("RESTAURANT_NOT_FOUND", "The requested restaurant was not found.", 404);
    public static readonly Error MenuItemNotFound =
        new("MENU_ITEM_NOT_FOUND", "One or more menu items were not found.", 404);
    public static readonly Error InvalidOrder =
        new("INVALID_ORDER", "The order request is invalid.", 400);
    public static readonly Error InvalidPhone =
        new("INVALID_PHONE", "The phone number is not a valid Ethiopian mobile number.", 400);
    public static readonly Error InvalidAmount =
        new("INVALID_ETB_AMOUNT", "The amount must be positive and have at most two decimal places.", 400);
    public static readonly Error OrderTotalTooLow =
        new("ORDER_TOTAL_TOO_LOW", "The calculated order total is below the minimum order amount of 50 ETB.", 422);
    public static readonly Error OrderNotFound =
        new("ORDER_NOT_FOUND", "The requested order was not found.", 404);
    public static readonly Error UnexpectedError =
        new("INTERNAL_ERROR", "An unexpected error occurred. Use the traceId when contacting support.", 500);
}
