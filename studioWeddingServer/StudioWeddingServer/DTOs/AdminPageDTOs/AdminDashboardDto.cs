namespace StudioWeddingServer.DTOs.AdminPageDTOs;

public class MonthlyRevenuePointDto
{
    public int Month { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int BookingCount { get; set; }
}

public class NamedCountPointDto
{
    public string Key { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public int Count { get; set; }
    public decimal Amount { get; set; }
}

public class TopItemMetricDto
{
    public string ItemType { get; set; } = string.Empty;
    public string ItemName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal TotalRevenue { get; set; }
}

public class UpcomingBookingRowDto
{
    public long BookingId { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerPhone { get; set; } = string.Empty;
    public DateOnly? EventDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AdminDashboardOverviewDto
{
    public int SelectedYear { get; set; }
    public List<int> AvailableYears { get; set; } = new();

    // KPI Cards
    public decimal TotalPaidRevenue { get; set; }
    public decimal CurrentMonthRevenue { get; set; }
    public decimal PreviousMonthRevenue { get; set; }
    public double RevenueGrowthPercent { get; set; }

    public int TotalBookings { get; set; }
    public int PendingBookings { get; set; }
    public int ConfirmedBookings { get; set; }
    public int CompletedBookings { get; set; }

    public int TotalCustomers { get; set; }
    public int NewCustomersThisMonth { get; set; }

    public double AverageRating { get; set; }
    public int PendingReviews { get; set; }
    public int NewContacts { get; set; }

    // Highcharts Series Data
    public List<MonthlyRevenuePointDto> MonthlyTrends { get; set; } = new();
    public List<NamedCountPointDto> BookingStatusDistribution { get; set; } = new();
    public List<TopItemMetricDto> TopItems { get; set; } = new();
    public List<NamedCountPointDto> PaymentMethodBreakdown { get; set; } = new();

    // Operational Tables
    public List<UpcomingBookingRowDto> UpcomingEvents { get; set; } = new();
    public List<UpcomingBookingRowDto> RecentBookings { get; set; } = new();
}

public class AdminDashboardResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public AdminDashboardOverviewDto? Data { get; set; }
}
