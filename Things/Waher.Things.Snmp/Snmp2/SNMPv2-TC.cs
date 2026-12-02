using Asn1 = Waher.Content.Asn1;
using Asn1F = System.Formats.Asn1;
using Waher.Things.Snmp.Snmp2.SNMPv2_SMI;

/********************************************************************************
 *
 * NOTE: This code has been automatically generated from ASN.1 file:
 * C:\My Projects\IoTGateway\Things\Waher.Things.Snmp\Snmp2\Asn1\SNMPv2-TC.asn1
 *
 ********************************************************************************/

#pragma warning disable CS1591 // Missing XML comment for publicly visible type or member

namespace Waher.Things.Snmp.Snmp2.SNMPv2_TC
{
	[Asn1.Extensible]
	public enum TruthValueEnum : long
	{
		@true = 1,
		@false = 2
	}

	[Asn1.Extensible]
	public enum RowStatusEnum : long
	{
		active = 1,
		notInService = 2,
		notReady = 3,
		createAndGo = 4,
		createAndWait = 5,
		destroy = 6
	}

	[Asn1.Extensible]
	public enum StorageTypeEnum : long
	{
		other = 1,
		@volatile = 2,
		nonVolatile = 3,
		permanent = 4,
		readOnly = 5
	}

}

#pragma warning restore CS1591 // Missing XML comment for publicly visible type or member
