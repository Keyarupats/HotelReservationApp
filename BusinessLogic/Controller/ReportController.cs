using System.Collections.Generic;
using System.Linq;
using HotelReservation.BusinessLogic.Repository;
using Model;

namespace HotelReservation.BusinessLogic.Controller
{
    public class ReportController
    {
        private readonly ReportRepository reportRepository;

        public ReportController()
        {
            reportRepository = new ReportRepository();
        }

        public RevenueReportSummary GetRevenueReport(int year, int? month, string tier = "ALL")
        {
            List<RevenueReportRow> rows = reportRepository.GetRevenueReport(year, month, tier);
            return new RevenueReportSummary
            {
                Rows = rows,
                TotalRevenue = rows.Sum(r => r.Revenue),
                TotalGuestCount = rows.Select(r => r.GuestId).Distinct().Count()
            };
        }

        public List<OccupancyReportRow> GetOccupancyReport(int year, int? month, string tier = "ALL")
        {
            return reportRepository.GetOccupancyReport(year, month, tier);
        }

        public List<GuestReportRow> GetGuestReport(int year, int? month, string tier = "ALL")
        {
            return reportRepository.GetGuestReport(year, month, tier);
        }

        public List<ReservationReportRow> GetReservationReport(int year, int? month, string tier = "ALL")
        {
            return reportRepository.GetReservationReport(year, month, tier);
        }
    }
}
