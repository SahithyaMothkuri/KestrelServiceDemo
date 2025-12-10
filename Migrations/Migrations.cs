using FluentMigrator;

namespace KestrelServiceDemo.Migrations
{
    [Migration(2025120401)]
    public class CreateEventsTable : Migration
    {
        public override void Up()
        {
            Create.Table("tbl_Controllers")
                .WithColumn("Id").AsInt32().PrimaryKey().Identity()

                .WithColumn("ScpId").AsInt32().NotNullable()
                .WithColumn("ControllerName").AsString(200).NotNullable()
                .WithColumn("Description").AsString(500).Nullable()

                .WithColumn("IpAddress").AsString(50).NotNullable()
                .WithColumn("Port").AsInt32().NotNullable()

                // Location added correctly here
                .WithColumn("Location").AsString(500).Nullable()

                .WithColumn("ConnectionStatus").AsBoolean().NotNullable().WithDefaultValue(false)
                .WithColumn("IsInitialized").AsBoolean().NotNullable().WithDefaultValue(false)

                .WithColumn("LastInitializedDate").AsDateTime().Nullable()
                .WithColumn("FirmwareVersion").AsString(100).Nullable()
                .WithColumn("SerialNumber").AsString(200).Nullable()

                .WithColumn("IsActive").AsBoolean().NotNullable().WithDefaultValue(true)
                .WithColumn("LastStatusUpdate").AsDateTime().Nullable()

                .WithColumn("CreatedDate").AsDateTime().NotNullable().WithDefault(SystemMethods.CurrentDateTime)
                .WithColumn("UpdatedDate").AsDateTime().Nullable();
        }

        public override void Down()
        {
            // Reverse = drop table
            Delete.Table("tbl_Controllers");
        }
    }


    // New migration ONLY for adding Location column
    [Migration(2025120402)]
    public class AddLocationColumnToControllers : Migration
    {
        public override void Up()
        {
            Alter.Table("tbl_Controllers")
                .AddColumn("Location")
                .AsString(500)      // length as per your need
                .Nullable();        // or .NotNullable().WithDefaultValue("Unknown")
        }

        public override void Down()
        {
            Delete.Column("Location")
                .FromTable("tbl_Controllers");
        }
    }
}


[Migration(2025120501)]
public class CreateTblScpReplyStatus : Migration
{
    public override void Up()
    {
        Create.Table("tbl_ScpReplyStatus")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()

            // Foreign key → tbl_Controllers(Id)
            .WithColumn("ScpId").AsInt32().NotNullable()
                .ForeignKey("tbl_Controllers", "Id")

            .WithColumn("ScpReplyStatus").AsString(200).Nullable()
            .WithColumn("ScpChannel").AsString(50).Nullable()
            .WithColumn("ScpError").AsString(200).Nullable()
            .WithColumn("DeviceStatus").AsString(100).Nullable()

            .WithColumn("CreatedDate").AsDateTime2().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)

            .WithColumn("UpdatedDate").AsDateTime2().Nullable();

        // Optional: Index for performance
        Create.Index("IX_tbl_ScpReplyStatus_ScpId")
            .OnTable("tbl_ScpReplyStatus")
            .OnColumn("ScpId").Ascending()
            .OnColumn("CreatedDate").Descending();
    }

    public override void Down()
    {
        Delete.Index("IX_tbl_ScpReplyStatus_ScpId")
            .OnTable("tbl_ScpReplyStatus");

        Delete.Table("tbl_ScpReplyStatus");
    }
}


[Migration(2025120601)]
public class CreateTblIdReports : Migration
{
    public override void Up()
    {
        Create.Table("tbl_IdReports")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()

            // Foreign Key → tbl_Controllers(Id)
            .WithColumn("ScpId").AsInt32().NotNullable()
                .ForeignKey("tbl_Controllers", "Id")

            .WithColumn("IdReport").AsString(500).Nullable()
            .WithColumn("DeviceId").AsString(200).Nullable()
            .WithColumn("DeviceVersion").AsString(200).Nullable()
            .WithColumn("FirmwareVersion").AsString(200).Nullable()
            .WithColumn("SerialNumber").AsString(200).Nullable()

            .WithColumn("LastStatusUpdate").AsDateTime2().Nullable()

            .WithColumn("CreatedDate").AsDateTime2().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)

