using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication1.Models
{
    public class EmployeePayroll
    {
        [Column("id")]
        public double? Id { get; set; }

        [Column("rn")]
        public int? Rn { get; set; }

        [Column("CONFIRMATION_NAME")]
        public string? ConfirmationName { get; set; }

        [Column("PERSON_ID")]
        public long? PersonId { get; set; }

        [Column("employeeId")]
        public long? EmployeeId { get; set; }

        [Column("WORK_ENTRY_DATE")]
        public DateTime? WorkEntryDate { get; set; }

        [Column("STAFF_ID")]
        public int? StaffId { get; set; }

        [Column("PIN_CODE")]
        public string? PinCode { get; set; }

        [Column("PERSON_CODE")]
        public string? PersonCode { get; set; }

        [Column("NAME")]
        public string? Name { get; set; }

        [Column("SURNAME")]
        public string? Surname { get; set; }

        [Column("MIDNAME")]
        public string? Midname { get; set; }

        [Column("FULL_NAME")]
        public string? FullName { get; set; }

        [Column("ORGANIZATION_NAME")]
        public string? OrganizationName { get; set; }

        [Column("IS_ON_PERMANENT_STAFF")]
        public bool? IsOnPermanentStaff { get; set; }

        [Column("IS_SEND_EMAIL")]
        public string? IsSendEmail { get; set; }

        [Column("PERSON_EMAIL")]
        public string? PersonEmail { get; set; }

        [Column("DEPARTMENT_NAME")]
        public string? DepartmentName { get; set; }

        [Column("POSITION_NAME")]
        public string? PositionName { get; set; }

        [Column("OFFICE_NAME")]
        public string? OfficeName { get; set; }

        [Column("PERSONNEL_TYPE_ID")]
        public int? PersonnelTypeId { get; set; }

        [Column("STATUS_TEXT")]
        public string? StatusText { get; set; }

        [Column("GENDER")]
        public char? Gender { get; set; }

        [Column("GENDER_TEXT")]
        public string? GenderText { get; set; }

        [Column("SECTION_NAME")]
        public string? SectionName { get; set; }

        [Column("STAFF_TYPE_ID")]
        public int? StaffTypeId { get; set; }

        [Column("SOCIAL_SECURITY_ID")]
        public string? SocialSecurityId { get; set; }

        [Column("CONTRACT_TEXT")]
        public string? ContractText { get; set; }

        [Column("payrollYear")]
        public short? PayrollYear { get; set; }

        [Column("payrollMonth")]
        public short? PayrollMonth { get; set; }

        [Column("PAYROLL_ORDER_NO")]
        public short? PayrollOrderNo { get; set; }

        [Column("payrollTypeId")]
        public int? PayrollTypeId { get; set; }

        [Column("PAYTYPE_NAME")]
        public string? PaytypeName { get; set; }

        [Column("CONTRACT_ID")]
        public int? ContractId { get; set; }

        [Column("organizationId")]
        public int? OrganizationId { get; set; }

        [Column("DEPARTMENT_ID")]
        public int? DepartmentId { get; set; }

        [Column("OFFICE_ID")]
        public int? OfficeId { get; set; }

        [Column("SECTION_ID")]
        public int? SectionId { get; set; }

        [Column("POSITION_ID")]
        public int? PositionId { get; set; }

        [Column("STAFF_STATUS")]
        public byte? StaffStatus { get; set; }

        [Column("PAYED")]
        public string? Payed { get; set; }

        [Column("PAYED_CODE")]
        public char? PayedCode { get; set; }

        [Column("PAYMENT_DATE")]
        public DateTime? PaymentDate { get; set; }

        [Column("CALCULATION_DATE")]
        public DateTime? CalculationDate { get; set; }

        [Column("NET_PAYED")]
        public decimal? saNetPayed { get; set; }

        [Column("NET_SALARY")]
        public decimal? NetSalary { get; set; }

        [Column("TOTAL_COST")]
        public decimal? TotalCost { get; set; }

        [Column("TOTAL_GROSS_SALARY")]
        public decimal? TotalGrossSalary { get; set; }

        [Column("GROSS_SALARAY")]
        public decimal? GrossSalary { get; set; }

        [Column("SALARY_CALCULATION_TYPE")]
        public char? SalaryCalculationType { get; set; }

        [Column("PAYROLL_START_DATE")]
        public DateTime? PayrollStartDate { get; set; }

        [Column("PAYROLL_END_DATE")]
        public DateTime? PayrollEndDate { get; set; }

        [Column("PAYROLL_ID")]
        public long? PayrollId { get; set; }

        [Column("SALARY_AMOUNT")]
        public decimal? SalaryAmount { get; set; }

        [Column("TOTAL_DEDUCT")]
        public decimal? TotalDeduct { get; set; }

        [Column("WORKED_DAYS")]
        public int? WorkedDays { get; set; }

        [Column("ILLNESS_DAYS")]
        public int? IllnessDays { get; set; }

        [Column("VACATION_DAYS")]
        public int? VacationDays { get; set; }

        [Column("workHoursNorm")]
        public decimal? WorkHoursNorm { get; set; }

        [Column("workedHours")]
        public decimal? WorkedHours { get; set; }

        [Column("SOCIAL_DISCOUNT")]
        public int? SocialDiscount { get; set; }

        [Column("ACCOUNT_MIDNAME")]
        public string? AccountMidname { get; set; }

        [Column("WORK_CONDITION_ID")]
        public int? WorkConditionId { get; set; }

        [Column("WORK_CONDITION_TEXT")]
        public int? WorkConditionText { get; set; }

        [Column("STEP_TEXT")]
        public int? StepText { get; set; }

        [Column("GRADE_TEXT")]
        public int? GradeText { get; set; }

        [Column("GRADE_ID")]
        public int? GradeId { get; set; }

        [Column("STEP_ID")]
        public int? StepId { get; set; }

        [Column("SALARY_GROUP_TEXT")]
        public int? SalaryGroupText { get; set; }

        [Column("TAX_FREE")]
        public decimal? TaxFree { get; set; }

        [Column("EMP_STATUS")]
        public short? EmpStatus { get; set; }

        [Column("MVAZIFA")]
        public decimal? MVazifa { get; set; }

        [Column("MKAYLIQ")]
        public decimal? MKayliq { get; set; }

        [Column("MZTAHSIL")]
        public decimal? MZTahsil { get; set; }

        [Column("XSTLK")]
        public decimal? XSTLK { get; set; }

        [Column("EXUSUSI")]
        public decimal? EXususi { get; set; }

        [Column("EBAYRAM")]
        public decimal? EBayram { get; set; }

        [Column("EIKIQAT")]
        public decimal? EIkiqat { get; set; }

        [Column("EMUVEVEZ")]
        public decimal? EMUVevez { get; set; }

        [Column("EVEZ")]
        public decimal? EVEZ { get; set; }

        [Column("DMZEMEK")]
        public decimal? DMZemek { get; set; }

        [Column("MZKECICI")]
        public decimal? MZKecici { get; set; }

        [Column("TAVANS")]
        public decimal? TAvans { get; set; }

        [Column("THAODENIS")]
        public decimal? THAOdenis { get; set; }

        [Column("TGV")]
        public decimal? TGV { get; set; }

        [Column("TDSMF3")]
        public decimal? TDSMF3 { get; set; }

        [Column("TMIHIB")]
        public decimal? TMihib { get; set; }

        [Column("TBORC")]
        public decimal? TBorc { get; set; }

        [Column("TICRA")]
        public decimal? TICRA { get; set; }

        [Column("EBAYIKIQAT")]
        public decimal? EBAYIKIQAT { get; set; }

        [Column("EVAZIFAS")]
        public decimal? EVazifas { get; set; }

        [Column("EEZAM")]
        public decimal? EEZam { get; set; }

        [Column("MZEMEKNOVBE1")]
        public decimal? MZEMEKNOVBE1 { get; set; }

        [Column("DBORC")]
        public decimal? DBORC { get; set; }

        [Column("MZEMEKCARI")]
        public decimal? MZEMEKCARI { get; set; }

        [Column("TALIMENT")]
        public decimal? TAliment { get; set; }

        [Column("TARTIQ")]
        public decimal? TArtiq { get; set; }

        [Column("TMEZUN")]
        public decimal? TMEZUN { get; set; }

        [Column("MHOURS")]
        public decimal? MHours { get; set; }

        [Column("MKOMPENS")]
        public decimal? MKompens { get; set; }

        [Column("TMEZCARGV")]
        public decimal? TMEZCARGV { get; set; }

        [Column("TNOVMEZGV")]
        public decimal? TNOVMEZGV { get; set; }

        [Column("MVACCURMON")]
        public decimal? MVACCURMON { get; set; }

        [Column("MVACCALCNEXT")]
        public decimal? MVACCALCNEXT { get; set; }

        [Column("TVACCURPRTAX")]
        public decimal? TVACCURPRTAX { get; set; }

        [Column("TVACCURNEXTTAX")]
        public decimal? TVACCURNEXTTAX { get; set; }

        [Column("EBAYIKIQATQR")]
        public decimal? EBAYIKIQATQR { get; set; }

        [Column("EMUVEVEZF")]
        public decimal? EMUVEVEZF { get; set; }

        [Column("EVEZF")]
        public decimal? EVEZF { get; set; }

        [Column("ISALARY")]
        public decimal? ISalary { get; set; }

        [Column("IHOURNORM")]
        public decimal? IHourNorm { get; set; }

        [Column("IWORKHOURS")]
        public decimal? IWorkHours { get; set; }

        [Column("TALIMENTM")]
        public decimal? TAlimentM { get; set; }

        [Column("THESABARASI")]
        public decimal? THESABARASI { get; set; }

        [Column("PQULLUQ")]
        public decimal? PQulluq { get; set; }

        [Column("PSALARYBONUS")]
        public decimal? PSalaryBonus { get; set; }

        [Column("TPARTYFEE")]
        public decimal? TPartyFee { get; set; }

        [Column("TYASHAT")]
        public decimal? TYashat { get; set; }

        [Column("TEMPLOYMENT")]
        public decimal? TEmployment { get; set; }

        [Column("MBOSHDAYANMA")]
        public decimal? MBoshDayanma { get; set; }

        [Column("TINSURANCE")]
        public decimal? TInsurance { get; set; }

        [Column("ECEM")]
        public decimal? ECem { get; set; }

        [Column("MCEMTUT")]
        public decimal? MCemTut { get; set; }

        [Column("MELECAT")]
        public decimal? MElecat { get; set; }

        [Column("PNONWORKING")]
        public decimal? PNonWorking { get; set; }

        [Column("TBIRLIK")]
        public decimal? TBirlik { get; set; }

        [Column("VGA")]
        public decimal? VGA { get; set; }

        [Column("E")]
        public decimal? E { get; set; }

        [Column("QYRISICLB")]
        public decimal? QYRISICLB { get; set; }

        [Column("EZAMH")]
        public decimal? EZamH { get; set; }

        [Column("IEMZNK")]
        public decimal? IEMZNK { get; set; }

        [Column("TEHKART")]
        public decimal? TEHKART { get; set; }

        [Column("PVAZIFAELAVE")]
        public decimal? PVazifaElave { get; set; }

        [Column("PHAKIMSELAHIYYET")]
        public decimal? PHakimSelahiyyet { get; set; }

        [Column("PSAIRDAXILOLMA")]
        public decimal? PSairdaxilOlma { get; set; }

        [Column("IEMPLOYERUNEMPLOYMENT")]
        public decimal? IEmployerUnemployment { get; set; }

        [Column("TBKPROP")]
        public decimal? TBKProp { get; set; }

        [Column("TGVPROP")]
        public decimal? TGVProp { get; set; }

        [Column("TDSMFBK")]
        public decimal? TDSMFBK { get; set; }

        [Column("THİK")]
        public decimal? THik { get; set; }

        [Column("XÖ")]
        public decimal? XÖ { get; set; }
    }
}
