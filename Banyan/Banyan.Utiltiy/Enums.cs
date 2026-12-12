using System.ComponentModel;

namespace Banyan.Utiltiy.Enums
{
    public enum ChequeBookStatus
    {
        Cancelled,
        Lost,
        Exhausted,
        Inactive,
        Active,
        Issued,
        Received
    }

    public enum ChequeStatus
    {
        Cancelled,
        Rejected,
        Paid,
        Approved,
        UnderReview,
        Presented,
        Unused
    }

    public enum BloodGroup
    {
        [Description("O+")]
        OPositive,

        [Description("A-")]
        ANegative,

        [Description("A+")]
        APositive,

        [Description("B-")]
        BNegative,

        [Description("B+")]
        BPositive,

        [Description("AB-")]
        ABNegative,

        [Description("AB+")]
        ABPositive,

        [Description("O-")]
        ONegative
    }

    public enum Gender
    {
        [Description("Male")]
        M,

        [Description("Female")]
        F,

        [Description("Other")]
        O
    }

    public enum Religion
    {
        [Description("Christian")]
        C,

        [Description("Muslim")]
        M,

        [Description("Hindu")]
        H,

        [Description("Buddhist")]
        B,

        [Description("Other")]
        O
    }

    public enum ResetAt
    {
        Never,
        Yearly,
        Monthly,
        Daily
    }

    public enum BankTransactionStatus
    {
        Received,
        ClearingPending,
        Settled,
        Bounced,
        Returned
    }

    public enum GuaranteeNature
    {
        [Description("Liquid")]
        LIQUID,

        [Description("Equity")]
        EQUITY,

        [Description("Physical")]
        PHYSICAL,

        [Description("Personal")]
        PERSONAL
    }
}