            .WithColumn("UpdatedDate").AsDateTime2().Nullable();

        // Optional recommended index for fast filtering
        Create.Index("IX_tbl_IdReports_ScpId")
            .OnTable("tbl_IdReports")
            .OnColumn("ScpId").Ascending()
            .OnColumn("CreatedDate").Descending();
    }

    public override void Down()
    {
        Delete.Index("IX_tbl_IdReports_ScpId").OnTable("tbl_IdReports");
        Delete.Table("tbl_IdReports");
    }
}


[Migration(2025120602)]
public class CreateTblAcr : Migration
{
    public override void Up()
    {
        Create.Table("tbl_Acr")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()

            // FK → tbl_Controllers(Id)
            .WithColumn("ScpId").AsInt32().NotNullable()
                .ForeignKey("tbl_Controllers", "Id")

            .WithColumn("AcrNumber").AsInt32().NotNullable()          // ACR slot number (1–64)
            .WithColumn("AcrMode").AsString(100).Nullable()           // Mode (e.g., normal, schedule, etc.)
            .WithColumn("ScpNumber").AsInt32().Nullable()             // Panel-specific ACR reference
            .WithColumn("AcrAccessMode").AsString(100).Nullable()     // Access Mode (Card only, Card+PIN, etc.)

            // Start/End time (string or datetime range)
            .WithColumn("StartAndEnd_Time").AsString(200).Nullable()

            .WithColumn("CreatedDate").AsDateTime2().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)

            .WithColumn("UpdatedDate").AsDateTime2().Nullable();

        // Recommended: Index for fast lookup by ScpId
        Create.Index("IX_tbl_Acr_ScpId")
            .OnTable("tbl_Acr")
            .OnColumn("ScpId").Ascending()
            .OnColumn("AcrNumber").Ascending();
    }

    public override void Down()
    {
        Delete.Index("IX_tbl_Acr_ScpId").OnTable("tbl_Acr");
        Delete.Table("tbl_Acr");
    }
}


[Migration(2025120603)]
public class CreateTblCardDetails : Migration
{
    public override void Up()
    {
        Create.Table("tbl_CardDetails")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()

            // FK → tbl_Controllers(Id)
            .WithColumn("ScpId").AsInt32().NotNullable()
                .ForeignKey("tbl_Controllers", "Id")

            .WithColumn("CardId").AsString(200).NotNullable()          // Raw card number / ID
            .WithColumn("FacilityCode").AsString(100).Nullable()        // Facility code (if Wiegand)
            .WithColumn("CardHolder").AsString(200).Nullable()         // Owner of the card
            .WithColumn("CardIssueCode").AsString(200).Nullable()
            .WithColumn("CardFormatNumber").AsString(200).Nullable()
            .WithColumn("CardStatus").AsString(100).Nullable()         // Active, Blocked, Synced, etc.
            .WithColumn("CardErrorMsg").AsString(500).Nullable()       // Error from controller

            .WithColumn("AccessDateAndTime").AsDateTime2().Nullable()  // When used
            .WithColumn("DeletedDateAndTime").AsDateTime2().Nullable() // If removed from controller

            .WithColumn("CreatedDate").AsDateTime2().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)

            .WithColumn("UpdatedDate").AsDateTime2().Nullable();

