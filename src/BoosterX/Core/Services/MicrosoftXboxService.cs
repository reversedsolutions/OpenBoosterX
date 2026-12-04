using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Material.Icons;
using Material.Icons.WPF;

namespace BoosterX.Core;

internal sealed class MicrosoftXboxService
{
	public static List<string> List = new List<string>
	{
		"arrowprojectile", "arrowprojectilemultiple", "axebattle", "bomb", "bomboff", "boomerang", "bottletonicplus", "bottletonicplusoutline", "bottletonicskull", "bottletonicskulloutline",
		"bowarrow", "candyoffoutline", "candyoutline", "cards", "cardsclub", "cardsdiamond", "cardsheart", "cardsoutline", "cardsplaying", "cardsplayingclub",
		"cardsplayingclubmultiple", "cardsplayingclubmultipleoutline", "cardsplayingcluboutline", "cardsplayingdiamond", "cardsplayingdiamondmultiple", "cardsplayingdiamondmultipleoutline", "cardsplayingdiamondoutline", "cardsplayingheart", "cardsplayingheartmultiple", "cardsplayingheartmultipleoutline",
		"cardsplayingheartoutline", "cardsplayingoutline", "cardsplayingspade", "cardsplayingspademultiple", "cardsplayingspademultipleoutline", "cardsplayingspadeoutline", "cardsspade", "cardsspadeoutline", "cardsvariant", "checkerboard",
		"chessbishop", "chessking", "chessknight", "chesspawn", "chessqueen", "chessrook", "controller", "controllerclassic", "controllerclassicoutline", "controlleroff",
		"crowncircle", "crowncircleoutline", "crystalball", "dice1", "dice1outline", "dice2", "dice2outline", "dice3", "dice3outline", "dice4",
		"dice4outline", "dice5", "dice5outline", "dice6", "dice6outline", "diced10", "diced10outline", "diced12", "diced12outline", "diced20",
		"diced20outline", "diced4", "diced4outline", "diced6", "diced6outline", "diced8", "diced8outline", "dicemultiple", "dicemultipleoutline", "expansioncard",
		"flask", "flaskempty", "flaskemptyoutline", "accountedit", "accounteditoutline", "airplaneedit", "applicationedit", "applicationeditoutline", "archiveedit", "archiveeditoutline",
		"bookedit", "bookeditoutline", "briefcaseedit", "briefcaseeditoutline", "calendaredit", "calendareditoutline", "circleeditoutline", "clipboardedit", "clipboardeditoutline", "clockedit",
		"clockeditoutline", "commentedit", "commenteditoutline", "contentsaveedit", "contentsaveeditoutline", "cookieedit", "cookieeditoutline", "creditcardedit", "creditcardeditoutline", "datamatrixedit",
		"databaseedit", "databaseeditoutline", "emailedit", "emaileditoutline", "filedocumentedit", "filedocumenteditoutline", "fileedit", "fileeditoutline", "folderedit", "foldereditoutline",
		"homeedit", "homeeditoutline", "humanedit", "imageedit", "imageeditoutline", "layersedit", "monitoredit", "movieedit", "movieeditoutline", "movieopenedit",
		"movieopeneditoutline", "noteedit", "noteeditoutline", "notebookedit", "notebookeditoutline", "pencil", "pencilboxmultiple", "pencilboxmultipleoutline", "penciloutline", "playlistedit",
		"puzzleedit", "puzzleeditoutline", "qrcodeedit", "callmade", "callmerge", "callmissed", "callreceived", "callsplit", "cellphone", "cellphonearrowdown",
		"cellphonearrowdownvariant", "cellphonebasic", "cellphonecharging", "cellphonecheck", "cellphonecog", "cellphonedock", "cellphoneinformation", "cellphonekey", "cellphonelink", "cellphonelinkoff",
		"cellphonelock", "cellphonemarker", "cellphonemessage", "cellphonemessageoff", "cellphonenfc", "cellphonenfcoff", "cellphoneoff", "cellphoneplay", "cellphoneremove", "cellphonescreenshot",
		"cellphonesettings", "cellphonesound", "cellphonetext", "cellphonewireless", "deskphone", "devices", "fax", "filephone", "filephoneoutline", "monitorcellphone",
		"monitorcellphonestar", "networkstrength1", "networkstrength1alert", "networkstrength2", "networkstrength2alert", "networkstrength3", "networkstrength3alert", "networkstrength4", "networkstrength4alert", "networkstrengthoff",
		"networkstrengthoffoutline", "networkstrengthoutline", "phone", "phonealert", "phonealertoutline", "phonebluetooth", "phonebluetoothoutline", "phonecancel", "phonecanceloutline", "phonecheck",
		"phonecheckoutline", "phoneclassic", "phoneclock", "battery", "battery10", "battery10bluetooth", "battery20", "battery20bluetooth", "battery30", "battery30bluetooth",
		"battery40", "battery40bluetooth", "battery50", "battery50bluetooth", "battery60", "battery60bluetooth", "battery70", "battery70bluetooth", "battery80", "battery80bluetooth",
		"battery90", "battery90bluetooth", "batteryalert", "batteryalertbluetooth", "batteryalertvariant", "batteryalertvariantoutline", "batteryarrowdown", "batteryarrowdownoutline", "batteryarrowup", "batteryarrowupoutline",
		"batterybluetooth", "batterybluetoothvariant", "batterycharging", "batterycharging10", "batterycharging100", "batterycharging20", "batterycharging30", "batterycharging40", "batterycharging50", "batterycharging60",
		"batterycharging70", "batterycharging80", "batterycharging90", "batterycharginghigh", "batterycharginglow", "batterychargingmedium", "batterychargingoutline", "batterychargingwireless", "batterychargingwireless10", "batterychargingwireless20",
		"batterychargingwireless30", "batterychargingwireless40", "batterychargingwireless50", "batterychargingwireless60", "batterychargingwireless70", "batterychargingwireless80", "batterychargingwireless90", "batterychargingwirelessalert", "batterychargingwirelessoutline", "batterycheck",
		"batterycheckoutline", "batteryclock", "batteryclockoutline", "arrowprojectile", "arrowprojectilemultiple", "axebattle", "bomb", "bomboff", "boomerang", "bottletonicplus",
		"bottletonicplusoutline", "bottletonicskull", "bottletonicskulloutline", "bowarrow", "candyoffoutline", "candyoutline", "cards", "cardsclub", "cardsdiamond", "cardsheart",
		"cardsoutline", "cardsplaying", "cardsplayingclub", "cardsplayingclubmultiple", "cardsplayingclubmultipleoutline", "cardsplayingcluboutline", "cardsplayingdiamond", "cardsplayingdiamondmultiple", "cardsplayingdiamondmultipleoutline", "cardsplayingdiamondoutline",
		"cardsplayingheart", "cardsplayingheartmultiple", "cardsplayingheartmultipleoutline", "cardsplayingheartoutline", "cardsplayingoutline", "cardsplayingspade", "cardsplayingspademultiple", "cardsplayingspademultipleoutline", "cardsplayingspadeoutline", "cardsspade",
		"cardsspadeoutline", "cardsvariant", "checkerboard", "chessbishop", "chessking", "chessknight", "chesspawn", "chessqueen", "chessrook", "controller",
		"controllerclassic", "controllerclassicoutline", "controlleroff", "crowncircle", "crowncircleoutline", "crystalball", "dice1", "dice1outline", "dice2", "dice2outline",
		"dice3", "dice3outline", "progresswrench", "rake", "razordoubleedge", "razorsingleedge", "rivet", "ruler", "rulersquare", "rulersquarecompass",
		"sawblade", "screwflattop", "screwlag", "screwmachineflattop", "screwmachineroundtop", "screwroundtop", "screwdriver", "setsquare", "shovel", "shoveloff",
		"sickle", "spade", "spiritlevel", "tapemeasure", "toolbox", "toolboxoutline", "tools", "wheelbarrow", "wrench", "wrenchclock",
		"wrenchoutline", "cardoorlockopen", "cashlock", "cashlockopen", "cellphonelock", "cloudlock", "cloudlockoutline", "cookielock", "cookielockoutline", "creditcardlock",
		"creditcardlockoutline", "databaselock", "databaselockoutline", "doorclosedlock", "doorslidinglock", "downloadlock", "downloadlockoutline", "emaillock", "emaillockoutline", "filelock",
		"filelockopen", "filelockopenoutline", "filelockoutline", "folderlock", "folderlockopen", "folderlockopenoutline", "folderlockoutline", "formtextboxlock", "garagelock", "garagevariantlock",
		"homelock", "homelockopen", "imagelock", "imagelockoutline", "linklock", "lock", "lockalert", "lockalertoutline", "lockcheck", "lockcheckoutline",
		"lockclock", "lockminus", "lockminusoutline", "lockoff", "lockoffoutline", "lockopen", "lockopenalert", "lockopenalertoutline", "lockopencheck", "lockopencheckoutline",
		"lockopenminus", "lockopenminusoutline", "lockopenoutline", "lockopenplus", "lockopenplusoutline", "lockopenremove", "lockopenremoveoutline", "lockopenvariant", "lockopenvariantoutline", "lockoutline",
		"lockplus", "lockplusoutline", "lockquestion", "lockremove", "lockremoveoutline", "lockreset", "messagelock", "messagelockoutline", "messagetextlock", "messagetextlockoutline",
		"monitorlock", "papercliplock", "penlock", "pencillock", "pencillockoutline", "phonelock", "cloudprint", "cloudprintoutline", "fax", "paperroll",
		"paperrolloutline", "printer", "printer3d", "printer3dnozzle", "printer3dnozzlealert", "printer3dnozzlealertoutline", "printer3dnozzleheat", "printer3dnozzleheatoutline", "printer3dnozzleoff", "printer3dnozzleoffoutline",
		"printer3dnozzleoutline", "printer3doff", "printeralert", "printercheck", "printereye", "printeroff", "printeroffoutline", "printeroutline", "printerpos", "printerposalert",
		"printerposalertoutline", "printerposcancel", "printerposcanceloutline", "printerposcheck", "printerposcheckoutline", "printerposcog", "printerposcogoutline", "printerposedit", "printerposeditoutline", "printerposminus",
		"printerposminusoutline", "printerposnetwork", "printerposnetworkoutline", "printerposoff", "printerposoffoutline", "printerposoutline", "printerpospause", "printerpospauseoutline", "printerposplay", "printerposplayoutline",
		"printerposplus", "printerposplusoutline", "printerposrefresh", "printerposrefreshoutline", "printerposremove", "printerposremoveoutline", "printerposstar", "printerposstaroutline", "printerposstop", "printerposstopoutline",
		"printerpossync", "printerpossyncoutline", "printerposwrench", "printerposwrenchoutline", "printersearch", "printersettings", "printerwireless", "MicrosoftXbox", "cloudprint", "cloudprintoutline",
		"fax", "paperroll", "paperrolloutline", "printer", "printer3d", "printer3dnozzle", "printer3dnozzlealert", "printer3dnozzlealertoutline", "printer3dnozzleheat", "printer3dnozzleheatoutline",
		"printer3dnozzleoff", "printer3dnozzleoffoutline", "printer3dnozzleoutline", "printer3doff", "printeralert", "printercheck", "printereye", "printeroff", "printeroffoutline", "printeroutline",
		"printerpos", "printerposalert", "printerposalertoutline", "printerposcancel", "printerposcanceloutline", "printerposcheck", "printerposcheckoutline", "printerposcog", "printerposcogoutline", "printerposedit",
		"printerposeditoutline", "printerposminus", "printerposminusoutline", "printerposnetwork", "printerposnetworkoutline", "printerposoff", "printerposoffoutline", "printerposoutline", "printerpospause", "printerpospauseoutline",
		"printerposplay", "printerposplayoutline", "printerposplus", "printerposplusoutline", "printerposrefresh", "printerposrefreshoutline", "printerposremove", "printerposremoveoutline", "printerposstar", "printerposstaroutline",
		"printerposstop", "printerposstopoutline", "printerpossync", "printerpossyncoutline", "printerposwrench", "printerposwrenchoutline", "printersearch", "printersettings", "printerwireless"
	};

