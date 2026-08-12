namespace ammarha.Application.Features.Admin.Queries.GetAdminDashboard
{
    public class AdminDashboardDto
    {
        public int TotalClients { get; set; }
        public int TotalTechnicians { get; set; }
        public int NewRequestsToday { get; set; }
        public int InProgressRequests { get; set; }
        public int CompletedRequests { get; set; }
        public decimal MonthlyRevenue { get; set; }
        public decimal PendingCommissions { get; set; }
        public double CustomerSatisfactionRate { get; set; }
    }
}