        // Recommended index
        Create.Index("IX_tbl_CardDetails_ScpId")
            .OnTable("tbl_CardDetails")
            .OnColumn("ScpId").Ascending()
            .OnColumn("CardId").Ascending();
    }

    public override void Down()
    {
        Delete.Index("IX_tbl_CardDetails_ScpId").OnTable("tbl_CardDetails");
        Delete.Table("tbl_CardDetails");
    }


    [Migration(2025120605)]
    public class CreateTblCardEvents : Migration
    {
        public override void Up()
        {
            Create.Table("tbl_CardEvents")
                .WithColumn("Id").AsInt64().PrimaryKey().Identity()

                // FK → tbl_Controllers(Id)
                .WithColumn("ScpId").AsInt32().NotNullable()
                    .ForeignKey("tbl_Controllers", "Id")

                .WithColumn("CardId").AsString(200).Nullable()            // Card number
                .WithColumn("CardHolder").AsString(200).Nullable()        // Person name (optional)
                .WithColumn("FacilityCode").AsString(50).Nullable()       // If used

                .WithColumn("EventType").AsString(50).NotNullable()       // e.g. AccessGranted, AccessDenied, Initialize
                .WithColumn("EventMessage").AsString(500).Nullable()      // Raw or friendly message

                // Date + Time of tap/event (stores both)
                .WithColumn("EventDateTime").AsDateTime2().NotNullable()

                .WithColumn("CreatedDate").AsDateTime2().NotNullable()
                    .WithDefault(SystemMethods.CurrentUTCDateTime)

                .WithColumn("UpdatedDate").AsDateTime2().Nullable();

            // Helpful index for queries: WHERE ScpId = X AND EventDateTime BETWEEN ...
            Create.Index("IX_tbl_CardEvents_ScpId_EventDateTime")
                .OnTable("tbl_CardEvents")
                .OnColumn("ScpId").Ascending()
                .OnColumn("EventDateTime").Descending();
        }

        public override void Down()
        {
            Delete.Index("IX_tbl_CardEvents_ScpId_EventDateTime")
                .OnTable("tbl_CardEvents");

            Delete.Table("tbl_CardEvents");
        }
    }
}



[Migration(2025120607)]
public class AddAcrNumberToTblCardEvents : Migration
{
    public override void Up()
    {
        // 1) Add the new column
        Alter.Table("tbl_CardEvents")
            .AddColumn("AcrNumber")
            .AsInt32()
            .Nullable(); // use Nullable first to avoid issues with existing rows

        // 2) (Optional) if you want to backfill some default:
        // Execute.Sql("UPDATE tbl_CardEvents SET AcrNumber = 0 WHERE AcrNumber IS NULL");

        // 3) (Optional) Add index to speed up queries by ScpId + AcrNumber
        Create.Index("IX_tbl_CardEvents_ScpId_AcrNumber")
            .OnTable("tbl_CardEvents")
            .OnColumn("ScpId").Ascending()
            .OnColumn("AcrNumber").Ascending();
    }

    public override void Down()
    {
        Delete.Index("IX_tbl_CardEvents_ScpId_AcrNumber")
            .OnTable("tbl_CardEvents");

        Delete.Column("AcrNumber")
            .FromTable("tbl_CardEvents");
    }
}


[Migration(2025120610)]
public class AddDescriptionsToTblCardEvents : Migration
{
    public override void Up()
    {
        Alter.Table("tbl_CardEvents")
            .AddColumn("Descriptions")
            .AsString(500)     // adjust length as needed
            .Nullable();       // safe for existing rows
    }

    public override void Down()
    {
        Delete.Column("Descriptions")
            .FromTable("tbl_CardEvents");
    }
}


[Migration(2025120611)]
public class AddHardwareFieldsToTblAcr : Migration
{
    public override void Up()
    {
        Alter.Table("tbl_Acr")
            .AddColumn("Sio")
                .AsString(100)
                .Nullable()

            .AddColumn("ReaderNumber")
                .AsInt32()
                .Nullable()

            .AddColumn("DoorStrikeOutput")
                .AsString(50)
                .Nullable()

            .AddColumn("DoorSensorInput")
                .AsString(50)
                .Nullable()

            .AddColumn("RexInput")
                .AsString(50)
                .Nullable();
    }

    public override void Down()
    {
        Delete.Column("Sio").FromTable("tbl_Acr");
        Delete.Column("ReaderNumber").FromTable("tbl_Acr");
        Delete.Column("DoorStrikeOutput").FromTable("tbl_Acr");
        Delete.Column("DoorSensorInput").FromTable("tbl_Acr");
        Delete.Column("RexInput").FromTable("tbl_Acr");
    }
}