	private static ObservableCollection<MaterialIconKind> _items = new ObservableCollection<MaterialIconKind>
	{
		MaterialIconKind.FileEdit,
		MaterialIconKind.FileEditOutline,
		MaterialIconKind.ArrowProjectile,
		MaterialIconKind.ArrowProjectileMultiple,
		MaterialIconKind.AxeBattle,
		MaterialIconKind.Bomb,
		MaterialIconKind.BombOff,
		MaterialIconKind.Boomerang,
		MaterialIconKind.BottleTonicPlus,
		MaterialIconKind.BottleTonicPlusOutline,
		MaterialIconKind.BottleTonicSkull,
		MaterialIconKind.BottleTonicSkullOutline,
		MaterialIconKind.BowArrow,
		MaterialIconKind.CandyOffOutline,
		MaterialIconKind.CandyOutline,
		MaterialIconKind.Cards,
		MaterialIconKind.CardsClub,
		MaterialIconKind.CardsDiamond,
		MaterialIconKind.CardsHeart,
		MaterialIconKind.CardsOutline,
		MaterialIconKind.CardsPlaying,
		MaterialIconKind.CardsPlayingClub,
		MaterialIconKind.CardsPlayingClubMultiple,
		MaterialIconKind.CardsPlayingClubMultipleOutline,
		MaterialIconKind.CardsPlayingClubOutline,
		MaterialIconKind.CardsPlayingDiamond,
		MaterialIconKind.CardsPlayingDiamondMultiple,
		MaterialIconKind.CardsPlayingDiamondMultipleOutline,
		MaterialIconKind.CardsPlayingDiamondOutline,
		MaterialIconKind.CardsPlayingHeart,
		MaterialIconKind.CardsPlayingHeartMultiple,
		MaterialIconKind.CardsPlayingHeartMultipleOutline,
		MaterialIconKind.CardsPlayingHeartOutline,
		MaterialIconKind.CardsPlayingOutline,
		MaterialIconKind.CardsPlayingSpade,
		MaterialIconKind.CardsPlayingSpadeMultiple,
		MaterialIconKind.CardsPlayingSpadeMultipleOutline,
		MaterialIconKind.CardsPlayingSpadeOutline,
		MaterialIconKind.CardsSpade,
		MaterialIconKind.CardsSpadeOutline,
		MaterialIconKind.CardsVariant,
		MaterialIconKind.Checkerboard,
		MaterialIconKind.ChessBishop,
		MaterialIconKind.ChessKing,
		MaterialIconKind.ChessKnight,
		MaterialIconKind.ChessPawn,
		MaterialIconKind.ChessQueen,
		MaterialIconKind.ChessRook,
		MaterialIconKind.Controller,
		MaterialIconKind.ControllerClassic,
		MaterialIconKind.ControllerClassicOutline,
		MaterialIconKind.ControllerOff,
		MaterialIconKind.CrownCircle,
		MaterialIconKind.CrownCircleOutline,
		MaterialIconKind.CrystalBall,
		MaterialIconKind.Dice1,
		MaterialIconKind.Dice1Outline,
		MaterialIconKind.Dice2,
		MaterialIconKind.Dice2Outline,
		MaterialIconKind.Dice3,
		MaterialIconKind.Dice3Outline,
		MaterialIconKind.Dice4,
		MaterialIconKind.Dice4Outline,
		MaterialIconKind.Dice5,
		MaterialIconKind.Dice5Outline,
		MaterialIconKind.Dice6,
		MaterialIconKind.Dice6Outline,
		MaterialIconKind.DiceD10,
		MaterialIconKind.DiceD10Outline,
		MaterialIconKind.DiceD12,
		MaterialIconKind.DiceD12Outline,
		MaterialIconKind.DiceD20,
		MaterialIconKind.DiceD20Outline,
		MaterialIconKind.DiceD4,
		MaterialIconKind.DiceD4Outline,
		MaterialIconKind.DiceD6,
		MaterialIconKind.DiceD6Outline,
		MaterialIconKind.DiceD8,
		MaterialIconKind.DiceD8Outline,
		MaterialIconKind.DiceMultiple,
		MaterialIconKind.DiceMultipleOutline,
		MaterialIconKind.ExpansionCard,
		MaterialIconKind.Flask,
		MaterialIconKind.FlaskEmpty,
		MaterialIconKind.FlaskEmptyOutline,
		MaterialIconKind.AccountEdit,
		MaterialIconKind.AccountEditOutline,
		MaterialIconKind.AirplaneEdit,
		MaterialIconKind.ApplicationEdit,
		MaterialIconKind.ApplicationEditOutline,
		MaterialIconKind.ArchiveEdit,
		MaterialIconKind.ArchiveEditOutline,
		MaterialIconKind.BookEdit,
		MaterialIconKind.BookEditOutline,
		MaterialIconKind.BriefcaseEdit,
		MaterialIconKind.BriefcaseEditOutline,
		MaterialIconKind.CalendarEdit,
		MaterialIconKind.CalendarEditOutline,
		MaterialIconKind.CircleEditOutline,
		MaterialIconKind.ClipboardEdit,
		MaterialIconKind.ClipboardEditOutline,
		MaterialIconKind.ClockEdit,
		MaterialIconKind.ClockEditOutline,
		MaterialIconKind.CommentEdit,
		MaterialIconKind.CommentEditOutline,
		MaterialIconKind.ContentSaveEdit,
		MaterialIconKind.ContentSaveEditOutline,
		MaterialIconKind.CookieEdit,
		MaterialIconKind.CookieEditOutline,
		MaterialIconKind.CreditCardEdit,
		MaterialIconKind.CreditCardEditOutline,
		MaterialIconKind.DataMatrixEdit,
		MaterialIconKind.DatabaseEdit,
		MaterialIconKind.DatabaseEditOutline,
		MaterialIconKind.EmailEdit,
		MaterialIconKind.EmailEditOutline,
		MaterialIconKind.FileDocumentEdit,
		MaterialIconKind.FileDocumentEditOutline,
		MaterialIconKind.FileEdit,
		MaterialIconKind.FileEditOutline,
		MaterialIconKind.FolderEdit,
		MaterialIconKind.FolderEditOutline,
		MaterialIconKind.HomeEdit,
		MaterialIconKind.HomeEditOutline,
		MaterialIconKind.HumanEdit,
		MaterialIconKind.ImageEdit,
		MaterialIconKind.ImageEditOutline,
		MaterialIconKind.LayersEdit,
		MaterialIconKind.MonitorEdit,
		MaterialIconKind.MovieEdit,
		MaterialIconKind.MovieEditOutline,
		MaterialIconKind.MovieOpenEdit,
		MaterialIconKind.MovieOpenEditOutline,
		MaterialIconKind.NoteEdit,
		MaterialIconKind.NoteEditOutline,
		MaterialIconKind.NotebookEdit,
		MaterialIconKind.NotebookEditOutline,
		MaterialIconKind.Pencil,
		MaterialIconKind.PencilBoxMultiple,
		MaterialIconKind.PencilBoxMultipleOutline,
		MaterialIconKind.PencilOutline,
		MaterialIconKind.PlaylistEdit,
		MaterialIconKind.PuzzleEdit,
		MaterialIconKind.PuzzleEditOutline,
		MaterialIconKind.QrcodeEdit,
		MaterialIconKind.CallMade,
		MaterialIconKind.CallMerge,
		MaterialIconKind.CallMissed,
		MaterialIconKind.CallReceived,
		MaterialIconKind.CallSplit,
		MaterialIconKind.Cellphone,
		MaterialIconKind.CellphoneArrowDown,
		MaterialIconKind.CellphoneArrowDownVariant,
		MaterialIconKind.CellphoneBasic,
		MaterialIconKind.CellphoneCharging,
		MaterialIconKind.CellphoneCheck,
		MaterialIconKind.CellphoneCog,
		MaterialIconKind.CellphoneDock,
		MaterialIconKind.CellphoneInformation,
		MaterialIconKind.CellphoneKey,
		MaterialIconKind.CellphoneLink,
		MaterialIconKind.CellphoneLinkOff,
		MaterialIconKind.CellphoneLock,
		MaterialIconKind.CellphoneMarker,
		MaterialIconKind.CellphoneMessage,
		MaterialIconKind.CellphoneMessageOff,
		MaterialIconKind.CellphoneNfc,
		MaterialIconKind.CellphoneNfcOff,
		MaterialIconKind.CellphoneOff,
		MaterialIconKind.CellphonePlay,
		MaterialIconKind.CellphoneRemove,
		MaterialIconKind.CellphoneScreenshot,
		MaterialIconKind.CellphoneSettings,
		MaterialIconKind.CellphoneSound,
		MaterialIconKind.CellphoneText,
		MaterialIconKind.CellphoneWireless,
		MaterialIconKind.Deskphone,
		MaterialIconKind.Devices,
		MaterialIconKind.Fax,
		MaterialIconKind.FilePhone,
		MaterialIconKind.FilePhoneOutline,
		MaterialIconKind.MonitorCellphone,
		MaterialIconKind.MonitorCellphoneStar,
		MaterialIconKind.NetworkStrength1,
		MaterialIconKind.NetworkStrength1Alert,
		MaterialIconKind.NetworkStrength2,
		MaterialIconKind.NetworkStrength2Alert,
		MaterialIconKind.NetworkStrength3,
		MaterialIconKind.NetworkStrength3Alert,
		MaterialIconKind.NetworkStrength4,
		MaterialIconKind.NetworkStrength4Alert,
		MaterialIconKind.NetworkStrengthOff,
		MaterialIconKind.NetworkStrengthOffOutline,
		MaterialIconKind.NetworkStrengthOutline,
		MaterialIconKind.Phone,
		MaterialIconKind.PhoneAlert,
		MaterialIconKind.PhoneAlertOutline,
		MaterialIconKind.PhoneBluetooth,
		MaterialIconKind.PhoneBluetoothOutline,
		MaterialIconKind.PhoneCancel,
		MaterialIconKind.PhoneCancelOutline,
		MaterialIconKind.PhoneCheck,
		MaterialIconKind.PhoneCheckOutline,
		MaterialIconKind.PhoneClassic,
		MaterialIconKind.PhoneClock,
		MaterialIconKind.Battery,
		MaterialIconKind.Battery10,
		MaterialIconKind.Battery10Bluetooth,
		MaterialIconKind.Battery20,
		MaterialIconKind.Battery20Bluetooth,
		MaterialIconKind.Battery30,
		MaterialIconKind.Battery30Bluetooth,
		MaterialIconKind.Battery40,
		MaterialIconKind.Battery40Bluetooth,
		MaterialIconKind.Battery50,
		MaterialIconKind.Battery50Bluetooth,
		MaterialIconKind.Battery60,
		MaterialIconKind.Battery60Bluetooth,
		MaterialIconKind.Battery70,
		MaterialIconKind.Battery70Bluetooth,
		MaterialIconKind.Battery80,
		MaterialIconKind.Battery80Bluetooth,
		MaterialIconKind.Battery90,
		MaterialIconKind.Battery90Bluetooth,
		MaterialIconKind.BatteryAlert,
		MaterialIconKind.BatteryAlertBluetooth,
		MaterialIconKind.BatteryAlertVariant,
		MaterialIconKind.BatteryAlertVariantOutline,
		MaterialIconKind.BatteryArrowDown,
		MaterialIconKind.BatteryArrowDownOutline,
		MaterialIconKind.BatteryArrowUp,
		MaterialIconKind.BatteryArrowUpOutline,
		MaterialIconKind.BatteryBluetooth,
		MaterialIconKind.BatteryBluetoothVariant,
		MaterialIconKind.BatteryCharging,
		MaterialIconKind.BatteryCharging10,
		MaterialIconKind.BatteryCharging100,
		MaterialIconKind.BatteryCharging20,
		MaterialIconKind.BatteryCharging30,
		MaterialIconKind.BatteryCharging40,
		MaterialIconKind.BatteryCharging50,
		MaterialIconKind.BatteryCharging60,
		MaterialIconKind.BatteryCharging70,
		MaterialIconKind.BatteryCharging80,
		MaterialIconKind.BatteryCharging90,
		MaterialIconKind.BatteryChargingHigh,
		MaterialIconKind.BatteryChargingLow,
		MaterialIconKind.BatteryChargingMedium,
		MaterialIconKind.BatteryChargingOutline,
		MaterialIconKind.BatteryChargingWireless,
		MaterialIconKind.BatteryChargingWireless10,
		MaterialIconKind.BatteryChargingWireless20,
		MaterialIconKind.BatteryChargingWireless30,
		MaterialIconKind.BatteryChargingWireless40,
		MaterialIconKind.BatteryChargingWireless50,
		MaterialIconKind.BatteryChargingWireless60,
		MaterialIconKind.BatteryChargingWireless70,
		MaterialIconKind.BatteryChargingWireless80,
		MaterialIconKind.BatteryChargingWireless90,
		MaterialIconKind.BatteryChargingWirelessAlert,
		MaterialIconKind.BatteryChargingWirelessOutline,
		MaterialIconKind.BatteryCheck,
		MaterialIconKind.BatteryCheckOutline,
		MaterialIconKind.BatteryClock,
		MaterialIconKind.BatteryClockOutline,
		MaterialIconKind.ArrowProjectile,
		MaterialIconKind.ArrowProjectileMultiple,
		MaterialIconKind.AxeBattle,
		MaterialIconKind.Bomb,
		MaterialIconKind.BombOff,
		MaterialIconKind.Boomerang,
		MaterialIconKind.BottleTonicPlus,
		MaterialIconKind.BottleTonicPlusOutline,
		MaterialIconKind.BottleTonicSkull,
		MaterialIconKind.BottleTonicSkullOutline,
		MaterialIconKind.BowArrow,
		MaterialIconKind.CandyOffOutline,
		MaterialIconKind.CandyOutline,
		MaterialIconKind.Cards,
		MaterialIconKind.CardsClub,
		MaterialIconKind.CardsDiamond,
		MaterialIconKind.CardsHeart,
		MaterialIconKind.CardsOutline,
		MaterialIconKind.CardsPlaying,
		MaterialIconKind.CardsPlayingClub,
		MaterialIconKind.CardsPlayingClubMultiple,
		MaterialIconKind.CardsPlayingClubMultipleOutline,
		MaterialIconKind.CardsPlayingClubOutline,
		MaterialIconKind.CardsPlayingDiamond,
		MaterialIconKind.CardsPlayingDiamondMultiple,
		MaterialIconKind.CardsPlayingDiamondMultipleOutline,
		MaterialIconKind.CardsPlayingDiamondOutline,
		MaterialIconKind.CardsPlayingHeart,
		MaterialIconKind.CardsPlayingHeartMultiple,
		MaterialIconKind.CardsPlayingHeartMultipleOutline,
		MaterialIconKind.CardsPlayingHeartOutline,
		MaterialIconKind.CardsPlayingOutline,
		MaterialIconKind.CardsPlayingSpade,
		MaterialIconKind.CardsPlayingSpadeMultiple,
		MaterialIconKind.CardsPlayingSpadeMultipleOutline,
		MaterialIconKind.CardsPlayingSpadeOutline,
		MaterialIconKind.CardsSpade,
		MaterialIconKind.CardsSpadeOutline,
		MaterialIconKind.CardsVariant,
		MaterialIconKind.Checkerboard,
		MaterialIconKind.ChessBishop,
		MaterialIconKind.ChessKing,
		MaterialIconKind.ChessKnight,
		MaterialIconKind.ChessPawn,
		MaterialIconKind.ChessQueen,
		MaterialIconKind.ChessRook,
		MaterialIconKind.Controller,
		MaterialIconKind.ControllerClassic,
		MaterialIconKind.ControllerClassicOutline,
		MaterialIconKind.ControllerOff,
		MaterialIconKind.CrownCircle,
		MaterialIconKind.CrownCircleOutline,
		MaterialIconKind.CrystalBall,
		MaterialIconKind.Dice1,
		MaterialIconKind.Dice1Outline,
		MaterialIconKind.ProgressWrench,
		MaterialIconKind.Rake,
		MaterialIconKind.RazorDoubleEdge,
		MaterialIconKind.RazorSingleEdge,
		MaterialIconKind.Rivet,
		MaterialIconKind.Ruler,
		MaterialIconKind.RulerSquare,
		MaterialIconKind.RulerSquareCompass,
		MaterialIconKind.SawBlade,
		MaterialIconKind.ScrewFlatTop,
		MaterialIconKind.ScrewLag,
		MaterialIconKind.ScrewMachineFlatTop,
		MaterialIconKind.ScrewMachineRoundTop,
		MaterialIconKind.ScrewRoundTop,
		MaterialIconKind.Screwdriver,
		MaterialIconKind.SetSquare,
		MaterialIconKind.Shovel,
		MaterialIconKind.ShovelOff,
		MaterialIconKind.Sickle,
		MaterialIconKind.Spade,
		MaterialIconKind.SpiritLevel,
		MaterialIconKind.TapeMeasure,
		MaterialIconKind.Toolbox,
		MaterialIconKind.ToolboxOutline,
		MaterialIconKind.Tools,
		MaterialIconKind.WheelBarrow,
		MaterialIconKind.Wrench,
		MaterialIconKind.WrenchClock,
		MaterialIconKind.WrenchOutline,
		MaterialIconKind.CashLock,
		MaterialIconKind.CashLockOpen,
		MaterialIconKind.CellphoneLock,
		MaterialIconKind.CloudLock,
		MaterialIconKind.CloudLockOutline,
		MaterialIconKind.CookieLock,
		MaterialIconKind.CookieLockOutline,
		MaterialIconKind.CreditCardLock,
		MaterialIconKind.CreditCardLockOutline,
		MaterialIconKind.DatabaseLock,
		MaterialIconKind.DatabaseLockOutline,
		MaterialIconKind.DoorClosedLock,
		MaterialIconKind.DoorSlidingLock,
		MaterialIconKind.DownloadLock,
		MaterialIconKind.DownloadLockOutline,
		MaterialIconKind.EmailLock,
		MaterialIconKind.EmailLockOutline,
		MaterialIconKind.FileLock,
		MaterialIconKind.FileLockOpen,
		MaterialIconKind.FileLockOpenOutline,
		MaterialIconKind.FileLockOutline,
		MaterialIconKind.FolderLock,
		MaterialIconKind.FolderLockOpen,
		MaterialIconKind.FolderLockOpenOutline,
		MaterialIconKind.FolderLockOutline,
		MaterialIconKind.FormTextboxLock,
		MaterialIconKind.GarageLock,
		MaterialIconKind.GarageVariantLock,
		MaterialIconKind.HomeLock,
		MaterialIconKind.HomeLockOpen,
		MaterialIconKind.ImageLock,
		MaterialIconKind.ImageLockOutline,
		MaterialIconKind.LinkLock,
		MaterialIconKind.Lock,
		MaterialIconKind.LockAlert,
		MaterialIconKind.LockAlertOutline,
		MaterialIconKind.LockCheck,
		MaterialIconKind.LockCheckOutline,
		MaterialIconKind.LockClock,
		MaterialIconKind.LockMinus,
		MaterialIconKind.LockMinusOutline,
		MaterialIconKind.LockOff,
		MaterialIconKind.LockOffOutline,
		MaterialIconKind.LockOpen,
		MaterialIconKind.LockOpenAlert,
		MaterialIconKind.LockOpenAlertOutline,
		MaterialIconKind.LockOpenCheck,
		MaterialIconKind.LockOpenCheckOutline,
		MaterialIconKind.LockOpenMinus,
		MaterialIconKind.LockOpenMinusOutline,
		MaterialIconKind.LockOpenOutline,
		MaterialIconKind.LockOpenPlus,
		MaterialIconKind.LockOpenPlusOutline,
		MaterialIconKind.LockOpenRemove,
		MaterialIconKind.LockOpenRemoveOutline,
		MaterialIconKind.LockOpenVariant,
		MaterialIconKind.LockOpenVariantOutline,
		MaterialIconKind.LockOutline,
		MaterialIconKind.LockPlus,
		MaterialIconKind.LockPlusOutline,
		MaterialIconKind.LockQuestion,
		MaterialIconKind.LockRemove,
		MaterialIconKind.LockRemoveOutline,
		MaterialIconKind.LockReset,
		MaterialIconKind.MessageLock,
		MaterialIconKind.MessageLockOutline,
		MaterialIconKind.MessageTextLock,
		MaterialIconKind.MessageTextLockOutline,
		MaterialIconKind.MonitorLock,
		MaterialIconKind.PaperclipLock,
		MaterialIconKind.PenLock,
		MaterialIconKind.PencilLock,
		MaterialIconKind.PencilLockOutline,
		MaterialIconKind.PhoneLock,
		MaterialIconKind.CloudPrint,
		MaterialIconKind.CloudPrintOutline,
		MaterialIconKind.Fax,
		MaterialIconKind.PaperRoll,
		MaterialIconKind.PaperRollOutline,
		MaterialIconKind.Printer,
		MaterialIconKind.Printer3d,
		MaterialIconKind.Printer3dNozzle,
		MaterialIconKind.Printer3dNozzleAlert,
		MaterialIconKind.Printer3dNozzleAlertOutline,
		MaterialIconKind.Printer3dNozzleHeat,
		MaterialIconKind.Printer3dNozzleHeatOutline,
		MaterialIconKind.Printer3dNozzleOff,
		MaterialIconKind.Printer3dNozzleOffOutline,
		MaterialIconKind.Printer3dNozzleOutline,
		MaterialIconKind.Printer3dOff,
		MaterialIconKind.PrinterAlert,
		MaterialIconKind.PrinterCheck,
		MaterialIconKind.PrinterEye,
		MaterialIconKind.PrinterOff,
		MaterialIconKind.PrinterOffOutline,
		MaterialIconKind.PrinterOutline,
		MaterialIconKind.PrinterPos,
		MaterialIconKind.PrinterPosAlert,
		MaterialIconKind.PrinterPosAlertOutline,
		MaterialIconKind.PrinterPosCancel,
		MaterialIconKind.PrinterPosCancelOutline,
		MaterialIconKind.PrinterPosCheck,
		MaterialIconKind.PrinterPosCheckOutline,
		MaterialIconKind.PrinterPosCog,
		MaterialIconKind.PrinterPosCogOutline,
		MaterialIconKind.PrinterPosEdit,
		MaterialIconKind.PrinterPosEditOutline,
		MaterialIconKind.PrinterPosMinus,
		MaterialIconKind.PrinterPosMinusOutline,
		MaterialIconKind.PrinterPosNetwork,
		MaterialIconKind.PrinterPosNetworkOutline,
		MaterialIconKind.PrinterPosOff,
		MaterialIconKind.PrinterPosOffOutline,
		MaterialIconKind.PrinterPosOutline,
		MaterialIconKind.PrinterPosPause,
		MaterialIconKind.PrinterPosPauseOutline,
		MaterialIconKind.PrinterPosPlay,
		MaterialIconKind.PrinterPosPlayOutline,
		MaterialIconKind.PrinterPosPlus,
		MaterialIconKind.PrinterPosPlusOutline,
		MaterialIconKind.PrinterPosRefresh,
		MaterialIconKind.PrinterPosRefreshOutline,
		MaterialIconKind.PrinterPosRemove,
		MaterialIconKind.PrinterPosRemoveOutline,
		MaterialIconKind.PrinterPosStar,
		MaterialIconKind.PrinterPosStarOutline,
		MaterialIconKind.PrinterPosStop,
		MaterialIconKind.PrinterPosStopOutline,
		MaterialIconKind.PrinterPosSync,
		MaterialIconKind.PrinterPosSyncOutline,
		MaterialIconKind.PrinterPosWrench,
		MaterialIconKind.PrinterPosWrenchOutline,
		MaterialIconKind.PrinterSearch,
		MaterialIconKind.PrinterSettings,
		MaterialIconKind.PrinterWireless
	};

