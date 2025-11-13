using Infinity.Ers.Configuration.Data;
using Infinity.Ers.Configuration.Models;
using Infinity.Ers.Data;
using Microsoft.Reporting.WebForms;
using System;
using System.Data;

namespace Infinity.Ers.ApplicationService
{
    public class ReportService : IReportService
    {
        public IErsBaseRepository<object> _reportRepository;
        public ReportService(IErsBaseRepository<object> reportRepository)
        {
            this._reportRepository = reportRepository;
        }
        public byte[] GetReportData(int reportId, string format)
        {
            ReportPropery parameter = ReportConfiguration.GetReportPropertyByReportId(reportId);
            System.Data.DataTable reportData = _reportRepository.ExecWithSqlQuery(string.Format("EXEC {0}", parameter.ProcedureName));
            var localReport = new LocalReport
            {
                DisplayName = ReportConfiguration.GetReport(reportId).ReportTitle,
                ReportEmbeddedResource = String.Format("Infinity.Ers.ApplicationService.Reports.{0}", parameter.RiportName),
                EnableHyperlinks = true
            };
            // Create a ReportDataSource object to add to the local report object.
            var reportDataSource = new ReportDataSource(parameter.DataSet, reportData);
            localReport.DataSources.Add(reportDataSource);
            // Render the report as PDF,Word,Excel,PPT.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render(format, null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }

        public DataTable GetApplicants()
        {
            string sqlQuery = String.Format(@"exec spDbfApplicants");
            System.Data.DataTable reportData = _reportRepository.ExecWithSqlQuery(sqlQuery);
            return reportData;
        }

        public byte[] GetEligiblePostReport(int circularId, string appicantId, bool estatus, string format)
        {

            System.Data.DataTable reportData = _reportRepository.ExecWithSqlQuery(string.Format("EXEC spApplicantPostEligibilityReport '{0}','{1}','{2}'", appicantId, circularId, estatus));
            var localReport = new LocalReport
            {
                DisplayName = "ApplicntEligiblePost",
                ReportEmbeddedResource = String.Format("Infinity.Ers.ApplicationService.Reports.{0}", "ApplicantEliginlePostReport.rdlc"),
                EnableHyperlinks = true
            };
            // Create a ReportDataSource object to add to the local report object.
            var reportDataSource = new ReportDataSource("ApplicantEligiblePostDSet", reportData);
            localReport.DataSources.Add(reportDataSource);
            // Render the report as PDF,Word,Excel,PPT.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render(format, null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }

        public DataTable GetCircularWiseApplicantListDataBaseFile(int circularId, int circularDetailId)
        {
            string sqlQuery = String.Format(@"exec  spGetCircularWiseApplicant {0},{1}", circularId, circularDetailId);
            System.Data.DataTable reportData = _reportRepository.ExecWithSqlQuery(sqlQuery);
            return reportData;
        }

        public byte[] GetCircularWiseApplicationSummary(int circularId,string format)
        {
            string sqlQuery = String.Format(@"exec [spCircularApplicationSummary] '{0}'", circularId);
            System.Data.DataTable reportData = _reportRepository.ExecWithSqlQuery(sqlQuery);

            var localReport = new LocalReport
            {
                DisplayName = "Circular Status",
                ReportEmbeddedResource = String.Format("Infinity.Ers.ApplicationService.Reports.{0}", "CircularApplicationSummary.rdlc"),
                EnableHyperlinks = true
            };
            // Create a ReportDataSource object to add to the local report object.
            var reportDataSource = new ReportDataSource("CircularAppSummaryDSet", reportData);
            localReport.DataSources.Add(reportDataSource);
            // Render the report as PDF,Word,Excel,PPT.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render(format, null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }

        public byte[] GetNonCircularWiseApplicationsStatus(int circularId, string format)
        {
            string sqlQuery = String.Format(@"exec [spCircularApplicationSummary] '{0}'", circularId);
            System.Data.DataTable reportData = _reportRepository.ExecWithSqlQuery(sqlQuery);

            var localReport = new LocalReport
            {
                DisplayName = "Non cadre circular status",
                ReportEmbeddedResource = String.Format("Infinity.Ers.ApplicationService.Reports.{0}", "PostWiseNonCaderApplicationReport.rdlc"),
                EnableHyperlinks = true
            };
            // Create a ReportDataSource object to add to the local report object.
            var reportDataSource = new ReportDataSource("PostWiseAppDset", reportData);
            localReport.DataSources.Add(reportDataSource);
            // Render the report as PDF,Word,Excel,PPT.
            Warning[] warnings;
            string[] streams;
            string mimeType, encoding, fileNameExtension;
            var renderedReport = localReport.Render(format, null, out mimeType, out encoding, out fileNameExtension, out streams, out warnings);
            return renderedReport;
        }
    }
}