[Migration(2025120614)]
public class CreateTblCardCredentials : Migration
{
    public override void Up()
    {
        Create.Table("tbl_CardCredentials")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()

            // Link to controller (scp_number)
            .WithColumn("ScpId").AsInt32().NotNullable()
                .ForeignKey("tbl_Controllers", "Id")

            // Link to card details master
            .WithColumn("CardId").AsInt64().NotNullable()
                .ForeignKey("tbl_CardDetails", "Id")

            // For convenience: store the card number sent to controller
            .WithColumn("CardNumber").AsInt64().NotNullable()      // from method's long cardNumber
               .WithColumn("CardFormatNumber").AsInt64().NotNullable()      // from method's long
                                                                      // Credential / access fields
            .WithColumn("AccessLevel").AsInt16().NotNullable()     // alvl[0]
            .WithColumn("IssueCode").AsInt32().NotNullable()       // issue_code
            .WithColumn("Flags").AsInt16().NotNullable()           // flags

            // Validity period (mapped from act_time / dact_time)
            .WithColumn("ActivationDateTime").AsDateTime2().NotNullable()
            .WithColumn("DeactivationDateTime").AsDateTime2().NotNullable()

            // Optional extra fields for future use
            .WithColumn("UserLevel").AsInt16().Nullable()          // user_level (if you use later)
            .WithColumn("AlvlPrec").AsInt16().Nullable()           // alvl_prec (if needed later)

            .WithColumn("CreatedDate").AsDateTime2().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("UpdatedDate").AsDateTime2().Nullable();

        // Helpful index: 1 controller + 1 card
        Create.Index("IX_tbl_CardCredentials_ScpId_CardNumber")
            .OnTable("tbl_CardCredentials")
            .OnColumn("ScpId").Ascending()
            .OnColumn("CardNumber").Ascending();
    }

    public override void Down()
    {
        Delete.Index("IX_tbl_CardCredentials_ScpId_CardNumber")
            .OnTable("tbl_CardCredentials");

        Delete.Table("tbl_CardCredentials");
    }
}

[Migration(2025120615)]
public class AddCardNumberToTblCardDetails : Migration
{
    public override void Up()
    {
        Alter.Table("tbl_CardDetails")
            .AddColumn("CardNumber")
            .AsInt64()       // or .AsString(200) if CardId is not numeric
            .Nullable();     // must be nullable for existing rows
    }

    public override void Down()
    {
        Delete.Column("CardNumber")
            .FromTable("tbl_CardDetails");
    }
}

[Migration(2025120616)]
public class AddCommStatusFieldsToTblScpReplyStatus : Migration
{
    public override void Up()
    {
        Alter.Table("tbl_ScpReplyStatus")
            .AddColumn("PreviousCommStatus")
                .AsString(200)
                .Nullable()
            .AddColumn("CurrentCommStatus")
                .AsString(200)
                .Nullable();
    }

