namespace PhoenixFly.Api.Authorization
{
    public static class PermissionCodes
    {
        // User Management
        public const string UserCreate = "User.Create";
        public const string UserUpdate = "User.Update";
        public const string UserDeactivate = "User.Deactivate";
        public const string UserAssignRole = "User.AssignRole";
        public const string RoleAssignPermission = "Role.AssignPermission";

        // Management Reports
        public const string CustomerReportGenerate = "Report.Customer.Generate";
        public const string ReservationReportGenerate = "Report.Reservation.Generate";
        public const string ReservationStatusReportGenerate = "Report.ReservationStatus.Generate";
        public const string ServiceTypeReportGenerate = "Report.ServiceType.Generate";
        public const string CancelledReservationReportGenerate = "Report.CancelledReservation.Generate";
        public const string EnquiryStatusReportView = "Report.EnquiryStatus.View";
        public const string ReportExport = "Report.Export";

        // Operations Management
        public const string EnquiryAssign = "Enquiry.Assign";
        public const string EnquiryUpdateStatus = "Enquiry.UpdateStatus";
        public const string ReservationUpdateStatus = "Reservation.UpdateStatus";
    }
}