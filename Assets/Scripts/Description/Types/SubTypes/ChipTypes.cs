namespace DLS.Description
{
	public enum ChipType
	{
		Custom,

		// ---- Basic Chips ----
		Not,
		And,
		Or,
		Xor,
		Nor,
		Xnor,
		And3,
		And4,
		And8,
        Or3,
        Or4,
        Or5,
        Or6,
        Or8,
        Nand,
		TriStateBuffer,
		Clock,
		Pulse,

		// ---- Memory ----
		Ram_8Bit,
		Rom_256x16,

		// ---- Displays ----
		SevenSegmentDisplay,
		DisplayRGB,
		DisplayDot,
		DisplayLED,

		// ---- Merge / Split ----
		Merge_1To4Bit,
		Merge_1To8Bit,
		Merge_4To8Bit,
		Split_4To1Bit,
		Split_8To4Bit,
		Split_8To1Bit,

		// ---- In / Out Pins ----
		In_1Bit,
		In_4Bit,
		In_8Bit,
		Out_1Bit,
		Out_4Bit,
		Out_8Bit,

        Key,

		// ---- Buses ----
		Bus_1Bit,
		BusTerminus_1Bit,
		Bus_4Bit,
		BusTerminus_4Bit,
		Bus_8Bit,
		BusTerminus_8Bit,

        // ---- Audio ----
        Buzzer,

        // ---- Custom ----
		In_16Bit,
		Out_16Bit,
		Bus_16Bit,
		BusTerminus_16Bit,
		Split_16To8Bit,
		Merge_8To16Bit,
        FastRegister_8Bit,
		FastTimer_16Bit,

    }
}