    public override void Down()
    {
        Delete.Column("PreviousCommStatus")
            .FromTable("tbl_ScpReplyStatus");

        Delete.Column("CurrentCommStatus")
            .FromTable("tbl_ScpReplyStatus");
    }
}




    [Migration(2025120619)]
    public class CreateTblTransactionEvents : Migration
    {
        public override void Up()
        {
            Create.Table("tbl_TransactionEvents")
                .WithColumn("Id").AsInt64().PrimaryKey().Identity()

                // Controller context
                .WithColumn("ScpId").AsInt32().NotNullable()
                    .ForeignKey("tbl_Controllers", "Id")

                // Core transaction info
                .WithColumn("TranType").AsInt16().NotNullable()          // message.tran.tran_type
                .WithColumn("TranCode").AsInt16().NotNullable()          // message.tran.tran_code

                .WithColumn("SourceTypeCode").AsInt16().Nullable()       // message.tran.source_type
                .WithColumn("SourceTypeName").AsString(100).Nullable()   // Description.GetSourceTypeTran(message)
                .WithColumn("SourceNumber").AsInt32().Nullable()         // message.tran.source_number

                .WithColumn("EventCategory").AsString(50).Nullable()     // "Card", "System", "Door", "Web", etc.
                .WithColumn("EventSeverity").AsString(20).Nullable()     // "Info", "Warning", "Error" (optional/use later)

                // Time info
                .WithColumn("ControllerTimeRaw").AsInt32().Nullable()    // message.tran.time (raw int from SCP)
                .WithColumn("ControllerLocalDateTime").AsDateTime2().Nullable() // parsed from GetStrScpLocalTime(...)
                .WithColumn("EventReceivedUtc").AsDateTime2().NotNullable()
                    .WithDefault(SystemMethods.CurrentUTCDateTime)       // when host logged it

                // Card-related details (for card events, else NULL)
                .WithColumn("CardId").AsString(200).Nullable()           // from tbl_CardDetails.CardId if mapped
                .WithColumn("CardNumber").AsInt64().Nullable()           // numeric card number if you use it
                .WithColumn("FacilityCode").AsString(50).Nullable()
                .WithColumn("CardIssueCode").AsInt32().Nullable()
                .WithColumn("CardFormatNumber").AsInt32().Nullable()

                // Access decision & reason
                .WithColumn("AccessDecision").AsString(50).Nullable()    // "Granted", "Denied", etc.
                .WithColumn("AccessReasonCode").AsInt16().Nullable()     // usually tran_code for card decisions
                .WithColumn("AccessReasonText").AsString(500).Nullable() // e.g. GetTypeCardIDTranCodeDescription(...)

                // Hardware / topology context
                .WithColumn("ReaderNumber").AsInt32().Nullable()
                .WithColumn("DoorNumber").AsInt32().Nullable()
                .WithColumn("AcrNumber").AsInt32().Nullable()
                .WithColumn("RexNumber").AsInt32().Nullable()
                .WithColumn("AreaNumber").AsInt32().Nullable()
                .WithColumn("SioNumber").AsInt32().Nullable()
                .WithColumn("TimeZoneNumber").AsInt32().Nullable()
                .WithColumn("FloorNumber").AsInt32().Nullable()

                // Comm / error info
                .WithColumn("CommStatusCode").AsInt16().Nullable()           // e.g. s_comm.comm_sts
                .WithColumn("CommStatusDescription").AsString(200).Nullable()// GetSioCommStatusDescription / GetCommStatusDescription
                .WithColumn("ErrorCode").AsInt16().Nullable()                // GetErrorCodeDescription(...) code
                .WithColumn("ErrorDescription").AsString(200).Nullable()     // GetErrorCodeDescription(...) text

                // Text blobs: what you already generate today
                .WithColumn("HeaderText").AsString(1000).Nullable()      // ExtractTranHeader(...)
                .WithColumn("DetailText").AsString(int.MaxValue).Nullable() // result from ProcessTypeXxx(...)
                .WithColumn("EventDescription").AsString(500).Nullable() // e.g. GetTypeWebActivityTranCodeDescription, GetTypeOperModeTranCodeDescription
                .WithColumn("RawPayloadHex").AsString(int.MaxValue).Nullable(); // for hex payloads (card bin, ext feature, etc.)

            // Useful index for querying by controller and time
            Create.Index("IX_tbl_TransactionEvents_ScpId_Date")
                .OnTable("tbl_TransactionEvents")
                .OnColumn("ScpId").Ascending()
                .OnColumn("EventReceivedUtc").Descending();
        }

        public override void Down()
        {
            Delete.Index("IX_tbl_TransactionEvents_ScpId_Date")
                .OnTable("tbl_TransactionEvents");

            Delete.Table("tbl_TransactionEvents");
        }
    }

[Migration(2025120701)]
public class CreateTblConfiguration : Migration
{
    public override void Up()
    {
        Create.Table("tbl_Configuration")
            .WithColumn("Id").AsInt64().PrimaryKey().Identity()

            // Reference to Controller (SCP)
            .WithColumn("ScpId").AsInt32().NotNullable()
                .ForeignKey("FK_Configuration_Controllers", "tbl_Controllers", "Id")

            // Configuration fields
            .WithColumn("Db_Active").AsInt32().Nullable()       // active DB records
            .WithColumn("Db_Max").AsInt32().Nullable()          // max DB capacity

            .WithColumn("RamSize").AsInt32().Nullable()         // total RAM in KB or bytes
            .WithColumn("RamFree").AsInt32().Nullable()         // free RAM

            .WithColumn("MAC").AsString(100).Nullable()         // MAC address

            .WithColumn("e_sec").AsInt32().Nullable()           // encryption/security info

            // Hardware details
            .WithColumn("Hardware_Id").AsInt32().Nullable()
            .WithColumn("Hardware_ComponentId").AsInt32().Nullable()
            .WithColumn("Hardware_Revision").AsInt32().Nullable()

            // Audit fields
            .WithColumn("CreatedDate").AsDateTime().NotNullable()
                .WithDefault(SystemMethods.CurrentUTCDateTime)
            .WithColumn("UpdatedDate").AsDateTime().Nullable();
    }

    public override void Down()
    {
        Delete.Table("tbl_Configuration");
    }
}