	private static readonly MaterialIconKind[] _materialIconKindArray = Enum.GetValues(typeof(MaterialIconKind)).Cast<MaterialIconKind>().Distinct()
		.OrderBy((MaterialIconKind materialIconKi5) => materialIconKi5.ToString(), StringComparer.Ordinal)
		.ToArray();

	internal static DrawingImage ResolveDrawingImage(BitmapSource bitmapSource)
	{
		if (bitmapSource == null)
		{
			return new DrawingImage();
		}
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawImage(bitmapSource, new Rect(0.0, 0.0, bitmapSource.PixelWidth, bitmapSource.PixelHeight));
		}
		return new DrawingImage(drawingVisual.Drawing);
	}

	public static BitmapImage CreateBitmapImage(string value)
	{
		try
		{
			return new BitmapImage(new Uri(value));
		}
		catch (Exception exception)
		{
			AppLogger.LogError(exception);
			return new BitmapImage();
		}
	}

	public static async Task<BitmapImage> ResolveBitmapImageAsync(string value)
	{
		return await Task.Run(delegate
		{
			try
			{
				if (!value.StartsWith("https:"))
				{
					value = "https:" + value;
				}
				using WebClient webClient = new WebClient();
				MemoryStream memoryStream = new MemoryStream(webClient.DownloadData(value));
				try
				{
					BitmapImage bitmapImage = new BitmapImage();
					bitmapImage.BeginInit();
					bitmapImage.StreamSource = memoryStream;
					bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
					bitmapImage.EndInit();
					bitmapImage.Freeze();
					return bitmapImage;
				}
				finally
				{
					((IDisposable)memoryStream).Dispose();
				}
			}
			catch (Exception exception)
			{
				AppLogger.LogError(exception);
				return new BitmapImage();
			}
		});
	}

	public static MaterialIconKind ResolveMaterialIconKind(string value)
	{
		MaterialIconKind materialIconKind = MaterialIconKind.Abacus;
		if (value.IsNullOrEmptyOrLiteralNull())
		{
			return materialIconKind;
		}
		if (CoreItem19.CategoriesItem2.TryGetValue(value, out materialIconKind))
		{
			return materialIconKind;
		}
		return MaterialIconKind.Abacus;
	}

	public static BitmapSource ResolveBitmapSource(DrawingImage drawingImage)
	{
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawImage(drawingImage, new Rect(new Point(0.0, 0.0), new Size(96.0, 96.0)));
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(96, 96, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		return renderTargetBitmap;
	}

	public static BitmapSource ResolveBitmapSourceString(string value)
	{
		MaterialIcon materialIcon = new MaterialIcon();
		Enum.TryParse<MaterialIconKind>(value, out var result);
		materialIcon.Kind = result;
		Geometry geometry = Geometry.Parse(materialIcon.Data);
		geometry.Freeze();
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawGeometry(Brushes.White, null, geometry);
		}
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap(96, 96, 96.0, 96.0, PixelFormats.Pbgra32);
		renderTargetBitmap.Render(drawingVisual);
		return renderTargetBitmap;
	}

	public static DrawingImage ResolveDrawingImageString(string value)
	{
		MaterialIcon materialIcon = new MaterialIcon();
		Enum.TryParse<MaterialIconKind>(value, out var result);
		materialIcon.Kind = result;
		Geometry geometry = Geometry.Parse(materialIcon.Data);
		geometry.Freeze();
		DrawingGroup drawingGroup = new DrawingGroup();
		using (DrawingContext drawingContext = drawingGroup.Open())
		{
			drawingContext.DrawGeometry(Brushes.White, null, geometry);
		}
		return new DrawingImage(drawingGroup);
	}

	public static int CalculateValue(int value)
	{
		return (_materialIconKindArray.Length + value - 1) / value;
	}

	public static int CalculateValueMaterialIconKind(MaterialIconKind materialIconKind, int count)
	{
		int num = Array.IndexOf(_materialIconKindArray, materialIconKind);
		if (num >= 0)
		{
			return num / count;
		}
		return 0;
	}

	public static ObservableCollection<MaterialIconKind> CreateMaterialIconKind(int value, int count)
	{
		return new ObservableCollection<MaterialIconKind>(_materialIconKindArray.Skip(value * count).Take(count));
	}
}
