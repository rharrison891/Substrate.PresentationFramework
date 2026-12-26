using System.Windows.Markup;
using System.Windows.Media;

namespace Substrate.PresentationFramework.Icons;

/// <summary>Unicode code points in the Material font.</summary>
public enum MaterialIcons
{
    /// <summary>Material glyph U+E951.</summary>
    _10K = 0xE951,
    /// <summary>Material glyph U+E952.</summary>
    _10Mp = 0xE952,
    /// <summary>Material glyph U+E953.</summary>
    _11Mp = 0xE953,
    /// <summary>Material glyph U+EB8D.</summary>
    _123 = 0xEB8D,
    /// <summary>Material glyph U+E954.</summary>
    _12Mp = 0xE954,
    /// <summary>Material glyph U+E955.</summary>
    _13Mp = 0xE955,
    /// <summary>Material glyph U+E956.</summary>
    _14Mp = 0xE956,
    /// <summary>Material glyph U+E957.</summary>
    _15Mp = 0xE957,
    /// <summary>Material glyph U+E958.</summary>
    _16Mp = 0xE958,
    /// <summary>Material glyph U+E959.</summary>
    _17Mp = 0xE959,
    /// <summary>Material glyph U+F8FD.</summary>
    _18UpRating = 0xF8FD,
    /// <summary>Material glyph U+E95A.</summary>
    _18Mp = 0xE95A,
    /// <summary>Material glyph U+E95B.</summary>
    _19Mp = 0xE95B,
    /// <summary>Material glyph U+E95C.</summary>
    _1K = 0xE95C,
    /// <summary>Material glyph U+E95D.</summary>
    _1KPlus = 0xE95D,
    /// <summary>Material glyph U+EFCD.</summary>
    _1XMobiledata = 0xEFCD,
    /// <summary>Material glyph U+F7F1.</summary>
    _1XMobiledataBadge = 0xF7F1,
    /// <summary>Material glyph U+E95E.</summary>
    _20Mp = 0xE95E,
    /// <summary>Material glyph U+E95F.</summary>
    _21Mp = 0xE95F,
    /// <summary>Material glyph U+E960.</summary>
    _22Mp = 0xE960,
    /// <summary>Material glyph U+E961.</summary>
    _23Mp = 0xE961,
    /// <summary>Material glyph U+F3F2.</summary>
    _24FpsSelect = 0xF3F2,
    /// <summary>Material glyph U+E962.</summary>
    _24Mp = 0xE962,
    /// <summary>Material glyph U+EF37.</summary>
    _2D = 0xEF37,
    /// <summary>Material glyph U+FFF0E.</summary>
    _2D2 = 0xFFF0E,
    /// <summary>Material glyph U+E963.</summary>
    _2K = 0xE963,
    /// <summary>Material glyph U+E964.</summary>
    _2KPlus = 0xE964,
    /// <summary>Material glyph U+E965.</summary>
    _2Mp = 0xE965,
    /// <summary>Material glyph U+EFCE.</summary>
    _30Fps = 0xEFCE,
    /// <summary>Material glyph U+EFCF.</summary>
    _30FpsSelect = 0xEFCF,
    /// <summary>Material glyph U+E577.</summary>
    _360 = 0xE577,
    /// <summary>Material glyph U+ED38.</summary>
    _3D = 0xED38,
    /// <summary>Material glyph U+FFF0F.</summary>
    _3D2 = 0xFFF0F,
    /// <summary>Material glyph U+E84D.</summary>
    _3DRotation = 0xE84D,
    /// <summary>Material glyph U+EFD0.</summary>
    _3GMobiledata = 0xEFD0,
    /// <summary>Material glyph U+F7F0.</summary>
    _3GMobiledataBadge = 0xF7F0,
    /// <summary>Material glyph U+E966.</summary>
    _3K = 0xE966,
    /// <summary>Material glyph U+E967.</summary>
    _3KPlus = 0xE967,
    /// <summary>Material glyph U+E968.</summary>
    _3Mp = 0xE968,
    /// <summary>Material glyph U+EFD1.</summary>
    _3P = 0xEFD1,
    /// <summary>Material glyph U+EFD2.</summary>
    _4GMobiledata = 0xEFD2,
    /// <summary>Material glyph U+F7EF.</summary>
    _4GMobiledataBadge = 0xF7EF,
    /// <summary>Material glyph U+EFD3.</summary>
    _4GPlusMobiledata = 0xEFD3,
    /// <summary>Material glyph U+E072.</summary>
    _4K = 0xE072,
    /// <summary>Material glyph U+E969.</summary>
    _4KPlus = 0xE969,
    /// <summary>Material glyph U+E96A.</summary>
    _4Mp = 0xE96A,
    /// <summary>Material glyph U+F6F3.</summary>
    _50Mp = 0xF6F3,
    /// <summary>Material glyph U+EF38.</summary>
    _5G = 0xEF38,
    /// <summary>Material glyph U+F7EE.</summary>
    _5GMobiledataBadge = 0xF7EE,
    /// <summary>Material glyph U+E96B.</summary>
    _5K = 0xE96B,
    /// <summary>Material glyph U+E96C.</summary>
    _5KPlus = 0xE96C,
    /// <summary>Material glyph U+E96D.</summary>
    _5Mp = 0xE96D,
    /// <summary>Material glyph U+EFD4.</summary>
    _60Fps = 0xEFD4,
    /// <summary>Material glyph U+EFD5.</summary>
    _60FpsSelect = 0xEFD5,
    /// <summary>Material glyph U+F21E.</summary>
    _6FtApart = 0xF21E,
    /// <summary>Material glyph U+E96E.</summary>
    _6K = 0xE96E,
    /// <summary>Material glyph U+E96F.</summary>
    _6KPlus = 0xE96F,
    /// <summary>Material glyph U+E970.</summary>
    _6Mp = 0xE970,
    /// <summary>Material glyph U+E971.</summary>
    _7K = 0xE971,
    /// <summary>Material glyph U+E972.</summary>
    _7KPlus = 0xE972,
    /// <summary>Material glyph U+E973.</summary>
    _7Mp = 0xE973,
    /// <summary>Material glyph U+E974.</summary>
    _8K = 0xE974,
    /// <summary>Material glyph U+E975.</summary>
    _8KPlus = 0xE975,
    /// <summary>Material glyph U+E976.</summary>
    _8Mp = 0xE976,
    /// <summary>Material glyph U+E977.</summary>
    _9K = 0xE977,
    /// <summary>Material glyph U+E978.</summary>
    _9KPlus = 0xE978,
    /// <summary>Material glyph U+E979.</summary>
    _9Mp = 0xE979,
    /// <summary>Material glyph U+EB94.</summary>
    Abc = 0xEB94,
    /// <summary>Material glyph U+EB3B.</summary>
    AcUnit = 0xEB3B,
    /// <summary>Material glyph U+E855.</summary>
    AccessAlarm = 0xE855,
    /// <summary>Material glyph U+EFD6.</summary>
    AccessTime = 0xEFD6,
    /// <summary>Material glyph U+E84E.</summary>
    Accessibility = 0xE84E,
    /// <summary>Material glyph U+E92C.</summary>
    AccessibilityNew = 0xE92C,
    /// <summary>Material glyph U+E914.</summary>
    Accessible = 0xE914,
    /// <summary>Material glyph U+E934.</summary>
    AccessibleForward = 0xE934,
    /// <summary>Material glyph U+F34E.</summary>
    AccessibleMenu = 0xF34E,
    /// <summary>Material glyph U+E84F.</summary>
    AccountBalance = 0xE84F,
    /// <summary>Material glyph U+E850.</summary>
    AccountBalanceWallet = 0xE850,
    /// <summary>Material glyph U+E851.</summary>
    AccountBox = 0xE851,
    /// <summary>Material glyph U+E852.</summary>
    AccountChild = 0xE852,
    /// <summary>Material glyph U+E659.</summary>
    AccountChildInvert = 0xE659,
    /// <summary>Material glyph U+F20B.</summary>
    AccountCircle = 0xF20B,
    /// <summary>Material glyph U+F7B3.</summary>
    AccountCircleOff = 0xF7B3,
    /// <summary>Material glyph U+E97A.</summary>
    AccountTree = 0xE97A,
    /// <summary>Material glyph U+F502.</summary>
    ActionKey = 0xF502,
    /// <summary>Material glyph U+E1E6.</summary>
    ActivityZone = 0xE1E6,
    /// <summary>Material glyph U+F2C4.</summary>
    Acupuncture = 0xF2C4,
    /// <summary>Material glyph U+E4CB.</summary>
    Acute = 0xE4CB,
    /// <summary>Material glyph U+E65A.</summary>
    Ad = 0xE65A,
    /// <summary>Material glyph U+E65B.</summary>
    AdGroup = 0xE65B,
    /// <summary>Material glyph U+EAE5.</summary>
    AdGroupOff = 0xEAE5,
    /// <summary>Material glyph U+F7B2.</summary>
    AdOff = 0xF7B2,
    /// <summary>Material glyph U+F2EB.</summary>
    AdUnits = 0xF2EB,
    /// <summary>Material glyph U+F4CC.</summary>
    AdaptiveAudioMic = 0xF4CC,
    /// <summary>Material glyph U+F4CB.</summary>
    AdaptiveAudioMicOff = 0xF4CB,
    /// <summary>Material glyph U+E60E.</summary>
    Adb = 0xE60E,
    /// <summary>Material glyph U+E145.</summary>
    Add = 0xE145,
    /// <summary>Material glyph U+F3DD.</summary>
    Add2 = 0xF3DD,
    /// <summary>Material glyph U+E439.</summary>
    AddAPhoto = 0xE439,
    /// <summary>Material glyph U+E72A.</summary>
    AddAd = 0xE72A,
    /// <summary>Material glyph U+E856.</summary>
    AddAlarm = 0xE856,
    /// <summary>Material glyph U+E003.</summary>
    AddAlert = 0xE003,
    /// <summary>Material glyph U+E146.</summary>
    AddBox = 0xE146,
    /// <summary>Material glyph U+E729.</summary>
    AddBusiness = 0xE729,
    /// <summary>Material glyph U+F0B7.</summary>
    AddCall = 0xF0B7,
    /// <summary>Material glyph U+EB86.</summary>
    AddCard = 0xEB86,
    /// <summary>Material glyph U+EF3C.</summary>
    AddChart = 0xEF3C,
    /// <summary>Material glyph U+E990.</summary>
    AddCircle = 0xE990,
    /// <summary>Material glyph U+F425.</summary>
    AddColumnLeft = 0xF425,
    /// <summary>Material glyph U+F424.</summary>
    AddColumnRight = 0xF424,
    /// <summary>Material glyph U+E266.</summary>
    AddComment = 0xE266,
    /// <summary>Material glyph U+F49C.</summary>
    AddDiamond = 0xF49C,
    /// <summary>Material glyph U+F8EB.</summary>
    AddHome = 0xF8EB,
    /// <summary>Material glyph U+F8ED.</summary>
    AddHomeWork = 0xF8ED,
    /// <summary>Material glyph U+E178.</summary>
    AddLink = 0xE178,
    /// <summary>Material glyph U+E567.</summary>
    AddLocation = 0xE567,
    /// <summary>Material glyph U+EF3A.</summary>
    AddLocationAlt = 0xEF3A,
    /// <summary>Material glyph U+E97D.</summary>
    AddModerator = 0xE97D,
    /// <summary>Material glyph U+E091.</summary>
    AddNotes = 0xE091,
    /// <summary>Material glyph U+E43E.</summary>
    AddPhotoAlternate = 0xE43E,
    /// <summary>Material glyph U+E1D3.</summary>
    AddReaction = 0xE1D3,
    /// <summary>Material glyph U+EF3B.</summary>
    AddRoad = 0xEF3B,
    /// <summary>Material glyph U+F423.</summary>
    AddRowAbove = 0xF423,
    /// <summary>Material glyph U+F422.</summary>
    AddRowBelow = 0xF422,
    /// <summary>Material glyph U+E854.</summary>
    AddShoppingCart = 0xE854,
    /// <summary>Material glyph U+F23A.</summary>
    AddTask = 0xF23A,
    /// <summary>Material glyph U+E65C.</summary>
    AddToDrive = 0xE65C,
    /// <summary>Material glyph U+F2B9.</summary>
    AddToHomeScreen = 0xF2B9,
    /// <summary>Material glyph U+E39D.</summary>
    AddToPhotos = 0xE39D,
    /// <summary>Material glyph U+E05C.</summary>
    AddToQueue = 0xE05C,
    /// <summary>Material glyph U+F48E.</summary>
    AddTriangle = 0xF48E,
    /// <summary>Material glyph U+EADA.</summary>
    AdfScanner = 0xEADA,
    /// <summary>Material glyph U+E39E.</summary>
    Adjust = 0xE39E,
    /// <summary>Material glyph U+E48D.</summary>
    AdminMeds = 0xE48D,
    /// <summary>Material glyph U+EF3D.</summary>
    AdminPanelSettings = 0xEF3D,
    /// <summary>Material glyph U+E762.</summary>
    AdsClick = 0xE762,
    /// <summary>Material glyph U+F888.</summary>
    Agender = 0xF888,
    /// <summary>Material glyph U+EA79.</summary>
    Agriculture = 0xEA79,
    /// <summary>Material glyph U+EFD8.</summary>
    Air = 0xEFD8,
    /// <summary>Material glyph U+E2CA.</summary>
    AirFreshener = 0xE2CA,
    /// <summary>Material glyph U+E97E.</summary>
    AirPurifier = 0xE97E,
    /// <summary>Material glyph U+E829.</summary>
    AirPurifierGen = 0xE829,
    /// <summary>Material glyph U+E630.</summary>
    AirlineSeatFlat = 0xE630,
    /// <summary>Material glyph U+E631.</summary>
    AirlineSeatFlatAngled = 0xE631,
    /// <summary>Material glyph U+E632.</summary>
    AirlineSeatIndividualSuite = 0xE632,
    /// <summary>Material glyph U+E633.</summary>
    AirlineSeatLegroomExtra = 0xE633,
    /// <summary>Material glyph U+E634.</summary>
    AirlineSeatLegroomNormal = 0xE634,
    /// <summary>Material glyph U+E635.</summary>
    AirlineSeatLegroomReduced = 0xE635,
    /// <summary>Material glyph U+E636.</summary>
    AirlineSeatReclineExtra = 0xE636,
    /// <summary>Material glyph U+E637.</summary>
    AirlineSeatReclineNormal = 0xE637,
    /// <summary>Material glyph U+E7D0.</summary>
    AirlineStops = 0xE7D0,
    /// <summary>Material glyph U+E7CA.</summary>
    Airlines = 0xE7CA,
    /// <summary>Material glyph U+EFD9.</summary>
    AirplaneTicket = 0xEFD9,
    /// <summary>Material glyph U+E53D.</summary>
    AirplanemodeActive = 0xE53D,
    /// <summary>Material glyph U+E194.</summary>
    AirplanemodeInactive = 0xE194,
    /// <summary>Material glyph U+E055.</summary>
    Airplay = 0xE055,
    /// <summary>Material glyph U+EB3C.</summary>
    AirportShuttle = 0xEB3C,
    /// <summary>Material glyph U+F154.</summary>
    Airware = 0xF154,
    /// <summary>Material glyph U+E857.</summary>
    AlarmOff = 0xE857,
    /// <summary>Material glyph U+E858.</summary>
    AlarmOn = 0xE858,
    /// <summary>Material glyph U+F35B.</summary>
    AlarmPause = 0xF35B,
    /// <summary>Material glyph U+F6B0.</summary>
    AlarmSmartWake = 0xF6B0,
    /// <summary>Material glyph U+E019.</summary>
    Album = 0xE019,
    /// <summary>Material glyph U+E356.</summary>
    AlignCenter = 0xE356,
    /// <summary>Material glyph U+F797.</summary>
    AlignEnd = 0xF797,
    /// <summary>Material glyph U+F796.</summary>
    AlignFlexCenter = 0xF796,
    /// <summary>Material glyph U+F795.</summary>
    AlignFlexEnd = 0xF795,
    /// <summary>Material glyph U+F794.</summary>
    AlignFlexStart = 0xF794,
    /// <summary>Material glyph U+E00F.</summary>
    AlignHorizontalCenter = 0xE00F,
    /// <summary>Material glyph U+E00D.</summary>
    AlignHorizontalLeft = 0xE00D,
    /// <summary>Material glyph U+E010.</summary>
    AlignHorizontalRight = 0xE010,
    /// <summary>Material glyph U+F793.</summary>
    AlignItemsStretch = 0xF793,
    /// <summary>Material glyph U+F792.</summary>
    AlignJustifyCenter = 0xF792,
    /// <summary>Material glyph U+F791.</summary>
    AlignJustifyFlexEnd = 0xF791,
    /// <summary>Material glyph U+F790.</summary>
    AlignJustifyFlexStart = 0xF790,
    /// <summary>Material glyph U+F78F.</summary>
    AlignJustifySpaceAround = 0xF78F,
    /// <summary>Material glyph U+F78E.</summary>
    AlignJustifySpaceBetween = 0xF78E,
    /// <summary>Material glyph U+F78D.</summary>
    AlignJustifySpaceEven = 0xF78D,
    /// <summary>Material glyph U+F78C.</summary>
    AlignJustifyStretch = 0xF78C,
    /// <summary>Material glyph U+F78B.</summary>
    AlignSelfStretch = 0xF78B,
    /// <summary>Material glyph U+F78A.</summary>
    AlignSpaceAround = 0xF78A,
    /// <summary>Material glyph U+F789.</summary>
    AlignSpaceBetween = 0xF789,
    /// <summary>Material glyph U+F788.</summary>
    AlignSpaceEven = 0xF788,
    /// <summary>Material glyph U+F787.</summary>
    AlignStart = 0xF787,
    /// <summary>Material glyph U+F786.</summary>
    AlignStretch = 0xF786,
    /// <summary>Material glyph U+E015.</summary>
    AlignVerticalBottom = 0xE015,
    /// <summary>Material glyph U+E011.</summary>
    AlignVerticalCenter = 0xE011,
    /// <summary>Material glyph U+E00C.</summary>
    AlignVerticalTop = 0xE00C,
    /// <summary>Material glyph U+E97F.</summary>
    AllInbox = 0xE97F,
    /// <summary>Material glyph U+EB3D.</summary>
    AllInclusive = 0xEB3D,
    /// <summary>Material glyph U+E093.</summary>
    AllMatch = 0xE093,
    /// <summary>Material glyph U+E90B.</summary>
    AllOut = 0xE90B,
    /// <summary>Material glyph U+E094.</summary>
    Allergies = 0xE094,
    /// <summary>Material glyph U+E64E.</summary>
    Allergy = 0xE64E,
    /// <summary>Material glyph U+F184.</summary>
    AltRoute = 0xF184,
    /// <summary>Material glyph U+E0E6.</summary>
    AlternateEmail = 0xE0E6,
    /// <summary>Material glyph U+F873.</summary>
    Altitude = 0xF873,
    /// <summary>Material glyph U+F6C4.</summary>
    AmbientScreen = 0xF6C4,
    /// <summary>Material glyph U+F803.</summary>
    Ambulance = 0xF803,
    /// <summary>Material glyph U+F802.</summary>
    Amend = 0xF802,
    /// <summary>Material glyph U+EA13.</summary>
    AmpStories = 0xEA13,
    /// <summary>Material glyph U+EF3E.</summary>
    Analytics = 0xEF3E,
    /// <summary>Material glyph U+F1CD.</summary>
    Anchor = 0xF1CD,
    /// <summary>Material glyph U+E859.</summary>
    Android = 0xE859,
    /// <summary>Material glyph U+EF06.</summary>
    AndroidCell4Bar = 0xEF06,
    /// <summary>Material glyph U+EF09.</summary>
    AndroidCell4BarAlert = 0xEF09,
    /// <summary>Material glyph U+EF08.</summary>
    AndroidCell4BarOff = 0xEF08,
    /// <summary>Material glyph U+EF07.</summary>
    AndroidCell4BarPlus = 0xEF07,
    /// <summary>Material glyph U+EF02.</summary>
    AndroidCell5Bar = 0xEF02,
    /// <summary>Material glyph U+EF05.</summary>
    AndroidCell5BarAlert = 0xEF05,
    /// <summary>Material glyph U+EF04.</summary>
    AndroidCell5BarOff = 0xEF04,
    /// <summary>Material glyph U+EF03.</summary>
    AndroidCell5BarPlus = 0xEF03,
    /// <summary>Material glyph U+EF0D.</summary>
    AndroidCellDual4Bar = 0xEF0D,
    /// <summary>Material glyph U+EF0F.</summary>
    AndroidCellDual4BarAlert = 0xEF0F,
    /// <summary>Material glyph U+EF0E.</summary>
    AndroidCellDual4BarPlus = 0xEF0E,
    /// <summary>Material glyph U+EF0A.</summary>
    AndroidCellDual5Bar = 0xEF0A,
    /// <summary>Material glyph U+EF0C.</summary>
    AndroidCellDual5BarAlert = 0xEF0C,
    /// <summary>Material glyph U+EF0B.</summary>
    AndroidCellDual5BarPlus = 0xEF0B,
    /// <summary>Material glyph U+EF16.</summary>
    AndroidWifi3Bar = 0xEF16,
    /// <summary>Material glyph U+EF1B.</summary>
    AndroidWifi3BarAlert = 0xEF1B,
    /// <summary>Material glyph U+EF1A.</summary>
    AndroidWifi3BarLock = 0xEF1A,
    /// <summary>Material glyph U+EF19.</summary>
    AndroidWifi3BarOff = 0xEF19,
    /// <summary>Material glyph U+EF18.</summary>
    AndroidWifi3BarPlus = 0xEF18,
    /// <summary>Material glyph U+EF17.</summary>
    AndroidWifi3BarQuestion = 0xEF17,
    /// <summary>Material glyph U+EF10.</summary>
    AndroidWifi4Bar = 0xEF10,
    /// <summary>Material glyph U+EF15.</summary>
    AndroidWifi4BarAlert = 0xEF15,
    /// <summary>Material glyph U+EF14.</summary>
    AndroidWifi4BarLock = 0xEF14,
    /// <summary>Material glyph U+EF13.</summary>
    AndroidWifi4BarOff = 0xEF13,
    /// <summary>Material glyph U+EF12.</summary>
    AndroidWifi4BarPlus = 0xEF12,
    /// <summary>Material glyph U+EF11.</summary>
    AndroidWifi4BarQuestion = 0xEF11,
    /// <summary>Material glyph U+F49A.</summary>
    AnimatedImages = 0xF49A,
    /// <summary>Material glyph U+E71C.</summary>
    Animation = 0xE71C,
    /// <summary>Material glyph U+E87F.</summary>
    Announcement = 0xE87F,
    /// <summary>Material glyph U+FFFD2.</summary>
    Antigravity = 0xFFFD2,
    /// <summary>Material glyph U+F2E6.</summary>
    Aod = 0xF2E6,
    /// <summary>Material glyph U+F89F.</summary>
    AodTablet = 0xF89F,
    /// <summary>Material glyph U+F6AC.</summary>
    AodWatch = 0xF6AC,
    /// <summary>Material glyph U+EA40.</summary>
    Apartment = 0xEA40,
    /// <summary>Material glyph U+F1B7.</summary>
    Api = 0xF1B7,
    /// <summary>Material glyph U+F88E.</summary>
    ApkDocument = 0xF88E,
    /// <summary>Material glyph U+F88F.</summary>
    ApkInstall = 0xF88F,
    /// <summary>Material glyph U+F72F.</summary>
    AppBadging = 0xF72F,
    /// <summary>Material glyph U+F2E5.</summary>
    AppBlocking = 0xF2E5,
    /// <summary>Material glyph U+F2CD.</summary>
    AppPromo = 0xF2CD,
    /// <summary>Material glyph U+EF40.</summary>
    AppRegistration = 0xEF40,
    /// <summary>Material glyph U+F2D9.</summary>
    AppSettingsAlt = 0xF2D9,
    /// <summary>Material glyph U+F2DF.</summary>
    AppShortcut = 0xF2DF,
    /// <summary>Material glyph U+EF7B.</summary>
    Apparel = 0xEF7B,
    /// <summary>Material glyph U+E982.</summary>
    Approval = 0xE982,
    /// <summary>Material glyph U+F84A.</summary>
    ApprovalDelegation = 0xF84A,
    /// <summary>Material glyph U+F2C5.</summary>
    ApprovalDelegationOff = 0xF2C5,
    /// <summary>Material glyph U+E5C3.</summary>
    Apps = 0xE5C3,
    /// <summary>Material glyph U+E7CC.</summary>
    AppsOutage = 0xE7CC,
    /// <summary>Material glyph U+FFEA7.</summary>
    AppsPlus = 0xFFEA7,
    /// <summary>Material glyph U+F55A.</summary>
    Aq = 0xF55A,
    /// <summary>Material glyph U+F55B.</summary>
    AqIndoor = 0xF55B,
    /// <summary>Material glyph U+EF7C.</summary>
    ArOnYou = 0xEF7C,
    /// <summary>Material glyph U+E983.</summary>
    ArStickers = 0xE983,
    /// <summary>Material glyph U+EA3B.</summary>
    Architecture = 0xEA3B,
    /// <summary>Material glyph U+E149.</summary>
    Archive = 0xE149,
    /// <summary>Material glyph U+E770.</summary>
    AreaChart = 0xE770,
    /// <summary>Material glyph U+E78A.</summary>
    ArmingCountdown = 0xE78A,
    /// <summary>Material glyph U+F5D7.</summary>
    ArrowAndEdge = 0xF5D7,
    /// <summary>Material glyph U+E5C4.</summary>
    ArrowBack = 0xE5C4,
    /// <summary>Material glyph U+F43A.</summary>
    ArrowBack2 = 0xF43A,
    /// <summary>Material glyph U+E5E0.</summary>
    ArrowBackIos = 0xE5E0,
    /// <summary>Material glyph U+E2EA.</summary>
    ArrowBackIosNew = 0xE2EA,
    /// <summary>Material glyph U+F181.</summary>
    ArrowCircleDown = 0xF181,
    /// <summary>Material glyph U+EAA7.</summary>
    ArrowCircleLeft = 0xEAA7,
    /// <summary>Material glyph U+EAAA.</summary>
    ArrowCircleRight = 0xEAAA,
    /// <summary>Material glyph U+F182.</summary>
    ArrowCircleUp = 0xF182,
    /// <summary>Material glyph U+F4B6.</summary>
    ArrowCoolDown = 0xF4B6,
    /// <summary>Material glyph U+E5DB.</summary>
    ArrowDownward = 0xE5DB,
    /// <summary>Material glyph U+E984.</summary>
    ArrowDownwardAlt = 0xE984,
    /// <summary>Material glyph U+E5C5.</summary>
    ArrowDropDown = 0xE5C5,
    /// <summary>Material glyph U+E5C6.</summary>
    ArrowDropDownCircle = 0xE5C6,
    /// <summary>Material glyph U+E5C7.</summary>
    ArrowDropUp = 0xE5C7,
    /// <summary>Material glyph U+E5C8.</summary>
    ArrowForward = 0xE5C8,
    /// <summary>Material glyph U+E5E1.</summary>
    ArrowForwardIos = 0xE5E1,
    /// <summary>Material glyph U+F837.</summary>
    ArrowInsert = 0xF837,
    /// <summary>Material glyph U+E5DE.</summary>
    ArrowLeft = 0xE5DE,
    /// <summary>Material glyph U+EF7D.</summary>
    ArrowLeftAlt = 0xEF7D,
    /// <summary>Material glyph U+F3D3.</summary>
    ArrowMenuClose = 0xF3D3,
    /// <summary>Material glyph U+F3D2.</summary>
    ArrowMenuOpen = 0xF3D2,
    /// <summary>Material glyph U+F5D6.</summary>
    ArrowOrEdge = 0xF5D6,
    /// <summary>Material glyph U+F8CE.</summary>
    ArrowOutward = 0xF8CE,
    /// <summary>Material glyph U+F69B.</summary>
    ArrowRange = 0xF69B,
    /// <summary>Material glyph U+E5DF.</summary>
    ArrowRight = 0xE5DF,
    /// <summary>Material glyph U+E941.</summary>
    ArrowRightAlt = 0xE941,
    /// <summary>Material glyph U+F82F.</summary>
    ArrowSelectorTool = 0xF82F,
    /// <summary>Material glyph U+EEF6.</summary>
    ArrowShapeUp = 0xEEF6,
    /// <summary>Material glyph U+EEF7.</summary>
    ArrowShapeUpStack = 0xEEF7,
    /// <summary>Material glyph U+EEF8.</summary>
    ArrowShapeUpStack2 = 0xEEF8,
    /// <summary>Material glyph U+EA04.</summary>
    ArrowSplit = 0xEA04,
    /// <summary>Material glyph U+F72E.</summary>
    ArrowTopLeft = 0xF72E,
    /// <summary>Material glyph U+F72D.</summary>
    ArrowTopRight = 0xF72D,
    /// <summary>Material glyph U+F3F4.</summary>
    ArrowUploadProgress = 0xF3F4,
    /// <summary>Material glyph U+F3F5.</summary>
    ArrowUploadReady = 0xF3F5,
    /// <summary>Material glyph U+E5D8.</summary>
    ArrowUpward = 0xE5D8,
    /// <summary>Material glyph U+E986.</summary>
    ArrowUpwardAlt = 0xE986,
    /// <summary>Material glyph U+F4B5.</summary>
    ArrowWarmUp = 0xF4B5,
    /// <summary>Material glyph U+F394.</summary>
    ArrowsInput = 0xF394,
    /// <summary>Material glyph U+EEE4.</summary>
    ArrowsLeftRightCircle = 0xEEE4,
    /// <summary>Material glyph U+F8AB.</summary>
    ArrowsMoreDown = 0xF8AB,
    /// <summary>Material glyph U+F8AC.</summary>
    ArrowsMoreUp = 0xF8AC,
    /// <summary>Material glyph U+F393.</summary>
    ArrowsOutput = 0xF393,
    /// <summary>Material glyph U+F72C.</summary>
    ArrowsOutward = 0xF72C,
    /// <summary>Material glyph U+EEE3.</summary>
    ArrowsUpDownCircle = 0xEEE3,
    /// <summary>Material glyph U+E060.</summary>
    ArtTrack = 0xE060,
    /// <summary>Material glyph U+EF42.</summary>
    Article = 0xEF42,
    /// <summary>Material glyph U+F368.</summary>
    ArticlePerson = 0xF368,
    /// <summary>Material glyph U+F587.</summary>
    ArticleShortcut = 0xF587,
    /// <summary>Material glyph U+E01A.</summary>
    Artist = 0xE01A,
    /// <summary>Material glyph U+E85B.</summary>
    AspectRatio = 0xE85B,
    /// <summary>Material glyph U+F0CC.</summary>
    Assessment = 0xF0CC,
    /// <summary>Material glyph U+E85D.</summary>
    Assignment = 0xE85D,
    /// <summary>Material glyph U+F848.</summary>
    AssignmentAdd = 0xF848,
    /// <summary>Material glyph U+EEEC.</summary>
    AssignmentGlobe = 0xEEEC,
    /// <summary>Material glyph U+E85E.</summary>
    AssignmentInd = 0xE85E,
    /// <summary>Material glyph U+E85F.</summary>
    AssignmentLate = 0xE85F,
    /// <summary>Material glyph U+E860.</summary>
    AssignmentReturn = 0xE860,
    /// <summary>Material glyph U+E861.</summary>
    AssignmentReturned = 0xE861,
    /// <summary>Material glyph U+E862.</summary>
    AssignmentTurnedIn = 0xE862,
    /// <summary>Material glyph U+F8D5.</summary>
    AssistWalker = 0xF8D5,
    /// <summary>Material glyph U+E39F.</summary>
    Assistant = 0xE39F,
    /// <summary>Material glyph U+E987.</summary>
    AssistantDevice = 0xE987,
    /// <summary>Material glyph U+E988.</summary>
    AssistantDirection = 0xE988,
    /// <summary>Material glyph U+E989.</summary>
    AssistantNavigation = 0xE989,
    /// <summary>Material glyph U+F6C1.</summary>
    AssistantOnHub = 0xF6C1,
    /// <summary>Material glyph U+F0C6.</summary>
    AssistantPhoto = 0xF0C6,
    /// <summary>Material glyph U+EB6F.</summary>
    AssuredWorkload = 0xEB6F,
    /// <summary>Material glyph U+F525.</summary>
    Asterisk = 0xF525,
    /// <summary>Material glyph U+F1D9.</summary>
    AstrophotographyAuto = 0xF1D9,
    /// <summary>Material glyph U+F1DA.</summary>
    AstrophotographyOff = 0xF1DA,
    /// <summary>Material glyph U+E573.</summary>
    Atm = 0xE573,
    /// <summary>Material glyph U+EBC7.</summary>
    Atr = 0xEBC7,
    /// <summary>Material glyph U+EA5E.</summary>
    AttachEmail = 0xEA5E,
    /// <summary>Material glyph U+E226.</summary>
    AttachFile = 0xE226,
    /// <summary>Material glyph U+F841.</summary>
    AttachFileAdd = 0xF841,
    /// <summary>Material glyph U+F4D9.</summary>
    AttachFileOff = 0xF4D9,
    /// <summary>Material glyph U+E227.</summary>
    AttachMoney = 0xE227,
    /// <summary>Material glyph U+E2BC.</summary>
    Attachment = 0xE2BC,
    /// <summary>Material glyph U+EA52.</summary>
    Attractions = 0xEA52,
    /// <summary>Material glyph U+EFDB.</summary>
    Attribution = 0xEFDB,
    /// <summary>Material glyph U+FFF03.</summary>
    AudioCapture = 0xFFF03,
    /// <summary>Material glyph U+F58C.</summary>
    AudioDescription = 0xF58C,
    /// <summary>Material glyph U+EB82.</summary>
    AudioFile = 0xEB82,
    /// <summary>Material glyph U+F5D3.</summary>
    AudioVideoReceiver = 0xF5D3,
    /// <summary>Material glyph U+E405.</summary>
    Audiotrack = 0xE405,
    /// <summary>Material glyph U+F8AD.</summary>
    AutoActivityZone = 0xF8AD,
    /// <summary>Material glyph U+E65F.</summary>
    AutoAwesome = 0xE65F,
    /// <summary>Material glyph U+E660.</summary>
    AutoAwesomeMosaic = 0xE660,
    /// <summary>Material glyph U+E661.</summary>
    AutoAwesomeMotion = 0xE661,
    /// <summary>Material glyph U+EA4C.</summary>
    AutoDelete = 0xEA4C,
    /// <summary>Material glyph U+F83E.</summary>
    AutoDetectVoice = 0xF83E,
    /// <summary>Material glyph U+E98A.</summary>
    AutoDrawSolid = 0xE98A,
    /// <summary>Material glyph U+E663.</summary>
    AutoFix = 0xE663,
    /// <summary>Material glyph U+E664.</summary>
    AutoFixNormal = 0xE664,
    /// <summary>Material glyph U+E665.</summary>
    AutoFixOff = 0xE665,
    /// <summary>Material glyph U+E4FB.</summary>
    AutoGraph = 0xE4FB,
    /// <summary>Material glyph U+F6BE.</summary>
    AutoLabel = 0xF6BE,
    /// <summary>Material glyph U+F6BF.</summary>
    AutoMeetingRoom = 0xF6BF,
    /// <summary>Material glyph U+EC20.</summary>
    AutoMode = 0xEC20,
    /// <summary>Material glyph U+F219.</summary>
    AutoReadPause = 0xF219,
    /// <summary>Material glyph U+F216.</summary>
    AutoReadPlay = 0xF216,
    /// <summary>Material glyph U+E214.</summary>
    AutoSchedule = 0xE214,
    /// <summary>Material glyph U+E666.</summary>
    AutoStories = 0xE666,
    /// <summary>Material glyph U+F267.</summary>
    AutoStoriesOff = 0xF267,
    /// <summary>Material glyph U+EF7F.</summary>
    AutoTimer = 0xEF7F,
    /// <summary>Material glyph U+E71E.</summary>
    AutoTowing = 0xE71E,
    /// <summary>Material glyph U+F53F.</summary>
    AutoTransmission = 0xF53F,
    /// <summary>Material glyph U+F6C0.</summary>
    AutoVideocam = 0xF6C0,
    /// <summary>Material glyph U+EFDC.</summary>
    AutofpsSelect = 0xEFDC,
    /// <summary>Material glyph U+F421.</summary>
    Automation = 0xF421,
    /// <summary>Material glyph U+F6B6.</summary>
    Autopause = 0xF6B6,
    /// <summary>Material glyph U+F84B.</summary>
    Autopay = 0xF84B,
    /// <summary>Material glyph U+F6B5.</summary>
    Autoplay = 0xF6B5,
    /// <summary>Material glyph U+E863.</summary>
    Autorenew = 0xE863,
    /// <summary>Material glyph U+F682.</summary>
    Autostop = 0xF682,
    /// <summary>Material glyph U+F4B0.</summary>
    Av1 = 0xF4B0,
    /// <summary>Material glyph U+E01B.</summary>
    AvTimer = 0xE01B,
    /// <summary>Material glyph U+F4AF.</summary>
    Avc = 0xF4AF,
    /// <summary>Material glyph U+F6BB.</summary>
    AvgPace = 0xF6BB,
    /// <summary>Material glyph U+F813.</summary>
    AvgTime = 0xF813,
    /// <summary>Material glyph U+FFFA7.</summary>
    AvocadoBean = 0xFFFA7,
    /// <summary>Material glyph U+F241.</summary>
    AwardMeal = 0xF241,
    /// <summary>Material glyph U+F612.</summary>
    AwardStar = 0xF612,
    /// <summary>Material glyph U+F6EC.</summary>
    Azm = 0xF6EC,
    /// <summary>Material glyph U+EEE2.</summary>
    BCircle = 0xEEE2,
    /// <summary>Material glyph U+F19B.</summary>
    BabyChangingStation = 0xF19B,
    /// <summary>Material glyph U+E764.</summary>
    BackHand = 0xE764,
    /// <summary>Material glyph U+F72B.</summary>
    BackToTab = 0xF72B,
    /// <summary>Material glyph U+F79E.</summary>
    BackgroundDotLarge = 0xF79E,
    /// <summary>Material glyph U+F514.</summary>
    BackgroundDotSmall = 0xF514,
    /// <summary>Material glyph U+F79D.</summary>
    BackgroundGridSmall = 0xF79D,
    /// <summary>Material glyph U+F20A.</summary>
    BackgroundReplace = 0xF20A,
    /// <summary>Material glyph U+F7ED.</summary>
    BacklightHigh = 0xF7ED,
    /// <summary>Material glyph U+F4EF.</summary>
    BacklightHighOff = 0xF4EF,
    /// <summary>Material glyph U+F7EC.</summary>
    BacklightLow = 0xF7EC,
    /// <summary>Material glyph U+F19C.</summary>
    Backpack = 0xF19C,
    /// <summary>Material glyph U+E14A.</summary>
    Backspace = 0xE14A,
    /// <summary>Material glyph U+E864.</summary>
    Backup = 0xE864,
    /// <summary>Material glyph U+EF43.</summary>
    BackupTable = 0xEF43,
    /// <summary>Material glyph U+EA67.</summary>
    Badge = 0xEA67,
    /// <summary>Material glyph U+F156.</summary>
    BadgeCriticalBattery = 0xF156,
    /// <summary>Material glyph U+F2A8.</summary>
    Badminton = 0xF2A8,
    /// <summary>Material glyph U+EA53.</summary>
    BakeryDining = 0xEA53,
    /// <summary>Material glyph U+EAF6.</summary>
    Balance = 0xEAF6,
    /// <summary>Material glyph U+E58F.</summary>
    Balcony = 0xE58F,
    /// <summary>Material glyph U+E172.</summary>
    Ballot = 0xE172,
    /// <summary>Material glyph U+E26B.</summary>
    BarChart = 0xE26B,
    /// <summary>Material glyph U+F681.</summary>
    BarChart4Bars = 0xF681,
    /// <summary>Material glyph U+F411.</summary>
    BarChartOff = 0xF411,
    /// <summary>Material glyph U+E70B.</summary>
    Barcode = 0xE70B,
    /// <summary>Material glyph U+F85C.</summary>
    BarcodeReader = 0xF85C,
    /// <summary>Material glyph U+E70C.</summary>
    BarcodeScanner = 0xE70C,
    /// <summary>Material glyph U+F871.</summary>
    Barefoot = 0xF871,
    /// <summary>Material glyph U+F0F5.</summary>
    BatchPrediction = 0xF0F5,
    /// <summary>Material glyph U+F286.</summary>
    BathBedrock = 0xF286,
    /// <summary>Material glyph U+F6FB.</summary>
    BathOutdoor = 0xF6FB,
    /// <summary>Material glyph U+F6FA.</summary>
    BathPrivate = 0xF6FA,
    /// <summary>Material glyph U+F6F9.</summary>
    BathPublicLarge = 0xF6F9,
    /// <summary>Material glyph U+F2A0.</summary>
    BathSoak = 0xF2A0,
    /// <summary>Material glyph U+EFDD.</summary>
    Bathroom = 0xEFDD,
    /// <summary>Material glyph U+EA41.</summary>
    Bathtub = 0xEA41,
    /// <summary>Material glyph U+EBDC.</summary>
    Battery0Bar = 0xEBDC,
    /// <summary>Material glyph U+F09C.</summary>
    Battery1Bar = 0xF09C,
    /// <summary>Material glyph U+F09D.</summary>
    Battery2Bar = 0xF09D,
    /// <summary>Material glyph U+F09E.</summary>
    Battery3Bar = 0xF09E,
    /// <summary>Material glyph U+F09F.</summary>
    Battery4Bar = 0xF09F,
    /// <summary>Material glyph U+F0A0.</summary>
    Battery5Bar = 0xF0A0,
    /// <summary>Material glyph U+F0A1.</summary>
    Battery6Bar = 0xF0A1,
    /// <summary>Material glyph U+E19C.</summary>
    BatteryAlert = 0xE19C,
    /// <summary>Material glyph U+F30D.</summary>
    BatteryAndroid0 = 0xF30D,
    /// <summary>Material glyph U+F30C.</summary>
    BatteryAndroid1 = 0xF30C,
    /// <summary>Material glyph U+F30B.</summary>
    BatteryAndroid2 = 0xF30B,
    /// <summary>Material glyph U+F30A.</summary>
    BatteryAndroid3 = 0xF30A,
    /// <summary>Material glyph U+F309.</summary>
    BatteryAndroid4 = 0xF309,
    /// <summary>Material glyph U+F308.</summary>
    BatteryAndroid5 = 0xF308,
    /// <summary>Material glyph U+F307.</summary>
    BatteryAndroid6 = 0xF307,
    /// <summary>Material glyph U+F306.</summary>
    BatteryAndroidAlert = 0xF306,
    /// <summary>Material glyph U+F305.</summary>
    BatteryAndroidBolt = 0xF305,
    /// <summary>Material glyph U+F257.</summary>
    BatteryAndroidFrame1 = 0xF257,
    /// <summary>Material glyph U+F256.</summary>
    BatteryAndroidFrame2 = 0xF256,
    /// <summary>Material glyph U+F255.</summary>
    BatteryAndroidFrame3 = 0xF255,
    /// <summary>Material glyph U+F254.</summary>
    BatteryAndroidFrame4 = 0xF254,
    /// <summary>Material glyph U+F253.</summary>
    BatteryAndroidFrame5 = 0xF253,
    /// <summary>Material glyph U+F252.</summary>
    BatteryAndroidFrame6 = 0xF252,
    /// <summary>Material glyph U+F251.</summary>
    BatteryAndroidFrameAlert = 0xF251,
    /// <summary>Material glyph U+F250.</summary>
    BatteryAndroidFrameBolt = 0xF250,
    /// <summary>Material glyph U+F24F.</summary>
    BatteryAndroidFrameFull = 0xF24F,
    /// <summary>Material glyph U+F24E.</summary>
    BatteryAndroidFramePlus = 0xF24E,
    /// <summary>Material glyph U+F24D.</summary>
    BatteryAndroidFrameQuestion = 0xF24D,
    /// <summary>Material glyph U+F24C.</summary>
    BatteryAndroidFrameShare = 0xF24C,
    /// <summary>Material glyph U+F24B.</summary>
    BatteryAndroidFrameShield = 0xF24B,
    /// <summary>Material glyph U+F304.</summary>
    BatteryAndroidFull = 0xF304,
    /// <summary>Material glyph U+F303.</summary>
    BatteryAndroidPlus = 0xF303,
    /// <summary>Material glyph U+F302.</summary>
    BatteryAndroidQuestion = 0xF302,
    /// <summary>Material glyph U+F301.</summary>
    BatteryAndroidShare = 0xF301,
    /// <summary>Material glyph U+F300.</summary>
    BatteryAndroidShield = 0xF300,
    /// <summary>Material glyph U+F7EB.</summary>
    BatteryChange = 0xF7EB,
    /// <summary>Material glyph U+F0A2.</summary>
    BatteryCharging20 = 0xF0A2,
    /// <summary>Material glyph U+FFF3E.</summary>
    BatteryCharging202 = 0xFFF3E,
    /// <summary>Material glyph U+F0A3.</summary>
    BatteryCharging30 = 0xF0A3,
    /// <summary>Material glyph U+FFF3D.</summary>
    BatteryCharging302 = 0xFFF3D,
    /// <summary>Material glyph U+F0A4.</summary>
    BatteryCharging50 = 0xF0A4,
    /// <summary>Material glyph U+FFF3C.</summary>
    BatteryCharging502 = 0xFFF3C,
    /// <summary>Material glyph U+F0A5.</summary>
    BatteryCharging60 = 0xF0A5,
    /// <summary>Material glyph U+FFF3B.</summary>
    BatteryCharging602 = 0xFFF3B,
    /// <summary>Material glyph U+F0A6.</summary>
    BatteryCharging80 = 0xF0A6,
    /// <summary>Material glyph U+FFF3A.</summary>
    BatteryCharging802 = 0xFFF3A,
    /// <summary>Material glyph U+F0A7.</summary>
    BatteryCharging90 = 0xF0A7,
    /// <summary>Material glyph U+E1A3.</summary>
    BatteryChargingFull = 0xE1A3,
    /// <summary>Material glyph U+FFF39.</summary>
    BatteryChargingFull2 = 0xFFF39,
    /// <summary>Material glyph U+F7EA.</summary>
    BatteryError = 0xF7EA,
    /// <summary>Material glyph U+E1A5.</summary>
    BatteryFull = 0xE1A5,
    /// <summary>Material glyph U+F13B.</summary>
    BatteryFullAlt = 0xF13B,
    /// <summary>Material glyph U+F8AE.</summary>
    BatteryHoriz000 = 0xF8AE,
    /// <summary>Material glyph U+F8AF.</summary>
    BatteryHoriz050 = 0xF8AF,
    /// <summary>Material glyph U+F8B0.</summary>
    BatteryHoriz075 = 0xF8B0,
    /// <summary>Material glyph U+F155.</summary>
    BatteryLow = 0xF155,
    /// <summary>Material glyph U+F7E9.</summary>
    BatteryPlus = 0xF7E9,
    /// <summary>Material glyph U+E206.</summary>
    BatteryProfile = 0xE206,
    /// <summary>Material glyph U+EFDE.</summary>
    BatterySaver = 0xEFDE,
    /// <summary>Material glyph U+F67E.</summary>
    BatteryShare = 0xF67E,
    /// <summary>Material glyph U+F67D.</summary>
    BatteryStatusGood = 0xF67D,
    /// <summary>Material glyph U+E1A6.</summary>
    BatteryUnknown = 0xE1A6,
    /// <summary>Material glyph U+F8B1.</summary>
    BatteryVert005 = 0xF8B1,
    /// <summary>Material glyph U+F8B2.</summary>
    BatteryVert020 = 0xF8B2,
    /// <summary>Material glyph U+F8B3.</summary>
    BatteryVert050 = 0xF8B3,
    /// <summary>Material glyph U+EB3E.</summary>
    BeachAccess = 0xEB3E,
    /// <summary>Material glyph U+EFDF.</summary>
    Bed = 0xEFDF,
    /// <summary>Material glyph U+EFE0.</summary>
    BedroomBaby = 0xEFE0,
    /// <summary>Material glyph U+EFE1.</summary>
    BedroomChild = 0xEFE1,
    /// <summary>Material glyph U+EFE2.</summary>
    BedroomParent = 0xEFE2,
    /// <summary>Material glyph U+F159.</summary>
    Bedtime = 0xF159,
    /// <summary>Material glyph U+EB76.</summary>
    BedtimeOff = 0xEB76,
    /// <summary>Material glyph U+E52D.</summary>
    Beenhere = 0xE52D,
    /// <summary>Material glyph U+F285.</summary>
    BeerMeal = 0xF285,
    /// <summary>Material glyph U+F1F4.</summary>
    Bento = 0xF1F4,
    /// <summary>Material glyph U+F6EB.</summary>
    Bia = 0xF6EB,
    /// <summary>Material glyph U+E667.</summary>
    BidLandscape = 0xE667,
    /// <summary>Material glyph U+EF81.</summary>
    BidLandscapeDisabled = 0xEF81,
    /// <summary>Material glyph U+E669.</summary>
    BigtopUpdates = 0xE669,
    /// <summary>Material glyph U+F47B.</summary>
    BikeDock = 0xF47B,
    /// <summary>Material glyph U+F47A.</summary>
    BikeLane = 0xF47A,
    /// <summary>Material glyph U+EF45.</summary>
    BikeScooter = 0xEF45,
    /// <summary>Material glyph U+EA3A.</summary>
    Biotech = 0xEA3A,
    /// <summary>Material glyph U+E828.</summary>
    Blanket = 0xE828,
    /// <summary>Material glyph U+EFE3.</summary>
    Blender = 0xEFE3,
    /// <summary>Material glyph U+F8D6.</summary>
    Blind = 0xF8D6,
    /// <summary>Material glyph U+E286.</summary>
    Blinds = 0xE286,
    /// <summary>Material glyph U+FFF78.</summary>
    Blinds2 = 0xFFF78,
    /// <summary>Material glyph U+FFF79.</summary>
    Blinds2Closed = 0xFFF79,
    /// <summary>Material glyph U+EC1F.</summary>
    BlindsClosed = 0xEC1F,
    /// <summary>Material glyph U+F08C.</summary>
    Block = 0xF08C,
    /// <summary>Material glyph U+E097.</summary>
    BloodPressure = 0xE097,
    /// <summary>Material glyph U+EFE4.</summary>
    Bloodtype = 0xEFE4,
    /// <summary>Material glyph U+E1A7.</summary>
    Bluetooth = 0xE1A7,
    /// <summary>Material glyph U+E60F.</summary>
    BluetoothAudio = 0xE60F,
    /// <summary>Material glyph U+E1A8.</summary>
    BluetoothConnected = 0xE1A8,
    /// <summary>Material glyph U+E1A9.</summary>
    BluetoothDisabled = 0xE1A9,
    /// <summary>Material glyph U+EFE5.</summary>
    BluetoothDrive = 0xEFE5,
    /// <summary>Material glyph U+E3A2.</summary>
    BlurCircular = 0xE3A2,
    /// <summary>Material glyph U+E3A3.</summary>
    BlurLinear = 0xE3A3,
    /// <summary>Material glyph U+E84C.</summary>
    BlurMedium = 0xE84C,
    /// <summary>Material glyph U+E3A4.</summary>
    BlurOff = 0xE3A4,
    /// <summary>Material glyph U+E3A5.</summary>
    BlurOn = 0xE3A5,
    /// <summary>Material glyph U+E8CF.</summary>
    BlurShort = 0xE8CF,
    /// <summary>Material glyph U+F36D.</summary>
    BoatBus = 0xF36D,
    /// <summary>Material glyph U+F36C.</summary>
    BoatRailway = 0xF36C,
    /// <summary>Material glyph U+E098.</summary>
    BodyFat = 0xE098,
    /// <summary>Material glyph U+E099.</summary>
    BodySystem = 0xE099,
    /// <summary>Material glyph U+EA0B.</summary>
    Bolt = 0xEA0B,
    /// <summary>Material glyph U+FFF6A.</summary>
    BoltBoost = 0xFFF6A,
    /// <summary>Material glyph U+F568.</summary>
    Bomb = 0xF568,
    /// <summary>Material glyph U+E86E.</summary>
    Book = 0xE86E,
    /// <summary>Material glyph U+F53E.</summary>
    Book2 = 0xF53E,
    /// <summary>Material glyph U+F53D.</summary>
    Book3 = 0xF53D,
    /// <summary>Material glyph U+F53C.</summary>
    Book4 = 0xF53C,
    /// <summary>Material glyph U+F53B.</summary>
    Book5 = 0xF53B,
    /// <summary>Material glyph U+F3DF.</summary>
    Book6 = 0xF3DF,
    /// <summary>Material glyph U+F2E4.</summary>
    BookOnline = 0xF2E4,
    /// <summary>Material glyph U+F3E7.</summary>
    BookRibbon = 0xF3E7,
    /// <summary>Material glyph U+E8E7.</summary>
    Bookmark = 0xE8E7,
    /// <summary>Material glyph U+E598.</summary>
    BookmarkAdd = 0xE598,
    /// <summary>Material glyph U+E599.</summary>
    BookmarkAdded = 0xE599,
    /// <summary>Material glyph U+F410.</summary>
    BookmarkBag = 0xF410,
    /// <summary>Material glyph U+F457.</summary>
    BookmarkCheck = 0xF457,
    /// <summary>Material glyph U+F456.</summary>
    BookmarkFlag = 0xF456,
    /// <summary>Material glyph U+F455.</summary>
    BookmarkHeart = 0xF455,
    /// <summary>Material glyph U+F7B1.</summary>
    BookmarkManager = 0xF7B1,
    /// <summary>Material glyph U+E59A.</summary>
    BookmarkRemove = 0xE59A,
    /// <summary>Material glyph U+EEE8.</summary>
    BookmarkStacks = 0xEEE8,
    /// <summary>Material glyph U+F454.</summary>
    BookmarkStar = 0xF454,
    /// <summary>Material glyph U+E98B.</summary>
    Bookmarks = 0xE98B,
    /// <summary>Material glyph U+EF82.</summary>
    BooksMoviesAndMusic = 0xEF82,
    /// <summary>Material glyph U+E228.</summary>
    BorderAll = 0xE228,
    /// <summary>Material glyph U+E229.</summary>
    BorderBottom = 0xE229,
    /// <summary>Material glyph U+E22A.</summary>
    BorderClear = 0xE22A,
    /// <summary>Material glyph U+E22B.</summary>
    BorderColor = 0xE22B,
    /// <summary>Material glyph U+E22C.</summary>
    BorderHorizontal = 0xE22C,
    /// <summary>Material glyph U+E22D.</summary>
    BorderInner = 0xE22D,
    /// <summary>Material glyph U+E22E.</summary>
    BorderLeft = 0xE22E,
    /// <summary>Material glyph U+E22F.</summary>
    BorderOuter = 0xE22F,
    /// <summary>Material glyph U+E230.</summary>
    BorderRight = 0xE230,
    /// <summary>Material glyph U+E231.</summary>
    BorderStyle = 0xE231,
    /// <summary>Material glyph U+E232.</summary>
    BorderTop = 0xE232,
    /// <summary>Material glyph U+E233.</summary>
    BorderVertical = 0xE233,
    /// <summary>Material glyph U+F40D.</summary>
    Borg = 0xF40D,
    /// <summary>Material glyph U+E730.</summary>
    BottomAppBar = 0xE730,
    /// <summary>Material glyph U+E72D.</summary>
    BottomDrawer = 0xE72D,
    /// <summary>Material glyph U+E98C.</summary>
    BottomNavigation = 0xE98C,
    /// <summary>Material glyph U+F72A.</summary>
    BottomPanelClose = 0xF72A,
    /// <summary>Material glyph U+F729.</summary>
    BottomPanelOpen = 0xF729,
    /// <summary>Material glyph U+F684.</summary>
    BottomRightClick = 0xF684,
    /// <summary>Material glyph U+E98D.</summary>
    BottomSheets = 0xE98D,
    /// <summary>Material glyph U+F5A4.</summary>
    Box = 0xF5A4,
    /// <summary>Material glyph U+F5A5.</summary>
    BoxAdd = 0xF5A5,
    /// <summary>Material glyph U+F5A6.</summary>
    BoxEdit = 0xF5A6,
    /// <summary>Material glyph U+EB67.</summary>
    Boy = 0xEB67,
    /// <summary>Material glyph U+E98E.</summary>
    BrandAwareness = 0xE98E,
    /// <summary>Material glyph U+F4F1.</summary>
    BrandFamily = 0xF4F1,
    /// <summary>Material glyph U+E06B.</summary>
    BrandingWatermark = 0xE06B,
    /// <summary>Material glyph U+EA54.</summary>
    BreakfastDining = 0xEA54,
    /// <summary>Material glyph U+EA08.</summary>
    BreakingNews = 0xEA08,
    /// <summary>Material glyph U+F0BA.</summary>
    BreakingNewsAlt1 = 0xF0BA,
    /// <summary>Material glyph U+F856.</summary>
    Breastfeeding = 0xF856,
    /// <summary>Material glyph U+F388.</summary>
    Brick = 0xF388,
    /// <summary>Material glyph U+F246.</summary>
    BriefcaseMeal = 0xF246,
    /// <summary>Material glyph U+E3FA.</summary>
    Brightness1 = 0xE3FA,
    /// <summary>Material glyph U+F036.</summary>
    Brightness2 = 0xF036,
    /// <summary>Material glyph U+E3A8.</summary>
    Brightness3 = 0xE3A8,
    /// <summary>Material glyph U+E3A9.</summary>
    Brightness4 = 0xE3A9,
    /// <summary>Material glyph U+E3AA.</summary>
    Brightness5 = 0xE3AA,
    /// <summary>Material glyph U+E3AB.</summary>
    Brightness6 = 0xE3AB,
    /// <summary>Material glyph U+E3AC.</summary>
    Brightness7 = 0xE3AC,
    /// <summary>Material glyph U+F5CF.</summary>
    BrightnessAlert = 0xF5CF,
    /// <summary>Material glyph U+E1AB.</summary>
    BrightnessAuto = 0xE1AB,
    /// <summary>Material glyph U+F7E8.</summary>
    BrightnessEmpty = 0xF7E8,
    /// <summary>Material glyph U+E1AC.</summary>
    BrightnessHigh = 0xE1AC,
    /// <summary>Material glyph U+E1AD.</summary>
    BrightnessLow = 0xE1AD,
    /// <summary>Material glyph U+E1AE.</summary>
    BrightnessMedium = 0xE1AE,
    /// <summary>Material glyph U+E016.</summary>
    BringYourOwnIp = 0xE016,
    /// <summary>Material glyph U+F8F8.</summary>
    BroadcastOnHome = 0xF8F8,
    /// <summary>Material glyph U+F8F9.</summary>
    BroadcastOnPersonal = 0xF8F9,
    /// <summary>Material glyph U+E3AD.</summary>
    BrokenImage = 0xE3AD,
    /// <summary>Material glyph U+EB13.</summary>
    Browse = 0xEB13,
    /// <summary>Material glyph U+F8A5.</summary>
    BrowseActivity = 0xF8A5,
    /// <summary>Material glyph U+EBD1.</summary>
    BrowseGallery = 0xEBD1,
    /// <summary>Material glyph U+EF47.</summary>
    BrowserNotSupported = 0xEF47,
    /// <summary>Material glyph U+E7CF.</summary>
    BrowserUpdated = 0xE7CF,
    /// <summary>Material glyph U+EA73.</summary>
    BrunchDining = 0xEA73,
    /// <summary>Material glyph U+E3AE.</summary>
    Brush = 0xE3AE,
    /// <summary>Material glyph U+EF83.</summary>
    Bubble = 0xEF83,
    /// <summary>Material glyph U+E6DD.</summary>
    BubbleChart = 0xE6DD,
    /// <summary>Material glyph U+F64E.</summary>
    Bubbles = 0xF64E,
    /// <summary>Material glyph U+EF2A.</summary>
    BucketCheck = 0xEF2A,
    /// <summary>Material glyph U+E868.</summary>
    BugReport = 0xE868,
    /// <summary>Material glyph U+F8CD.</summary>
    Build = 0xF8CD,
    /// <summary>Material glyph U+EF48.</summary>
    BuildCircle = 0xEF48,
    /// <summary>Material glyph U+FFEC7.</summary>
    BulletChart = 0xFFEC7,
    /// <summary>Material glyph U+E591.</summary>
    Bungalow = 0xE591,
    /// <summary>Material glyph U+E43C.</summary>
    BurstMode = 0xE43C,
    /// <summary>Material glyph U+E98F.</summary>
    BusAlert = 0xE98F,
    /// <summary>Material glyph U+FFFA2.</summary>
    BusMapPin = 0xFFFA2,
    /// <summary>Material glyph U+F36B.</summary>
    BusRailway = 0xF36B,
    /// <summary>Material glyph U+E7EE.</summary>
    Business = 0xE7EE,
    /// <summary>Material glyph U+EB3F.</summary>
    BusinessCenter = 0xEB3F,
    /// <summary>Material glyph U+F84C.</summary>
    BusinessChip = 0xF84C,
    /// <summary>Material glyph U+EF84.</summary>
    BusinessMessages = 0xEF84,
    /// <summary>Material glyph U+E72F.</summary>
    ButtonsAlt = 0xE72F,
    /// <summary>Material glyph U+E589.</summary>
    Cabin = 0xE589,
    /// <summary>Material glyph U+EFE6.</summary>
    Cable = 0xEFE6,
    /// <summary>Material glyph U+F479.</summary>
    CableCar = 0xF479,
    /// <summary>Material glyph U+E86A.</summary>
    Cached = 0xE86A,
    /// <summary>Material glyph U+F4B4.</summary>
    Cadence = 0xF4B4,
    /// <summary>Material glyph U+E7E9.</summary>
    Cake = 0xE7E9,
    /// <summary>Material glyph U+F85B.</summary>
    CakeAdd = 0xF85B,
    /// <summary>Material glyph U+EA5F.</summary>
    Calculate = 0xEA5F,
    /// <summary>Material glyph U+EF85.</summary>
    CalendarAddOn = 0xEF85,
    /// <summary>Material glyph U+F0BB.</summary>
    CalendarAppsScript = 0xF0BB,
    /// <summary>Material glyph U+F243.</summary>
    CalendarCheck = 0xF243,
    /// <summary>Material glyph U+F540.</summary>
    CalendarClock = 0xF540,
    /// <summary>Material glyph U+F242.</summary>
    CalendarLock = 0xF242,
    /// <summary>Material glyph U+F296.</summary>
    CalendarMeal = 0xF296,
    /// <summary>Material glyph U+F240.</summary>
    CalendarMeal2 = 0xF240,
    /// <summary>Material glyph U+EBCC.</summary>
    CalendarMonth = 0xEBCC,
    /// <summary>Material glyph U+E935.</summary>
    CalendarToday = 0xE935,
    /// <summary>Material glyph U+E936.</summary>
    CalendarViewDay = 0xE936,
    /// <summary>Material glyph U+EFE7.</summary>
    CalendarViewMonth = 0xEFE7,
    /// <summary>Material glyph U+EFE8.</summary>
    CalendarViewWeek = 0xEFE8,
    /// <summary>Material glyph U+F0D4.</summary>
    Call = 0xF0D4,
    /// <summary>Material glyph U+F0BC.</summary>
    CallEnd = 0xF0BC,
    /// <summary>Material glyph U+E08E.</summary>
    CallLog = 0xE08E,
    /// <summary>Material glyph U+E0B2.</summary>
    CallMade = 0xE0B2,
    /// <summary>Material glyph U+E0B3.</summary>
    CallMerge = 0xE0B3,
    /// <summary>Material glyph U+E0B4.</summary>
    CallMissed = 0xE0B4,
    /// <summary>Material glyph U+E0E4.</summary>
    CallMissedOutgoing = 0xE0E4,
    /// <summary>Material glyph U+F652.</summary>
    CallQuality = 0xF652,
    /// <summary>Material glyph U+E0B5.</summary>
    CallReceived = 0xE0B5,
    /// <summary>Material glyph U+E0B6.</summary>
    CallSplit = 0xE0B6,
    /// <summary>Material glyph U+E06C.</summary>
    CallToAction = 0xE06C,
    /// <summary>Material glyph U+E3AF.</summary>
    Camera = 0xE3AF,
    /// <summary>Material glyph U+E412.</summary>
    CameraAlt = 0xE412,
    /// <summary>Material glyph U+E8FC.</summary>
    CameraEnhance = 0xE8FC,
    /// <summary>Material glyph U+F2C9.</summary>
    CameraFront = 0xF2C9,
    /// <summary>Material glyph U+EFE9.</summary>
    CameraIndoor = 0xEFE9,
    /// <summary>Material glyph U+EFEA.</summary>
    CameraOutdoor = 0xEFEA,
    /// <summary>Material glyph U+F2C8.</summary>
    CameraRear = 0xF2C8,
    /// <summary>Material glyph U+E3B3.</summary>
    CameraRoll = 0xE3B3,
    /// <summary>Material glyph U+F7A6.</summary>
    CameraVideo = 0xF7A6,
    /// <summary>Material glyph U+EFEB.</summary>
    Cameraswitch = 0xEFEB,
    /// <summary>Material glyph U+EF49.</summary>
    Campaign = 0xEF49,
    /// <summary>Material glyph U+F8A2.</summary>
    Camping = 0xF8A2,
    /// <summary>Material glyph U+E888.</summary>
    Cancel = 0xE888,
    /// <summary>Material glyph U+E0E9.</summary>
    CancelPresentation = 0xE0E9,
    /// <summary>Material glyph U+EA39.</summary>
    CancelScheduleSend = 0xEA39,
    /// <summary>Material glyph U+F588.</summary>
    Candle = 0xF588,
    /// <summary>Material glyph U+EAD4.</summary>
    CandlestickChart = 0xEAD4,
    /// <summary>Material glyph U+F2F3.</summary>
    Cannabis = 0xF2F3,
    /// <summary>Material glyph U+F728.</summary>
    CaptivePortal = 0xF728,
    /// <summary>Material glyph U+F727.</summary>
    Capture = 0xF727,
    /// <summary>Material glyph U+EBF2.</summary>
    CarCrash = 0xEBF2,
    /// <summary>Material glyph U+F344.</summary>
    CarDefrostLeft = 0xF344,
    /// <summary>Material glyph U+F343.</summary>
    CarDefrostLowLeft = 0xF343,
    /// <summary>Material glyph U+F342.</summary>
    CarDefrostLowRight = 0xF342,
    /// <summary>Material glyph U+F278.</summary>
    CarDefrostMidLeft = 0xF278,
    /// <summary>Material glyph U+F341.</summary>
    CarDefrostMidLowLeft = 0xF341,
    /// <summary>Material glyph U+F277.</summary>
    CarDefrostMidLowRight = 0xF277,
    /// <summary>Material glyph U+F340.</summary>
    CarDefrostMidRight = 0xF340,
    /// <summary>Material glyph U+F33F.</summary>
    CarDefrostRight = 0xF33F,
    /// <summary>Material glyph U+F33E.</summary>
    CarFanLowLeft = 0xF33E,
    /// <summary>Material glyph U+F33D.</summary>
    CarFanLowMidLeft = 0xF33D,
    /// <summary>Material glyph U+F33C.</summary>
    CarFanLowRight = 0xF33C,
    /// <summary>Material glyph U+F33B.</summary>
    CarFanMidLeft = 0xF33B,
    /// <summary>Material glyph U+F33A.</summary>
    CarFanMidLowRight = 0xF33A,
    /// <summary>Material glyph U+F339.</summary>
    CarFanMidRight = 0xF339,
    /// <summary>Material glyph U+F338.</summary>
    CarFanRecirculate = 0xF338,
    /// <summary>Material glyph U+FFF40.</summary>
    CarFanRecirculate2 = 0xFFF40,
    /// <summary>Material glyph U+F337.</summary>
    CarGear = 0xF337,
    /// <summary>Material glyph U+F336.</summary>
    CarLock = 0xF336,
    /// <summary>Material glyph U+F335.</summary>
    CarMirrorHeat = 0xF335,
    /// <summary>Material glyph U+EA55.</summary>
    CarRental = 0xEA55,
    /// <summary>Material glyph U+EA56.</summary>
    CarRepair = 0xEA56,
    /// <summary>Material glyph U+FFEBE.</summary>
    CarSeatOff = 0xFFEBE,
    /// <summary>Material glyph U+F4E3.</summary>
    CarTag = 0xF4E3,
    /// <summary>Material glyph U+E8F6.</summary>
    CardGiftcard = 0xE8F6,
    /// <summary>Material glyph U+E8F7.</summary>
    CardMembership = 0xE8F7,
    /// <summary>Material glyph U+E8F8.</summary>
    CardTravel = 0xE8F8,
    /// <summary>Material glyph U+F4B9.</summary>
    CardioLoad = 0xF4B9,
    /// <summary>Material glyph U+E09C.</summary>
    Cardiology = 0xE09C,
    /// <summary>Material glyph U+E991.</summary>
    Cards = 0xE991,
    /// <summary>Material glyph U+F38F.</summary>
    CardsStack = 0xF38F,
    /// <summary>Material glyph U+F375.</summary>
    CardsStar = 0xF375,
    /// <summary>Material glyph U+F1F8.</summary>
    Carpenter = 0xF1F8,
    /// <summary>Material glyph U+EB08.</summary>
    CarryOnBag = 0xEB08,
    /// <summary>Material glyph U+EB0B.</summary>
    CarryOnBagChecked = 0xEB0B,
    /// <summary>Material glyph U+EB0A.</summary>
    CarryOnBagInactive = 0xEB0A,
    /// <summary>Material glyph U+EB09.</summary>
    CarryOnBagQuestion = 0xEB09,
    /// <summary>Material glyph U+E992.</summary>
    Cases = 0xE992,
    /// <summary>Material glyph U+EB40.</summary>
    Casino = 0xEB40,
    /// <summary>Material glyph U+E307.</summary>
    Cast = 0xE307,
    /// <summary>Material glyph U+E308.</summary>
    CastConnected = 0xE308,
    /// <summary>Material glyph U+EFEC.</summary>
    CastForEducation = 0xEFEC,
    /// <summary>Material glyph U+F5F0.</summary>
    CastPause = 0xF5F0,
    /// <summary>Material glyph U+F5EF.</summary>
    CastWarning = 0xF5EF,
    /// <summary>Material glyph U+EAB1.</summary>
    Castle = 0xEAB1,
    /// <summary>Material glyph U+E72C.</summary>
    Category = 0xE72C,
    /// <summary>Material glyph U+F437.</summary>
    CategorySearch = 0xF437,
    /// <summary>Material glyph U+EA65.</summary>
    Celebration = 0xEA65,
    /// <summary>Material glyph U+F82E.</summary>
    CellMerge = 0xF82E,
    /// <summary>Material glyph U+EBBA.</summary>
    CellTower = 0xEBBA,
    /// <summary>Material glyph U+E0EC.</summary>
    CellWifi = 0xE0EC,
    /// <summary>Material glyph U+E3B4.</summary>
    CenterFocusStrong = 0xE3B4,
    /// <summary>Material glyph U+E3B5.</summary>
    CenterFocusWeak = 0xE3B5,
    /// <summary>Material glyph U+EFED.</summary>
    Chair = 0xEFED,
    /// <summary>Material glyph U+EFEE.</summary>
    ChairAlt = 0xEFEE,
    /// <summary>Material glyph U+F29F.</summary>
    ChairCounter = 0xF29F,
    /// <summary>Material glyph U+F29E.</summary>
    ChairFireplace = 0xF29E,
    /// <summary>Material glyph U+F29D.</summary>
    ChairUmbrella = 0xF29D,
    /// <summary>Material glyph U+E585.</summary>
    Chalet = 0xE585,
    /// <summary>Material glyph U+E2E7.</summary>
    ChangeCircle = 0xE2E7,
    /// <summary>Material glyph U+E86B.</summary>
    ChangeHistory = 0xE86B,
    /// <summary>Material glyph U+E2AE.</summary>
    Charger = 0xE2AE,
    /// <summary>Material glyph U+F2E3.</summary>
    ChargingStation = 0xF2E3,
    /// <summary>Material glyph U+E473.</summary>
    ChartData = 0xE473,
    /// <summary>Material glyph U+E0C9.</summary>
    Chat = 0xE0C9,
    /// <summary>Material glyph U+F0F3.</summary>
    ChatAddOn = 0xF0F3,
    /// <summary>Material glyph U+F0BD.</summary>
    ChatAppsScript = 0xF0BD,
    /// <summary>Material glyph U+E0CB.</summary>
    ChatBubble = 0xE0CB,
    /// <summary>Material glyph U+FFFBB.</summary>
    ChatBubbleOff = 0xFFFBB,
    /// <summary>Material glyph U+EEED.</summary>
    ChatDashed = 0xEEED,
    /// <summary>Material glyph U+FFEAC.</summary>
    ChatDisplay = 0xFFEAC,
    /// <summary>Material glyph U+F7AC.</summary>
    ChatError = 0xF7AC,
    /// <summary>Material glyph U+F52B.</summary>
    ChatInfo = 0xF52B,
    /// <summary>Material glyph U+F6BD.</summary>
    ChatPasteGo = 0xF6BD,
    /// <summary>Material glyph U+F3CB.</summary>
    ChatPasteGo2 = 0xF3CB,
    /// <summary>Material glyph U+E668.</summary>
    Check = 0xE668,
    /// <summary>Material glyph U+FFF85.</summary>
    CheckAlert = 0xFFF85,
    /// <summary>Material glyph U+E9DE.</summary>
    CheckBox = 0xE9DE,
    /// <summary>Material glyph U+E835.</summary>
    CheckBoxOutlineBlank = 0xE835,
    /// <summary>Material glyph U+F0BE.</summary>
    CheckCircle = 0xF0BE,
    /// <summary>Material glyph U+F27E.</summary>
    CheckCircleUnread = 0xF27E,
    /// <summary>Material glyph U+F6F6.</summary>
    CheckInOut = 0xF6F6,
    /// <summary>Material glyph U+F88A.</summary>
    CheckIndeterminateSmall = 0xF88A,
    /// <summary>Material glyph U+F88B.</summary>
    CheckSmall = 0xF88B,
    /// <summary>Material glyph U+E70D.</summary>
    Checkbook = 0xE70D,
    /// <summary>Material glyph U+EB0C.</summary>
    CheckedBag = 0xEB0C,
    /// <summary>Material glyph U+EB0D.</summary>
    CheckedBagQuestion = 0xEB0D,
    /// <summary>Material glyph U+E6B1.</summary>
    Checklist = 0xE6B1,
    /// <summary>Material glyph U+E6B3.</summary>
    ChecklistRtl = 0xE6B3,
    /// <summary>Material glyph U+F19E.</summary>
    Checkroom = 0xF19E,
    /// <summary>Material glyph U+F6A8.</summary>
    Cheer = 0xF6A8,
    /// <summary>Material glyph U+F357.</summary>
    ChefHat = 0xF357,
    /// <summary>Material glyph U+F5E7.</summary>
    Chess = 0xF5E7,
    /// <summary>Material glyph U+F261.</summary>
    ChessBishop = 0xF261,
    /// <summary>Material glyph U+F262.</summary>
    ChessBishop2 = 0xF262,
    /// <summary>Material glyph U+F25F.</summary>
    ChessKing = 0xF25F,
    /// <summary>Material glyph U+F260.</summary>
    ChessKing2 = 0xF260,
    /// <summary>Material glyph U+F25E.</summary>
    ChessKnight = 0xF25E,
    /// <summary>Material glyph U+F3B6.</summary>
    ChessPawn = 0xF3B6,
    /// <summary>Material glyph U+F25D.</summary>
    ChessPawn2 = 0xF25D,
    /// <summary>Material glyph U+F25C.</summary>
    ChessQueen = 0xF25C,
    /// <summary>Material glyph U+F25B.</summary>
    ChessRook = 0xF25B,
    /// <summary>Material glyph U+F46B.</summary>
    ChevronBackward = 0xF46B,
    /// <summary>Material glyph U+F46A.</summary>
    ChevronForward = 0xF46A,
    /// <summary>Material glyph U+E5CB.</summary>
    ChevronLeft = 0xE5CB,
    /// <summary>Material glyph U+EEC3.</summary>
    ChevronLineUp = 0xEEC3,
    /// <summary>Material glyph U+E5CC.</summary>
    ChevronRight = 0xE5CC,
    /// <summary>Material glyph U+EB41.</summary>
    ChildCare = 0xEB41,
    /// <summary>Material glyph U+EF80.</summary>
    ChildFriendly = 0xEF80,
    /// <summary>Material glyph U+EF30.</summary>
    ChildHat = 0xEF30,
    /// <summary>Material glyph U+F821.</summary>
    ChipExtraction = 0xF821,
    /// <summary>Material glyph U+E993.</summary>
    Chips = 0xE993,
    /// <summary>Material glyph U+E86D.</summary>
    ChromeReaderMode = 0xE86D,
    /// <summary>Material glyph U+F17B.</summary>
    Chromecast2 = 0xF17B,
    /// <summary>Material glyph U+E83C.</summary>
    ChromecastDevice = 0xE83C,
    /// <summary>Material glyph U+EBB2.</summary>
    Chronic = 0xEBB2,
    /// <summary>Material glyph U+EAAE.</summary>
    Church = 0xEAAE,
    /// <summary>Material glyph U+F853.</summary>
    CinematicBlur = 0xF853,
    /// <summary>Material glyph U+EF4A.</summary>
    Circle = 0xEF4A,
    /// <summary>Material glyph U+EEE1.</summary>
    CircleCircle = 0xEEE1,
    /// <summary>Material glyph U+E994.</summary>
    CircleNotifications = 0xE994,
    /// <summary>Material glyph U+E7EA.</summary>
    Circles = 0xE7EA,
    /// <summary>Material glyph U+E7EC.</summary>
    CirclesExt = 0xE7EC,
    /// <summary>Material glyph U+F0BF.</summary>
    Clarify = 0xF0BF,
    /// <summary>Material glyph U+F21F.</summary>
    CleanHands = 0xF21F,
    /// <summary>Material glyph U+E995.</summary>
    Cleaning = 0xE995,
    /// <summary>Material glyph U+F8B4.</summary>
    CleaningBucket = 0xF8B4,
    /// <summary>Material glyph U+F0FF.</summary>
    CleaningServices = 0xF0FF,
    /// <summary>Material glyph U+E5CD.</summary>
    Clear = 0xE5CD,
    /// <summary>Material glyph U+E0B8.</summary>
    ClearAll = 0xE0B8,
    /// <summary>Material glyph U+F157.</summary>
    ClearDay = 0xF157,
    /// <summary>Material glyph U+F8B5.</summary>
    ClimateMiniSplit = 0xF8B5,
    /// <summary>Material glyph U+E09E.</summary>
    ClinicalNotes = 0xE09E,
    /// <summary>Material glyph U+F382.</summary>
    ClockArrowDown = 0xF382,
    /// <summary>Material glyph U+F381.</summary>
    ClockArrowUp = 0xF381,
    /// <summary>Material glyph U+F726.</summary>
    ClockLoader10 = 0xF726,
    /// <summary>Material glyph U+F725.</summary>
    ClockLoader20 = 0xF725,
    /// <summary>Material glyph U+F724.</summary>
    ClockLoader40 = 0xF724,
    /// <summary>Material glyph U+F723.</summary>
    ClockLoader60 = 0xF723,
    /// <summary>Material glyph U+F722.</summary>
    ClockLoader80 = 0xF722,
    /// <summary>Material glyph U+F721.</summary>
    ClockLoader90 = 0xF721,
    /// <summary>Material glyph U+F1CF.</summary>
    CloseFullscreen = 0xF1CF,
    /// <summary>Material glyph U+F508.</summary>
    CloseSmall = 0xF508,
    /// <summary>Material glyph U+E996.</summary>
    ClosedCaption = 0xE996,
    /// <summary>Material glyph U+F4AE.</summary>
    ClosedCaptionAdd = 0xF4AE,
    /// <summary>Material glyph U+F1DC.</summary>
    ClosedCaptionDisabled = 0xF1DC,
    /// <summary>Material glyph U+FFEAB.</summary>
    ClosedCaptionDisplay = 0xFFEAB,
    /// <summary>Material glyph U+F15C.</summary>
    Cloud = 0xF15C,
    /// <summary>Material glyph U+F3CC.</summary>
    CloudAlert = 0xF3CC,
    /// <summary>Material glyph U+E2BE.</summary>
    CloudCircle = 0xE2BE,
    /// <summary>Material glyph U+E2BF.</summary>
    CloudDone = 0xE2BF,
    /// <summary>Material glyph U+E2C0.</summary>
    CloudDownload = 0xE2C0,
    /// <summary>Material glyph U+F386.</summary>
    CloudLock = 0xF386,
    /// <summary>Material glyph U+E2C1.</summary>
    CloudOff = 0xE2C1,
    /// <summary>Material glyph U+EB5A.</summary>
    CloudSync = 0xEB5A,
    /// <summary>Material glyph U+E2C3.</summary>
    CloudUpload = 0xE2C3,
    /// <summary>Material glyph U+E810.</summary>
    CloudySnowing = 0xE810,
    /// <summary>Material glyph U+E7B0.</summary>
    Co2 = 0xE7B0,
    /// <summary>Material glyph U+EAF0.</summary>
    CoPresent = 0xEAF0,
    /// <summary>Material glyph U+E86F.</summary>
    Code = 0xE86F,
    /// <summary>Material glyph U+F84D.</summary>
    CodeBlocks = 0xF84D,
    /// <summary>Material glyph U+E4F3.</summary>
    CodeOff = 0xE4F3,
    /// <summary>Material glyph U+FFF8B.</summary>
    CodeXml = 0xFFF8B,
    /// <summary>Material glyph U+EFEF.</summary>
    Coffee = 0xEFEF,
    /// <summary>Material glyph U+EFF0.</summary>
    CoffeeMaker = 0xEFF0,
    /// <summary>Material glyph U+E09F.</summary>
    Cognition = 0xE09F,
    /// <summary>Material glyph U+F3B5.</summary>
    Cognition2 = 0xF3B5,
    /// <summary>Material glyph U+E944.</summary>
    CollapseAll = 0xE944,
    /// <summary>Material glyph U+F507.</summary>
    CollapseContent = 0xF507,
    /// <summary>Material glyph U+E3D3.</summary>
    Collections = 0xE3D3,
    /// <summary>Material glyph U+E431.</summary>
    CollectionsBookmark = 0xE431,
    /// <summary>Material glyph U+E40A.</summary>
    ColorLens = 0xE40A,
    /// <summary>Material glyph U+E3B8.</summary>
    Colorize = 0xE3B8,
    /// <summary>Material glyph U+E997.</summary>
    Colors = 0xE997,
    /// <summary>Material glyph U+F420.</summary>
    CombineColumns = 0xF420,
    /// <summary>Material glyph U+F4D6.</summary>
    ComedyMask = 0xF4D6,
    /// <summary>Material glyph U+F5DD.</summary>
    ComicBubble = 0xF5DD,
    /// <summary>Material glyph U+E24C.</summary>
    Comment = 0xE24C,
    /// <summary>Material glyph U+EA4E.</summary>
    CommentBank = 0xEA4E,
    /// <summary>Material glyph U+E7A2.</summary>
    CommentsDisabled = 0xE7A2,
    /// <summary>Material glyph U+EAF5.</summary>
    Commit = 0xEAF5,
    /// <summary>Material glyph U+E27C.</summary>
    Communication = 0xE27C,
    /// <summary>Material glyph U+EB16.</summary>
    Communities = 0xEB16,
    /// <summary>Material glyph U+E940.</summary>
    Commute = 0xE940,
    /// <summary>Material glyph U+E3B9.</summary>
    Compare = 0xE3B9,
    /// <summary>Material glyph U+E915.</summary>
    CompareArrows = 0xE915,
    /// <summary>Material glyph U+E57C.</summary>
    CompassCalibration = 0xE57C,
    /// <summary>Material glyph U+F1E7.</summary>
    ComponentExchange = 0xF1E7,
    /// <summary>Material glyph U+E761.</summary>
    Compost = 0xE761,
    /// <summary>Material glyph U+E94D.</summary>
    Compress = 0xE94D,
    /// <summary>Material glyph U+E31E.</summary>
    Computer = 0xE31E,
    /// <summary>Material glyph U+F2F7.</summary>
    ComputerArrowUp = 0xF2F7,
    /// <summary>Material glyph U+F2F6.</summary>
    ComputerCancel = 0xF2F6,
    /// <summary>Material glyph U+EEB4.</summary>
    ComputerSound = 0xEEB4,
    /// <summary>Material glyph U+F561.</summary>
    Concierge = 0xF561,
    /// <summary>Material glyph U+E0A0.</summary>
    Conditions = 0xE0A0,
    /// <summary>Material glyph U+E638.</summary>
    ConfirmationNumber = 0xE638,
    /// <summary>Material glyph U+E0A1.</summary>
    Congenital = 0xE0A1,
    /// <summary>Material glyph U+F223.</summary>
    ConnectWithoutContact = 0xF223,
    /// <summary>Material glyph U+E998.</summary>
    ConnectedTv = 0xE998,
    /// <summary>Material glyph U+E7C9.</summary>
    ConnectingAirports = 0xE7C9,
    /// <summary>Material glyph U+EA3C.</summary>
    Construction = 0xEA3C,
    /// <summary>Material glyph U+F8D1.</summary>
    ContactEmergency = 0xF8D1,
    /// <summary>Material glyph U+E0D0.</summary>
    ContactMail = 0xE0D0,
    /// <summary>Material glyph U+F22E.</summary>
    ContactPage = 0xF22E,
    /// <summary>Material glyph U+F0C0.</summary>
    ContactPhone = 0xF0C0,
    /// <summary>Material glyph U+E94C.</summary>
    ContactSupport = 0xE94C,
    /// <summary>Material glyph U+EA71.</summary>
    Contactless = 0xEA71,
    /// <summary>Material glyph U+F858.</summary>
    ContactlessOff = 0xF858,
    /// <summary>Material glyph U+E0BA.</summary>
    Contacts = 0xE0BA,
    /// <summary>Material glyph U+E999.</summary>
    ContactsProduct = 0xE999,
    /// <summary>Material glyph U+E14D.</summary>
    ContentCopy = 0xE14D,
    /// <summary>Material glyph U+E14E.</summary>
    ContentCut = 0xE14E,
    /// <summary>Material glyph U+E14F.</summary>
    ContentPaste = 0xE14F,
    /// <summary>Material glyph U+EA8E.</summary>
    ContentPasteGo = 0xEA8E,
    /// <summary>Material glyph U+E4F8.</summary>
    ContentPasteOff = 0xE4F8,
    /// <summary>Material glyph U+EA9B.</summary>
    ContentPasteSearch = 0xEA9B,
    /// <summary>Material glyph U+F486.</summary>
    ContextualToken = 0xF486,
    /// <summary>Material glyph U+F485.</summary>
    ContextualTokenAdd = 0xF485,
    /// <summary>Material glyph U+F5A0.</summary>
    Contract = 0xF5A0,
    /// <summary>Material glyph U+F5A2.</summary>
    ContractDelete = 0xF5A2,
    /// <summary>Material glyph U+F5A1.</summary>
    ContractEdit = 0xF5A1,
    /// <summary>Material glyph U+EB37.</summary>
    Contrast = 0xEB37,
    /// <summary>Material glyph U+F49F.</summary>
    ContrastCircle = 0xF49F,
    /// <summary>Material glyph U+EC72.</summary>
    ContrastRtlOff = 0xEC72,
    /// <summary>Material glyph U+F4A0.</summary>
    ContrastSquare = 0xF4A0,
    /// <summary>Material glyph U+E074.</summary>
    ControlCamera = 0xE074,
    /// <summary>Material glyph U+E3BB.</summary>
    ControlPointDuplicate = 0xE3BB,
    /// <summary>Material glyph U+E83D.</summary>
    ControllerGen = 0xE83D,
    /// <summary>Material glyph U+EF2F.</summary>
    Conversation = 0xEF2F,
    /// <summary>Material glyph U+F0C1.</summary>
    ConversionPath = 0xF0C1,
    /// <summary>Material glyph U+F7B4.</summary>
    ConversionPathOff = 0xF7B4,
    /// <summary>Material glyph U+F41F.</summary>
    ConvertToText = 0xF41F,
    /// <summary>Material glyph U+F867.</summary>
    ConveyorBelt = 0xF867,
    /// <summary>Material glyph U+EAAC.</summary>
    Cookie = 0xEAAC,
    /// <summary>Material glyph U+F79A.</summary>
    CookieOff = 0xF79A,
    /// <summary>Material glyph U+E2B6.</summary>
    Cooking = 0xE2B6,
    /// <summary>Material glyph U+E276.</summary>
    CoolToDry = 0xE276,
    /// <summary>Material glyph U+E2EC.</summary>
    CopyAll = 0xE2EC,
    /// <summary>Material glyph U+E90C.</summary>
    Copyright = 0xE90C,
    /// <summary>Material glyph U+F221.</summary>
    Coronavirus = 0xF221,
    /// <summary>Material glyph U+F1D0.</summary>
    CorporateFare = 0xF1D0,
    /// <summary>Material glyph U+E587.</summary>
    Cottage = 0xE587,
    /// <summary>Material glyph U+F785.</summary>
    Counter0 = 0xF785,
    /// <summary>Material glyph U+F784.</summary>
    Counter1 = 0xF784,
    /// <summary>Material glyph U+F783.</summary>
    Counter2 = 0xF783,
    /// <summary>Material glyph U+F782.</summary>
    Counter3 = 0xF782,
    /// <summary>Material glyph U+F781.</summary>
    Counter4 = 0xF781,
    /// <summary>Material glyph U+F780.</summary>
    Counter5 = 0xF780,
    /// <summary>Material glyph U+F77F.</summary>
    Counter6 = 0xF77F,
    /// <summary>Material glyph U+F77E.</summary>
    Counter7 = 0xF77E,
    /// <summary>Material glyph U+F77D.</summary>
    Counter8 = 0xF77D,
    /// <summary>Material glyph U+F77C.</summary>
    Counter9 = 0xF77C,
    /// <summary>Material glyph U+F1F7.</summary>
    Countertops = 0xF1F7,
    /// <summary>Material glyph U+F097.</summary>
    Create = 0xF097,
    /// <summary>Material glyph U+E2CC.</summary>
    CreateNewFolder = 0xE2CC,
    /// <summary>Material glyph U+E8A1.</summary>
    CreditCard = 0xE8A1,
    /// <summary>Material glyph U+F438.</summary>
    CreditCardClock = 0xF438,
    /// <summary>Material glyph U+F52D.</summary>
    CreditCardGear = 0xF52D,
    /// <summary>Material glyph U+F52C.</summary>
    CreditCardHeart = 0xF52C,
    /// <summary>Material glyph U+E4F4.</summary>
    CreditCardOff = 0xE4F4,
    /// <summary>Material glyph U+EFF1.</summary>
    CreditScore = 0xEFF1,
    /// <summary>Material glyph U+E588.</summary>
    Crib = 0xE588,
    /// <summary>Material glyph U+EBE9.</summary>
    CrisisAlert = 0xEBE9,
    /// <summary>Material glyph U+E3BE.</summary>
    Crop = 0xE3BE,
    /// <summary>Material glyph U+E3BC.</summary>
    Crop169 = 0xE3BC,
    /// <summary>Material glyph U+FFF0A.</summary>
    Crop219 = 0xFFF0A,
    /// <summary>Material glyph U+FFF0B.</summary>
    Crop23 = 0xFFF0B,
    /// <summary>Material glyph U+E3BD.</summary>
    Crop32 = 0xE3BD,
    /// <summary>Material glyph U+E3BF.</summary>
    Crop54 = 0xE3BF,
    /// <summary>Material glyph U+E3C0.</summary>
    Crop75 = 0xE3C0,
    /// <summary>Material glyph U+F549.</summary>
    Crop916 = 0xF549,
    /// <summary>Material glyph U+E3C6.</summary>
    CropDin = 0xE3C6,
    /// <summary>Material glyph U+E3C2.</summary>
    CropFree = 0xE3C2,
    /// <summary>Material glyph U+E3C3.</summary>
    CropLandscape = 0xE3C3,
    /// <summary>Material glyph U+E3F4.</summary>
    CropOriginal = 0xE3F4,
    /// <summary>Material glyph U+E3C5.</summary>
    CropPortrait = 0xE3C5,
    /// <summary>Material glyph U+E437.</summary>
    CropRotate = 0xE437,
    /// <summary>Material glyph U+F5E5.</summary>
    Crossword = 0xF5E5,
    /// <summary>Material glyph U+EB18.</summary>
    Crowdsource = 0xEB18,
    /// <summary>Material glyph U+ECB3.</summary>
    Crown = 0xECB3,
    /// <summary>Material glyph U+E799.</summary>
    CrueltyFree = 0xE799,
    /// <summary>Material glyph U+EB93.</summary>
    Css = 0xEB93,
    /// <summary>Material glyph U+E6CF.</summary>
    Csv = 0xE6CF,
    /// <summary>Material glyph U+EBC5.</summary>
    CurrencyBitcoin = 0xEBC5,
    /// <summary>Material glyph U+EB70.</summary>
    CurrencyExchange = 0xEB70,
    /// <summary>Material glyph U+EAFA.</summary>
    CurrencyFranc = 0xEAFA,
    /// <summary>Material glyph U+EAEF.</summary>
    CurrencyLira = 0xEAEF,
    /// <summary>Material glyph U+EAF1.</summary>
    CurrencyPound = 0xEAF1,
    /// <summary>Material glyph U+EAEC.</summary>
    CurrencyRuble = 0xEAEC,
    /// <summary>Material glyph U+EAF7.</summary>
    CurrencyRupee = 0xEAF7,
    /// <summary>Material glyph U+F460.</summary>
    CurrencyRupeeCircle = 0xF460,
    /// <summary>Material glyph U+EAFB.</summary>
    CurrencyYen = 0xEAFB,
    /// <summary>Material glyph U+EAF9.</summary>
    CurrencyYuan = 0xEAF9,
    /// <summary>Material glyph U+EC1E.</summary>
    Curtains = 0xEC1E,
    /// <summary>Material glyph U+EC1D.</summary>
    CurtainsClosed = 0xEC1D,
    /// <summary>Material glyph U+E732.</summary>
    CustomTypography = 0xE732,
    /// <summary>Material glyph U+F08B.</summary>
    Cut = 0xF08B,
    /// <summary>Material glyph U+F854.</summary>
    Cycle = 0xF854,
    /// <summary>Material glyph U+EBD5.</summary>
    Cyclone = 0xEBD5,
    /// <summary>Material glyph U+E99A.</summary>
    Dangerous = 0xE99A,
    /// <summary>Material glyph U+E51C.</summary>
    DarkMode = 0xE51C,
    /// <summary>Material glyph U+E871.</summary>
    Dashboard = 0xE871,
    /// <summary>Material glyph U+F3EA.</summary>
    Dashboard2 = 0xF3EA,
    /// <summary>Material glyph U+FFEE9.</summary>
    Dashboard2Add = 0xFFEE9,
    /// <summary>Material glyph U+FFFD7.</summary>
    Dashboard2Edit = 0xFFFD7,
    /// <summary>Material glyph U+FFFD6.</summary>
    Dashboard2Gear = 0xFFFD6,
    /// <summary>Material glyph U+E99B.</summary>
    DashboardCustomize = 0xE99B,
    /// <summary>Material glyph U+F7F6.</summary>
    DataAlert = 0xF7F6,
    /// <summary>Material glyph U+EAD1.</summary>
    DataArray = 0xEAD1,
    /// <summary>Material glyph U+F7F2.</summary>
    DataCheck = 0xF7F2,
    /// <summary>Material glyph U+E76F.</summary>
    DataExploration = 0xE76F,
    /// <summary>Material glyph U+F7F5.</summary>
    DataInfoAlert = 0xF7F5,
    /// <summary>Material glyph U+E2DC.</summary>
    DataLossPrevention = 0xE2DC,
    /// <summary>Material glyph U+EAD3.</summary>
    DataObject = 0xEAD3,
    /// <summary>Material glyph U+EFF2.</summary>
    DataSaverOff = 0xEFF2,
    /// <summary>Material glyph U+EFF3.</summary>
    DataSaverOn = 0xEFF3,
    /// <summary>Material glyph U+E99C.</summary>
    DataTable = 0xE99C,
    /// <summary>Material glyph U+EB9F.</summary>
    DataThresholding = 0xEB9F,
    /// <summary>Material glyph U+F20E.</summary>
    Database = 0xF20E,
    /// <summary>Material glyph U+F414.</summary>
    DatabaseOff = 0xF414,
    /// <summary>Material glyph U+F38E.</summary>
    DatabaseSearch = 0xF38E,
    /// <summary>Material glyph U+F3DC.</summary>
    DatabaseUpload = 0xF3DC,
    /// <summary>Material glyph U+F8EE.</summary>
    Dataset = 0xF8EE,
    /// <summary>Material glyph U+F8EF.</summary>
    DatasetLinked = 0xF8EF,
    /// <summary>Material glyph U+E916.</summary>
    DateRange = 0xE916,
    /// <summary>Material glyph U+EB77.</summary>
    Deblur = 0xEB77,
    /// <summary>Material glyph U+E0A5.</summary>
    Deceased = 0xE0A5,
    /// <summary>Material glyph U+F82D.</summary>
    DecimalDecrease = 0xF82D,
    /// <summary>Material glyph U+F82C.</summary>
    DecimalIncrease = 0xF82C,
    /// <summary>Material glyph U+EA42.</summary>
    Deck = 0xEA42,
    /// <summary>Material glyph U+E3C7.</summary>
    Dehaze = 0xE3C7,
    /// <summary>Material glyph U+E92E.</summary>
    Delete = 0xE92E,
    /// <summary>Material glyph U+E92B.</summary>
    DeleteForever = 0xE92B,
    /// <summary>Material glyph U+F518.</summary>
    DeleteHistory = 0xF518,
    /// <summary>Material glyph U+E16C.</summary>
    DeleteSweep = 0xE16C,
    /// <summary>Material glyph U+EB28.</summary>
    DeliveryDining = 0xEB28,
    /// <summary>Material glyph U+F3A2.</summary>
    DeliveryTruckBolt = 0xF3A2,
    /// <summary>Material glyph U+F3A1.</summary>
    DeliveryTruckSpeed = 0xF3A1,
    /// <summary>Material glyph U+E489.</summary>
    Demography = 0xE489,
    /// <summary>Material glyph U+EBA9.</summary>
    DensityLarge = 0xEBA9,
    /// <summary>Material glyph U+EB9E.</summary>
    DensityMedium = 0xEB9E,
    /// <summary>Material glyph U+EBA8.</summary>
    DensitySmall = 0xEBA8,
    /// <summary>Material glyph U+E0A6.</summary>
    Dentistry = 0xE0A6,
    /// <summary>Material glyph U+E576.</summary>
    DepartureBoard = 0xE576,
    /// <summary>Material glyph U+F720.</summary>
    DeployedCode = 0xF720,
    /// <summary>Material glyph U+F51B.</summary>
    DeployedCodeAccount = 0xF51B,
    /// <summary>Material glyph U+F5F2.</summary>
    DeployedCodeAlert = 0xF5F2,
    /// <summary>Material glyph U+F5F3.</summary>
    DeployedCodeHistory = 0xF5F3,
    /// <summary>Material glyph U+F5F4.</summary>
    DeployedCodeUpdate = 0xF5F4,
    /// <summary>Material glyph U+E0A7.</summary>
    Dermatology = 0xE0A7,
    /// <summary>Material glyph U+E873.</summary>
    Description = 0xE873,
    /// <summary>Material glyph U+EBB6.</summary>
    Deselect = 0xEBB6,
    /// <summary>Material glyph U+F10A.</summary>
    DesignServices = 0xF10A,
    /// <summary>Material glyph U+F8F4.</summary>
    Desk = 0xF8F4,
    /// <summary>Material glyph U+F7FA.</summary>
    Deskphone = 0xF7FA,
    /// <summary>Material glyph U+E99D.</summary>
    DesktopAccessDisabled = 0xE99D,
    /// <summary>Material glyph U+F3DB.</summary>
    DesktopCloud = 0xF3DB,
    /// <summary>Material glyph U+F3BE.</summary>
    DesktopCloudStack = 0xF3BE,
    /// <summary>Material glyph U+F45E.</summary>
    DesktopLandscape = 0xF45E,
    /// <summary>Material glyph U+F439.</summary>
    DesktopLandscapeAdd = 0xF439,
    /// <summary>Material glyph U+E30B.</summary>
    DesktopMac = 0xE30B,
    /// <summary>Material glyph U+F45D.</summary>
    DesktopPortrait = 0xF45D,
    /// <summary>Material glyph U+E30C.</summary>
    DesktopWindows = 0xE30C,
    /// <summary>Material glyph U+F585.</summary>
    Destruction = 0xF585,
    /// <summary>Material glyph U+E3C8.</summary>
    Details = 0xE3C8,
    /// <summary>Material glyph U+E29F.</summary>
    DetectionAndZone = 0xE29F,
    /// <summary>Material glyph U+EEBF.</summary>
    DetectionAndZoneOff = 0xEEBF,
    /// <summary>Material glyph U+E282.</summary>
    Detector = 0xE282,
    /// <summary>Material glyph U+E1F7.</summary>
    DetectorAlarm = 0xE1F7,
    /// <summary>Material glyph U+E204.</summary>
    DetectorBattery = 0xE204,
    /// <summary>Material glyph U+E2AF.</summary>
    DetectorCo = 0xE2AF,
    /// <summary>Material glyph U+E223.</summary>
    DetectorOffline = 0xE223,
    /// <summary>Material glyph U+E285.</summary>
    DetectorSmoke = 0xE285,
    /// <summary>Material glyph U+E1E8.</summary>
    DetectorStatus = 0xE1E8,
    /// <summary>Material glyph U+E30D.</summary>
    DeveloperBoard = 0xE30D,
    /// <summary>Material glyph U+E4FF.</summary>
    DeveloperBoardOff = 0xE4FF,
    /// <summary>Material glyph U+E99E.</summary>
    DeveloperGuide = 0xE99E,
    /// <summary>Material glyph U+F2E2.</summary>
    DeveloperMode = 0xF2E2,
    /// <summary>Material glyph U+E874.</summary>
    DeveloperModeTv = 0xE874,
    /// <summary>Material glyph U+F2F5.</summary>
    DeviceBand = 0xF2F5,
    /// <summary>Material glyph U+E335.</summary>
    DeviceHub = 0xE335,
    /// <summary>Material glyph U+E8B3.</summary>
    DeviceReset = 0xE8B3,
    /// <summary>Material glyph U+FFEB8.</summary>
    DeviceSwooshStar = 0xFFEB8,
    /// <summary>Material glyph U+E1FF.</summary>
    DeviceThermostat = 0xE1FF,
    /// <summary>Material glyph U+F2E1.</summary>
    DeviceUnknown = 0xF2E1,
    /// <summary>Material glyph U+E326.</summary>
    Devices = 0xE326,
    /// <summary>Material glyph U+EBDE.</summary>
    DevicesFold = 0xEBDE,
    /// <summary>Material glyph U+F406.</summary>
    DevicesFold2 = 0xF406,
    /// <summary>Material glyph U+F7A5.</summary>
    DevicesOff = 0xF7A5,
    /// <summary>Material glyph U+E337.</summary>
    DevicesOther = 0xE337,
    /// <summary>Material glyph U+F6AB.</summary>
    DevicesWearables = 0xF6AB,
    /// <summary>Material glyph U+F879.</summary>
    DewPoint = 0xF879,
    /// <summary>Material glyph U+E0A8.</summary>
    Diagnosis = 0xE0A8,
    /// <summary>Material glyph U+F41E.</summary>
    DiagonalLine = 0xF41E,
    /// <summary>Material glyph U+E0BB.</summary>
    DialerSip = 0xE0BB,
    /// <summary>Material glyph U+E99F.</summary>
    Dialogs = 0xE99F,
    /// <summary>Material glyph U+E0BC.</summary>
    Dialpad = 0xE0BC,
    /// <summary>Material glyph U+EAD5.</summary>
    Diamond = 0xEAD5,
    /// <summary>Material glyph U+F2B2.</summary>
    DiamondShine = 0xF2B2,
    /// <summary>Material glyph U+F539.</summary>
    Dictionary = 0xF539,
    /// <summary>Material glyph U+EB7D.</summary>
    Difference = 0xEB7D,
    /// <summary>Material glyph U+F1DE.</summary>
    DigitalOutOfHome = 0xF1DE,
    /// <summary>Material glyph U+EF86.</summary>
    DigitalWellbeing = 0xEF86,
    /// <summary>Material glyph U+F29C.</summary>
    DineHeart = 0xF29C,
    /// <summary>Material glyph U+F295.</summary>
    DineIn = 0xF295,
    /// <summary>Material glyph U+F29B.</summary>
    DineLamp = 0xF29B,
    /// <summary>Material glyph U+EFF4.</summary>
    Dining = 0xEFF4,
    /// <summary>Material glyph U+EA57.</summary>
    DinnerDining = 0xEA57,
    /// <summary>Material glyph U+E52E.</summary>
    Directions = 0xE52E,
    /// <summary>Material glyph U+F880.</summary>
    DirectionsAlt = 0xF880,
    /// <summary>Material glyph U+F881.</summary>
    DirectionsAltOff = 0xF881,
    /// <summary>Material glyph U+E52F.</summary>
    DirectionsBike = 0xE52F,
    /// <summary>Material glyph U+EFF5.</summary>
    DirectionsBoat = 0xEFF5,
    /// <summary>Material glyph U+EFF6.</summary>
    DirectionsBus = 0xEFF6,
    /// <summary>Material glyph U+EFF7.</summary>
    DirectionsCar = 0xEFF7,
    /// <summary>Material glyph U+F10F.</summary>
    DirectionsOff = 0xF10F,
    /// <summary>Material glyph U+EFF8.</summary>
    DirectionsRailway = 0xEFF8,
    /// <summary>Material glyph U+F462.</summary>
    DirectionsRailway2 = 0xF462,
    /// <summary>Material glyph U+E566.</summary>
    DirectionsRun = 0xE566,
    /// <summary>Material glyph U+EFFA.</summary>
    DirectionsSubway = 0xEFFA,
    /// <summary>Material glyph U+E536.</summary>
    DirectionsWalk = 0xE536,
    /// <summary>Material glyph U+E394.</summary>
    DirectorySync = 0xE394,
    /// <summary>Material glyph U+EF4B.</summary>
    DirtyLens = 0xEF4B,
    /// <summary>Material glyph U+F230.</summary>
    DisabledByDefault = 0xF230,
    /// <summary>Material glyph U+E76E.</summary>
    DisabledVisible = 0xE76E,
    /// <summary>Material glyph U+E610.</summary>
    DiscFull = 0xE610,
    /// <summary>Material glyph U+E018.</summary>
    DiscoverTune = 0xE018,
    /// <summary>Material glyph U+E9A0.</summary>
    Dishwasher = 0xE9A0,
    /// <summary>Material glyph U+E832.</summary>
    DishwasherGen = 0xE832,
    /// <summary>Material glyph U+FFED2.</summary>
    DisplayAdd = 0xFFED2,
    /// <summary>Material glyph U+F7E7.</summary>
    DisplayExternalInput = 0xF7E7,
    /// <summary>Material glyph U+FFEAA.</summary>
    DisplayGroup = 0xFFEAA,
    /// <summary>Material glyph U+EB97.</summary>
    DisplaySettings = 0xEB97,
    /// <summary>Material glyph U+F6EA.</summary>
    Distance = 0xF6EA,
    /// <summary>Material glyph U+F8D7.</summary>
    Diversity1 = 0xF8D7,
    /// <summary>Material glyph U+F8D8.</summary>
    Diversity2 = 0xF8D8,
    /// <summary>Material glyph U+F8D9.</summary>
    Diversity3 = 0xF8D9,
    /// <summary>Material glyph U+F857.</summary>
    Diversity4 = 0xF857,
    /// <summary>Material glyph U+E875.</summary>
    Dns = 0xE875,
    /// <summary>Material glyph U+F08D.</summary>
    DoDisturbAlt = 0xF08D,
    /// <summary>Material glyph U+F08E.</summary>
    DoDisturbOff = 0xF08E,
    /// <summary>Material glyph U+F08F.</summary>
    DoDisturbOn = 0xF08F,
    /// <summary>Material glyph U+EFFB.</summary>
    DoNotDisturbOnTotalSilence = 0xEFFB,
    /// <summary>Material glyph U+F19F.</summary>
    DoNotStep = 0xF19F,
    /// <summary>Material glyph U+F1B0.</summary>
    DoNotTouch = 0xF1B0,
    /// <summary>Material glyph U+F2E0.</summary>
    Dock = 0xF2E0,
    /// <summary>Material glyph U+F7E6.</summary>
    DockToBottom = 0xF7E6,
    /// <summary>Material glyph U+F7E5.</summary>
    DockToLeft = 0xF7E5,
    /// <summary>Material glyph U+F7E4.</summary>
    DockToRight = 0xF7E4,
    /// <summary>Material glyph U+EA7D.</summary>
    Docs = 0xEA7D,
    /// <summary>Material glyph U+F0C2.</summary>
    DocsAddOn = 0xF0C2,
    /// <summary>Material glyph U+F0C3.</summary>
    DocsAppsScript = 0xF0C3,
    /// <summary>Material glyph U+E5FA.</summary>
    DocumentScanner = 0xE5FA,
    /// <summary>Material glyph U+F385.</summary>
    DocumentSearch = 0xF385,
    /// <summary>Material glyph U+FFEA6.</summary>
    DocumentShare = 0xFFEA6,
    /// <summary>Material glyph U+FFE93.</summary>
    DocumentShareStack = 0xFFE93,
    /// <summary>Material glyph U+EB62.</summary>
    DomainAdd = 0xEB62,
    /// <summary>Material glyph U+E0EF.</summary>
    DomainDisabled = 0xE0EF,
    /// <summary>Material glyph U+FFEC6.</summary>
    DomainDisabledCheck = 0xFFEC6,
    /// <summary>Material glyph U+EF4C.</summary>
    DomainVerification = 0xEF4C,
    /// <summary>Material glyph U+F7B0.</summary>
    DomainVerificationOff = 0xF7B0,
    /// <summary>Material glyph U+F5E4.</summary>
    DominoMask = 0xF5E4,
    /// <summary>Material glyph U+E876.</summary>
    Done = 0xE876,
    /// <summary>Material glyph U+E877.</summary>
    DoneAll = 0xE877,
    /// <summary>Material glyph U+E92F.</summary>
    DoneOutline = 0xE92F,
    /// <summary>Material glyph U+E917.</summary>
    DonutLarge = 0xE917,
    /// <summary>Material glyph U+E918.</summary>
    DonutSmall = 0xE918,
    /// <summary>Material glyph U+EFFC.</summary>
    DoorBack = 0xEFFC,
    /// <summary>Material glyph U+EFFD.</summary>
    DoorFront = 0xEFFD,
    /// <summary>Material glyph U+E77C.</summary>
    DoorOpen = 0xE77C,
    /// <summary>Material glyph U+E28A.</summary>
    DoorSensor = 0xE28A,
    /// <summary>Material glyph U+EFFE.</summary>
    DoorSliding = 0xEFFE,
    /// <summary>Material glyph U+EFFF.</summary>
    Doorbell = 0xEFFF,
    /// <summary>Material glyph U+E1E7.</summary>
    Doorbell3P = 0xE1E7,
    /// <summary>Material glyph U+E1F3.</summary>
    DoorbellChime = 0xE1F3,
    /// <summary>Material glyph U+EA50.</summary>
    DoubleArrow = 0xEA50,
    /// <summary>Material glyph U+E509.</summary>
    DownhillSkiing = 0xE509,
    /// <summary>Material glyph U+F090.</summary>
    Download = 0xF090,
    /// <summary>Material glyph U+F523.</summary>
    Download2 = 0xF523,
    /// <summary>Material glyph U+F091.</summary>
    DownloadDone = 0xF091,
    /// <summary>Material glyph U+F000.</summary>
    DownloadForOffline = 0xF000,
    /// <summary>Material glyph U+F001.</summary>
    Downloading = 0xF001,
    /// <summary>Material glyph U+E66D.</summary>
    Draft = 0xE66D,
    /// <summary>Material glyph U+E7B3.</summary>
    DraftOrders = 0xE7B3,
    /// <summary>Material glyph U+E151.</summary>
    Drafts = 0xE151,
    /// <summary>Material glyph U+F71F.</summary>
    DragClick = 0xF71F,
    /// <summary>Material glyph U+E25D.</summary>
    DragHandle = 0xE25D,
    /// <summary>Material glyph U+E945.</summary>
    DragIndicator = 0xE945,
    /// <summary>Material glyph U+F71E.</summary>
    DragPan = 0xF71E,
    /// <summary>Material glyph U+E746.</summary>
    Draw = 0xE746,
    /// <summary>Material glyph U+F7F8.</summary>
    DrawAbstract = 0xF7F8,
    /// <summary>Material glyph U+F7F7.</summary>
    DrawCollage = 0xF7F7,
    /// <summary>Material glyph U+EB00.</summary>
    DrawingRecognition = 0xEB00,
    /// <summary>Material glyph U+E210.</summary>
    Dresser = 0xE210,
    /// <summary>Material glyph U+F41D.</summary>
    DriveExport = 0xF41D,
    /// <summary>Material glyph U+E9A1.</summary>
    DriveFileMove = 0xE9A1,
    /// <summary>Material glyph U+E676.</summary>
    DriveFileRename = 0xE676,
    /// <summary>Material glyph U+E9A2.</summary>
    DriveFileRenameOutline = 0xE9A2,
    /// <summary>Material glyph U+E9A3.</summary>
    DriveFolderUpload = 0xE9A3,
    /// <summary>Material glyph U+F25A.</summary>
    Drone = 0xF25A,
    /// <summary>Material glyph U+F259.</summary>
    Drone2 = 0xF259,
    /// <summary>Material glyph U+E9A4.</summary>
    Dropdown = 0xE9A4,
    /// <summary>Material glyph U+FFEF0.</summary>
    DropdownMenu = 0xFFEF0,
    /// <summary>Material glyph U+F351.</summary>
    DropperEye = 0xF351,
    /// <summary>Material glyph U+F1B3.</summary>
    Dry = 0xF1B3,
    /// <summary>Material glyph U+EA58.</summary>
    DryCleaning = 0xEA58,
    /// <summary>Material glyph U+F6CF.</summary>
    DualScreen = 0xF6CF,
    /// <summary>Material glyph U+E9A5.</summary>
    Duo = 0xE9A5,
    /// <summary>Material glyph U+E1B2.</summary>
    Dvr = 0xE1B2,
    /// <summary>Material glyph U+EA14.</summary>
    DynamicFeed = 0xEA14,
    /// <summary>Material glyph U+F1BF.</summary>
    DynamicForm = 0xF1BF,
    /// <summary>Material glyph U+F11A.</summary>
    E911Avatar = 0xF11A,
    /// <summary>Material glyph U+F119.</summary>
    E911Emergency = 0xF119,
    /// <summary>Material glyph U+F002.</summary>
    EMobiledata = 0xF002,
    /// <summary>Material glyph U+F7E3.</summary>
    EMobiledataBadge = 0xF7E3,
    /// <summary>Material glyph U+F356.</summary>
    EarSound = 0xF356,
    /// <summary>Material glyph U+F327.</summary>
    EarbudCase = 0xF327,
    /// <summary>Material glyph U+F326.</summary>
    EarbudLeft = 0xF326,
    /// <summary>Material glyph U+F325.</summary>
    EarbudRight = 0xF325,
    /// <summary>Material glyph U+F003.</summary>
    Earbuds = 0xF003,
    /// <summary>Material glyph U+F324.</summary>
    Earbuds2 = 0xF324,
    /// <summary>Material glyph U+F004.</summary>
    EarbudsBattery = 0xF004,
    /// <summary>Material glyph U+E2BA.</summary>
    EarlyOn = 0xE2BA,
    /// <summary>Material glyph U+F64F.</summary>
    Earthquake = 0xF64F,
    /// <summary>Material glyph U+F1DF.</summary>
    East = 0xF1DF,
    /// <summary>Material glyph U+F80F.</summary>
    Ecg = 0xF80F,
    /// <summary>Material glyph U+F6E9.</summary>
    EcgHeart = 0xF6E9,
    /// <summary>Material glyph U+EA35.</summary>
    Eco = 0xEA35,
    /// <summary>Material glyph U+F6E8.</summary>
    Eda = 0xF6E8,
    /// <summary>Material glyph U+F2EF.</summary>
    EdgesensorHigh = 0xF2EF,
    /// <summary>Material glyph U+F2EE.</summary>
    EdgesensorLow = 0xF2EE,
    /// <summary>Material glyph U+F380.</summary>
    EditArrowDown = 0xF380,
    /// <summary>Material glyph U+F37F.</summary>
    EditArrowUp = 0xF37F,
    /// <summary>Material glyph U+E578.</summary>
    EditAttributes = 0xE578,
    /// <summary>Material glyph U+F42D.</summary>
    EditAudio = 0xF42D,
    /// <summary>Material glyph U+E742.</summary>
    EditCalendar = 0xE742,
    /// <summary>Material glyph U+F88C.</summary>
    EditDocument = 0xF88C,
    /// <summary>Material glyph U+FFEA5.</summary>
    EditLine = 0xFFEA5,
    /// <summary>Material glyph U+E568.</summary>
    EditLocation = 0xE568,
    /// <summary>Material glyph U+E1C5.</summary>
    EditLocationAlt = 0xE1C5,
    /// <summary>Material glyph U+E745.</summary>
    EditNote = 0xE745,
    /// <summary>Material glyph U+E525.</summary>
    EditNotifications = 0xE525,
    /// <summary>Material glyph U+E950.</summary>
    EditOff = 0xE950,
    /// <summary>Material glyph U+EF4D.</summary>
    EditRoad = 0xEF4D,
    /// <summary>Material glyph U+F88D.</summary>
    EditSquare = 0xF88D,
    /// <summary>Material glyph U+F528.</summary>
    EditorChoice = 0xF528,
    /// <summary>Material glyph U+EACC.</summary>
    Egg = 0xEACC,
    /// <summary>Material glyph U+EAC8.</summary>
    EggAlt = 0xEAC8,
    /// <summary>Material glyph U+E8FB.</summary>
    Eject = 0xE8FB,
    /// <summary>Material glyph U+F21A.</summary>
    Elderly = 0xF21A,
    /// <summary>Material glyph U+EB69.</summary>
    ElderlyWoman = 0xEB69,
    /// <summary>Material glyph U+EB1B.</summary>
    ElectricBike = 0xEB1B,
    /// <summary>Material glyph U+EC1C.</summary>
    ElectricBolt = 0xEC1C,
    /// <summary>Material glyph U+EB1C.</summary>
    ElectricCar = 0xEB1C,
    /// <summary>Material glyph U+EC1B.</summary>
    ElectricMeter = 0xEC1B,
    /// <summary>Material glyph U+EB1D.</summary>
    ElectricMoped = 0xEB1D,
    /// <summary>Material glyph U+EB1E.</summary>
    ElectricRickshaw = 0xEB1E,
    /// <summary>Material glyph U+EB1F.</summary>
    ElectricScooter = 0xEB1F,
    /// <summary>Material glyph U+F102.</summary>
    ElectricalServices = 0xF102,
    /// <summary>Material glyph U+F6E7.</summary>
    Elevation = 0xF6E7,
    /// <summary>Material glyph U+F1A0.</summary>
    Elevator = 0xF1A0,
    /// <summary>Material glyph U+E159.</summary>
    Email = 0xE159,
    /// <summary>Material glyph U+E1EB.</summary>
    Emergency = 0xE1EB,
    /// <summary>Material glyph U+F15D.</summary>
    EmergencyHeat = 0xF15D,
    /// <summary>Material glyph U+F4E5.</summary>
    EmergencyHeat2 = 0xF4E5,
    /// <summary>Material glyph U+E82A.</summary>
    EmergencyHome = 0xE82A,
    /// <summary>Material glyph U+EBF4.</summary>
    EmergencyRecording = 0xEBF4,
    /// <summary>Material glyph U+EBF6.</summary>
    EmergencyShare = 0xEBF6,
    /// <summary>Material glyph U+F59E.</summary>
    EmergencyShareOff = 0xF59E,
    /// <summary>Material glyph U+EA22.</summary>
    EmojiEmotions = 0xEA22,
    /// <summary>Material glyph U+EA23.</summary>
    EmojiEvents = 0xEA23,
    /// <summary>Material glyph U+EA1B.</summary>
    EmojiFoodBeverage = 0xEA1B,
    /// <summary>Material glyph U+F4CD.</summary>
    EmojiLanguage = 0xF4CD,
    /// <summary>Material glyph U+EA1C.</summary>
    EmojiNature = 0xEA1C,
    /// <summary>Material glyph U+EA24.</summary>
    EmojiObjects = 0xEA24,
    /// <summary>Material glyph U+EA1D.</summary>
    EmojiPeople = 0xEA1D,
    /// <summary>Material glyph U+EA1E.</summary>
    EmojiSymbols = 0xEA1E,
    /// <summary>Material glyph U+EA1F.</summary>
    EmojiTransportation = 0xEA1F,
    /// <summary>Material glyph U+E5F3.</summary>
    Emoticon = 0xE5F3,
    /// <summary>Material glyph U+F844.</summary>
    EmptyDashboard = 0xF844,
    /// <summary>Material glyph U+F188.</summary>
    Enable = 0xF188,
    /// <summary>Material glyph U+E593.</summary>
    Encrypted = 0xE593,
    /// <summary>Material glyph U+F429.</summary>
    EncryptedAdd = 0xF429,
    /// <summary>Material glyph U+F42A.</summary>
    EncryptedAddCircle = 0xF42A,
    /// <summary>Material glyph U+F428.</summary>
    EncryptedMinusCircle = 0xF428,
    /// <summary>Material glyph U+F427.</summary>
    EncryptedOff = 0xF427,
    /// <summary>Material glyph U+E0A9.</summary>
    Endocrinology = 0xE0A9,
    /// <summary>Material glyph U+E9A6.</summary>
    Energy = 0xE9A6,
    /// <summary>Material glyph U+F15F.</summary>
    EnergyProgramSaving = 0xF15F,
    /// <summary>Material glyph U+F161.</summary>
    EnergyProgramTimeUsed = 0xF161,
    /// <summary>Material glyph U+EC1A.</summary>
    EnergySavingsLeaf = 0xEC1A,
    /// <summary>Material glyph U+EA3D.</summary>
    Engineering = 0xEA3D,
    /// <summary>Material glyph U+E63F.</summary>
    EnhancedEncryption = 0xE63F,
    /// <summary>Material glyph U+E0AA.</summary>
    Ent = 0xE0AA,
    /// <summary>Material glyph U+E70E.</summary>
    Enterprise = 0xE70E,
    /// <summary>Material glyph U+EB4D.</summary>
    EnterpriseOff = 0xEB4D,
    /// <summary>Material glyph U+F77B.</summary>
    Equal = 0xF77B,
    /// <summary>Material glyph U+E01D.</summary>
    Equalizer = 0xE01D,
    /// <summary>Material glyph U+F3FC.</summary>
    EraserSize1 = 0xF3FC,
    /// <summary>Material glyph U+F3FB.</summary>
    EraserSize2 = 0xF3FB,
    /// <summary>Material glyph U+F3FA.</summary>
    EraserSize3 = 0xF3FA,
    /// <summary>Material glyph U+F3F9.</summary>
    EraserSize4 = 0xF3F9,
    /// <summary>Material glyph U+F3F8.</summary>
    EraserSize5 = 0xF3F8,
    /// <summary>Material glyph U+F8B6.</summary>
    Error = 0xF8B6,
    /// <summary>Material glyph U+E49B.</summary>
    ErrorMed = 0xE49B,
    /// <summary>Material glyph U+F1A1.</summary>
    Escalator = 0xF1A1,
    /// <summary>Material glyph U+F1AC.</summary>
    EscalatorWarning = 0xF1AC,
    /// <summary>Material glyph U+EA15.</summary>
    Euro = 0xEA15,
    /// <summary>Material glyph U+E926.</summary>
    EuroSymbol = 0xE926,
    /// <summary>Material glyph U+E56D.</summary>
    EvCharger = 0xE56D,
    /// <summary>Material glyph U+F7E2.</summary>
    EvMobiledataBadge = 0xF7E2,
    /// <summary>Material glyph U+EF8F.</summary>
    EvShadow = 0xEF8F,
    /// <summary>Material glyph U+F580.</summary>
    EvShadowAdd = 0xF580,
    /// <summary>Material glyph U+F57F.</summary>
    EvShadowMinus = 0xF57F,
    /// <summary>Material glyph U+E878.</summary>
    Event = 0xE878,
    /// <summary>Material glyph U+E614.</summary>
    EventAvailable = 0xE614,
    /// <summary>Material glyph U+E615.</summary>
    EventBusy = 0xE615,
    /// <summary>Material glyph U+F683.</summary>
    EventList = 0xF683,
    /// <summary>Material glyph U+E616.</summary>
    EventNote = 0xE616,
    /// <summary>Material glyph U+EB7B.</summary>
    EventRepeat = 0xEB7B,
    /// <summary>Material glyph U+E903.</summary>
    EventSeat = 0xE903,
    /// <summary>Material glyph U+F238.</summary>
    EventUpcoming = 0xF238,
    /// <summary>Material glyph U+F22F.</summary>
    Exclamation = 0xF22F,
    /// <summary>Material glyph U+F6E6.</summary>
    Exercise = 0xF6E6,
    /// <summary>Material glyph U+E879.</summary>
    ExitToApp = 0xE879,
    /// <summary>Material glyph U+E94F.</summary>
    Expand = 0xE94F,
    /// <summary>Material glyph U+E946.</summary>
    ExpandAll = 0xE946,
    /// <summary>Material glyph U+E7CD.</summary>
    ExpandCircleDown = 0xE7CD,
    /// <summary>Material glyph U+F591.</summary>
    ExpandCircleRight = 0xF591,
    /// <summary>Material glyph U+F5D2.</summary>
    ExpandCircleUp = 0xF5D2,
    /// <summary>Material glyph U+F830.</summary>
    ExpandContent = 0xF830,
    /// <summary>Material glyph U+E5CE.</summary>
    ExpandLess = 0xE5CE,
    /// <summary>Material glyph U+E5CF.</summary>
    ExpandMore = 0xE5CF,
    /// <summary>Material glyph U+EF90.</summary>
    ExpansionPanels = 0xEF90,
    /// <summary>Material glyph U+E686.</summary>
    Experiment = 0xE686,
    /// <summary>Material glyph U+E01E.</summary>
    Explicit = 0xE01E,
    /// <summary>Material glyph U+E87A.</summary>
    Explore = 0xE87A,
    /// <summary>Material glyph U+E538.</summary>
    ExploreNearby = 0xE538,
    /// <summary>Material glyph U+E9A8.</summary>
    ExploreOff = 0xE9A8,
    /// <summary>Material glyph U+F685.</summary>
    Explosion = 0xF685,
    /// <summary>Material glyph U+E0AC.</summary>
    ExportNotes = 0xE0AC,
    /// <summary>Material glyph U+E3F6.</summary>
    Exposure = 0xE3F6,
    /// <summary>Material glyph U+E3CB.</summary>
    ExposureNeg1 = 0xE3CB,
    /// <summary>Material glyph U+E3CC.</summary>
    ExposureNeg2 = 0xE3CC,
    /// <summary>Material glyph U+E800.</summary>
    ExposurePlus1 = 0xE800,
    /// <summary>Material glyph U+E3CE.</summary>
    ExposurePlus2 = 0xE3CE,
    /// <summary>Material glyph U+E3CF.</summary>
    ExposureZero = 0xE3CF,
    /// <summary>Material glyph U+E87B.</summary>
    Extension = 0xE87B,
    /// <summary>Material glyph U+E4F5.</summary>
    ExtensionOff = 0xE4F5,
    /// <summary>Material glyph U+F4C9.</summary>
    EyeTracking = 0xF4C9,
    /// <summary>Material glyph U+EEB3.</summary>
    Eyebrow = 0xEEB3,
    /// <summary>Material glyph U+F6EE.</summary>
    Eyeglasses = 0xF6EE,
    /// <summary>Material glyph U+F2C7.</summary>
    Eyeglasses2 = 0xF2C7,
    /// <summary>Material glyph U+F265.</summary>
    Eyeglasses2Sound = 0xF265,
    /// <summary>Material glyph U+FFEF1.</summary>
    Eyeglasses3 = 0xFFEF1,
    /// <summary>Material glyph U+F008.</summary>
    Face = 0xF008,
    /// <summary>Material glyph U+F8DA.</summary>
    Face2 = 0xF8DA,
    /// <summary>Material glyph U+F8DB.</summary>
    Face3 = 0xF8DB,
    /// <summary>Material glyph U+F8DC.</summary>
    Face4 = 0xF8DC,
    /// <summary>Material glyph U+F8DD.</summary>
    Face5 = 0xF8DD,
    /// <summary>Material glyph U+F8DE.</summary>
    Face6 = 0xF8DE,
    /// <summary>Material glyph U+F402.</summary>
    FaceDown = 0xF402,
    /// <summary>Material glyph U+F401.</summary>
    FaceLeft = 0xF401,
    /// <summary>Material glyph U+F400.</summary>
    FaceNod = 0xF400,
    /// <summary>Material glyph U+EF4E.</summary>
    FaceRetouchingNatural = 0xEF4E,
    /// <summary>Material glyph U+F007.</summary>
    FaceRetouchingOff = 0xF007,
    /// <summary>Material glyph U+F3FF.</summary>
    FaceRight = 0xF3FF,
    /// <summary>Material glyph U+F3FE.</summary>
    FaceShake = 0xF3FE,
    /// <summary>Material glyph U+F3FD.</summary>
    FaceUp = 0xF3FD,
    /// <summary>Material glyph U+F0C5.</summary>
    FactCheck = 0xF0C5,
    /// <summary>Material glyph U+EBBC.</summary>
    Factory = 0xEBBC,
    /// <summary>Material glyph U+F60D.</summary>
    Falling = 0xF60D,
    /// <summary>Material glyph U+E21C.</summary>
    FamiliarFaceAndZone = 0xE21C,
    /// <summary>Material glyph U+EEF2.</summary>
    FamilyGroup = 0xEEF2,
    /// <summary>Material glyph U+E0AD.</summary>
    FamilyHistory = 0xE0AD,
    /// <summary>Material glyph U+EB26.</summary>
    FamilyHome = 0xEB26,
    /// <summary>Material glyph U+EB19.</summary>
    FamilyLink = 0xEB19,
    /// <summary>Material glyph U+F1A2.</summary>
    FamilyRestroom = 0xF1A2,
    /// <summary>Material glyph U+F527.</summary>
    FamilyStar = 0xF527,
    /// <summary>Material glyph U+F334.</summary>
    FanFocus = 0xF334,
    /// <summary>Material glyph U+F333.</summary>
    FanIndirect = 0xF333,
    /// <summary>Material glyph U+F559.</summary>
    FarsightDigital = 0xF559,
    /// <summary>Material glyph U+E01F.</summary>
    FastForward = 0xE01F,
    /// <summary>Material glyph U+E020.</summary>
    FastRewind = 0xE020,
    /// <summary>Material glyph U+E57A.</summary>
    Fastfood = 0xE57A,
    /// <summary>Material glyph U+E278.</summary>
    Faucet = 0xE278,
    /// <summary>Material glyph U+E87E.</summary>
    Favorite = 0xE87E,
    /// <summary>Material glyph U+EAD8.</summary>
    Fax = 0xEAD8,
    /// <summary>Material glyph U+E9A9.</summary>
    FeatureSearch = 0xE9A9,
    /// <summary>Material glyph U+E06D.</summary>
    FeaturedPlayList = 0xE06D,
    /// <summary>Material glyph U+EF91.</summary>
    FeaturedSeasonalAndGifts = 0xEF91,
    /// <summary>Material glyph U+E06E.</summary>
    FeaturedVideo = 0xE06E,
    /// <summary>Material glyph U+F009.</summary>
    Feed = 0xF009,
    /// <summary>Material glyph U+E590.</summary>
    Female = 0xE590,
    /// <summary>Material glyph U+F891.</summary>
    Femur = 0xF891,
    /// <summary>Material glyph U+F892.</summary>
    FemurAlt = 0xF892,
    /// <summary>Material glyph U+F1F6.</summary>
    Fence = 0xF1F6,
    /// <summary>Material glyph U+F6E5.</summary>
    Fertile = 0xF6E5,
    /// <summary>Material glyph U+EA68.</summary>
    Festival = 0xEA68,
    /// <summary>Material glyph U+E05D.</summary>
    FiberDvr = 0xE05D,
    /// <summary>Material glyph U+E061.</summary>
    FiberManualRecord = 0xE061,
    /// <summary>Material glyph U+E05E.</summary>
    FiberNew = 0xE05E,
    /// <summary>Material glyph U+E06A.</summary>
    FiberPin = 0xE06A,
    /// <summary>Material glyph U+E062.</summary>
    FiberSmartRecord = 0xE062,
    /// <summary>Material glyph U+E173.</summary>
    FileCopy = 0xE173,
    /// <summary>Material glyph U+F4D8.</summary>
    FileCopyOff = 0xF4D8,
    /// <summary>Material glyph U+E4FE.</summary>
    FileDownloadOff = 0xE4FE,
    /// <summary>Material glyph U+F3B2.</summary>
    FileExport = 0xF3B2,
    /// <summary>Material glyph U+F3BB.</summary>
    FileJson = 0xF3BB,
    /// <summary>Material glyph U+E2C5.</summary>
    FileMap = 0xE2C5,
    /// <summary>Material glyph U+F3E2.</summary>
    FileMapStack = 0xF3E2,
    /// <summary>Material glyph U+EAF3.</summary>
    FileOpen = 0xEAF3,
    /// <summary>Material glyph U+F3BC.</summary>
    FilePng = 0xF3BC,
    /// <summary>Material glyph U+EA0E.</summary>
    FilePresent = 0xEA0E,
    /// <summary>Material glyph U+F17F.</summary>
    FileSave = 0xF17F,
    /// <summary>Material glyph U+E505.</summary>
    FileSaveOff = 0xE505,
    /// <summary>Material glyph U+F09B.</summary>
    FileUpload = 0xF09B,
    /// <summary>Material glyph U+F886.</summary>
    FileUploadOff = 0xF886,
    /// <summary>Material glyph U+EA85.</summary>
    Files = 0xEA85,
    /// <summary>Material glyph U+E3D0.</summary>
    Filter1 = 0xE3D0,
    /// <summary>Material glyph U+E3D1.</summary>
    Filter2 = 0xE3D1,
    /// <summary>Material glyph U+E3D2.</summary>
    Filter3 = 0xE3D2,
    /// <summary>Material glyph U+E3D4.</summary>
    Filter4 = 0xE3D4,
    /// <summary>Material glyph U+E3D5.</summary>
    Filter5 = 0xE3D5,
    /// <summary>Material glyph U+E3D6.</summary>
    Filter6 = 0xE3D6,
    /// <summary>Material glyph U+E3D7.</summary>
    Filter7 = 0xE3D7,
    /// <summary>Material glyph U+E3D8.</summary>
    Filter8 = 0xE3D8,
    /// <summary>Material glyph U+E3D9.</summary>
    Filter9 = 0xE3D9,
    /// <summary>Material glyph U+E3DA.</summary>
    Filter9Plus = 0xE3DA,
    /// <summary>Material glyph U+EF4F.</summary>
    FilterAlt = 0xEF4F,
    /// <summary>Material glyph U+EB32.</summary>
    FilterAltOff = 0xEB32,
    /// <summary>Material glyph U+F3D1.</summary>
    FilterArrowRight = 0xF3D1,
    /// <summary>Material glyph U+E3DB.</summary>
    FilterBAndW = 0xE3DB,
    /// <summary>Material glyph U+FFEA4.</summary>
    FilterCancel = 0xFFEA4,
    /// <summary>Material glyph U+E3DC.</summary>
    FilterCenterFocus = 0xE3DC,
    /// <summary>Material glyph U+E3DD.</summary>
    FilterDrama = 0xE3DD,
    /// <summary>Material glyph U+E3DE.</summary>
    FilterFrames = 0xE3DE,
    /// <summary>Material glyph U+E3DF.</summary>
    FilterHdr = 0xE3DF,
    /// <summary>Material glyph U+E152.</summary>
    FilterList = 0xE152,
    /// <summary>Material glyph U+E94E.</summary>
    FilterListAlt = 0xE94E,
    /// <summary>Material glyph U+EB57.</summary>
    FilterListOff = 0xEB57,
    /// <summary>Material glyph U+E3E0.</summary>
    FilterNone = 0xE3E0,
    /// <summary>Material glyph U+FFEA3.</summary>
    FilterPlus = 0xFFEA3,
    /// <summary>Material glyph U+E3E1.</summary>
    FilterRetrolux = 0xE3E1,
    /// <summary>Material glyph U+E3E2.</summary>
    FilterTiltShift = 0xE3E2,
    /// <summary>Material glyph U+E3E3.</summary>
    FilterVintage = 0xE3E3,
    /// <summary>Material glyph U+E6BF.</summary>
    Finance = 0xE6BF,
    /// <summary>Material glyph U+F84E.</summary>
    FinanceChip = 0xF84E,
    /// <summary>Material glyph U+EF92.</summary>
    FinanceMode = 0xEF92,
    /// <summary>Material glyph U+E880.</summary>
    FindInPage = 0xE880,
    /// <summary>Material glyph U+E881.</summary>
    FindReplace = 0xE881,
    /// <summary>Material glyph U+E90D.</summary>
    Fingerprint = 0xE90D,
    /// <summary>Material glyph U+F49D.</summary>
    FingerprintOff = 0xF49D,
    /// <summary>Material glyph U+FFFA8.</summary>
    FireCheck = 0xFFFA8,
    /// <summary>Material glyph U+F1D8.</summary>
    FireExtinguisher = 0xF1D8,
    /// <summary>Material glyph U+F1A3.</summary>
    FireHydrant = 0xF1A3,
    /// <summary>Material glyph U+F8F2.</summary>
    FireTruck = 0xF8F2,
    /// <summary>Material glyph U+EA43.</summary>
    Fireplace = 0xEA43,
    /// <summary>Material glyph U+E5DC.</summary>
    FirstPage = 0xE5DC,
    /// <summary>Material glyph U+F77A.</summary>
    FitPage = 0xF77A,
    /// <summary>Material glyph U+F397.</summary>
    FitPageHeight = 0xF397,
    /// <summary>Material glyph U+F396.</summary>
    FitPageWidth = 0xF396,
    /// <summary>Material glyph U+EA10.</summary>
    FitScreen = 0xEA10,
    /// <summary>Material glyph U+F779.</summary>
    FitWidth = 0xF779,
    /// <summary>Material glyph U+EB43.</summary>
    FitnessCenter = 0xEB43,
    /// <summary>Material glyph U+F463.</summary>
    FitnessTracker = 0xF463,
    /// <summary>Material glyph U+EEF1.</summary>
    FitnessTrackers = 0xEEF1,
    /// <summary>Material glyph U+F40F.</summary>
    Flag2 = 0xF40F,
    /// <summary>Material glyph U+F3D8.</summary>
    FlagCheck = 0xF3D8,
    /// <summary>Material glyph U+EAF8.</summary>
    FlagCircle = 0xEAF8,
    /// <summary>Material glyph U+EF50.</summary>
    Flaky = 0xEF50,
    /// <summary>Material glyph U+E3E4.</summary>
    Flare = 0xE3E4,
    /// <summary>Material glyph U+E3E5.</summary>
    FlashAuto = 0xE3E5,
    /// <summary>Material glyph U+E3E6.</summary>
    FlashOff = 0xE3E6,
    /// <summary>Material glyph U+E3E7.</summary>
    FlashOn = 0xE3E7,
    /// <summary>Material glyph U+F00A.</summary>
    FlashlightOff = 0xF00A,
    /// <summary>Material glyph U+F00B.</summary>
    FlashlightOn = 0xF00B,
    /// <summary>Material glyph U+F00C.</summary>
    Flatware = 0xF00C,
    /// <summary>Material glyph U+F778.</summary>
    FlexDirection = 0xF778,
    /// <summary>Material glyph U+F777.</summary>
    FlexNoWrap = 0xF777,
    /// <summary>Material glyph U+F776.</summary>
    FlexWrap = 0xF776,
    /// <summary>Material glyph U+E539.</summary>
    Flight = 0xE539,
    /// <summary>Material glyph U+E7CB.</summary>
    FlightClass = 0xE7CB,
    /// <summary>Material glyph U+E904.</summary>
    FlightLand = 0xE904,
    /// <summary>Material glyph U+E905.</summary>
    FlightTakeoff = 0xE905,
    /// <summary>Material glyph U+E9AB.</summary>
    FlightsAndHotels = 0xE9AB,
    /// <summary>Material glyph U+EF93.</summary>
    Flightsmode = 0xEF93,
    /// <summary>Material glyph U+E3E8.</summary>
    Flip = 0xE3E8,
    /// <summary>Material glyph U+EA37.</summary>
    FlipCameraAndroid = 0xEA37,
    /// <summary>Material glyph U+EA38.</summary>
    FlipCameraIos = 0xEA38,
    /// <summary>Material glyph U+E882.</summary>
    FlipToBack = 0xE882,
    /// <summary>Material glyph U+E883.</summary>
    FlipToFront = 0xE883,
    /// <summary>Material glyph U+F45C.</summary>
    FloatLandscape2 = 0xF45C,
    /// <summary>Material glyph U+F45B.</summary>
    FloatPortrait2 = 0xF45B,
    /// <summary>Material glyph U+EBE6.</summary>
    Flood = 0xEBE6,
    /// <summary>Material glyph U+F6E4.</summary>
    Floor = 0xF6E4,
    /// <summary>Material glyph U+E21E.</summary>
    FloorLamp = 0xE21E,
    /// <summary>Material glyph U+F07D.</summary>
    Flourescent = 0xF07D,
    /// <summary>Material glyph U+F38D.</summary>
    Flowchart = 0xF38D,
    /// <summary>Material glyph U+E0AE.</summary>
    Flowsheet = 0xE0AE,
    /// <summary>Material glyph U+E483.</summary>
    Fluid = 0xE483,
    /// <summary>Material glyph U+F80D.</summary>
    FluidBalance = 0xF80D,
    /// <summary>Material glyph U+F80C.</summary>
    FluidMed = 0xF80C,
    /// <summary>Material glyph U+F1DD.</summary>
    Flutter = 0xF1DD,
    /// <summary>Material glyph U+E00B.</summary>
    FlutterDash = 0xE00B,
    /// <summary>Material glyph U+F478.</summary>
    Flyover = 0xF478,
    /// <summary>Material glyph U+F00E.</summary>
    FmdBad = 0xF00E,
    /// <summary>Material glyph U+F1DB.</summary>
    FmdGood = 0xF1DB,
    /// <summary>Material glyph U+E818.</summary>
    Foggy = 0xE818,
    /// <summary>Material glyph U+F5ED.</summary>
    FoldedHands = 0xF5ED,
    /// <summary>Material glyph U+E2C7.</summary>
    Folder = 0xE2C7,
    /// <summary>Material glyph U+F3D7.</summary>
    FolderCheck = 0xF3D7,
    /// <summary>Material glyph U+F3D6.</summary>
    FolderCheck2 = 0xF3D6,
    /// <summary>Material glyph U+F3C8.</summary>
    FolderCode = 0xF3C8,
    /// <summary>Material glyph U+EBBD.</summary>
    FolderCopy = 0xEBBD,
    /// <summary>Material glyph U+F586.</summary>
    FolderData = 0xF586,
    /// <summary>Material glyph U+EB34.</summary>
    FolderDelete = 0xEB34,
    /// <summary>Material glyph U+F3D5.</summary>
    FolderEye = 0xF3D5,
    /// <summary>Material glyph U+F395.</summary>
    FolderInfo = 0xF395,
    /// <summary>Material glyph U+F4E4.</summary>
    FolderLimited = 0xF4E4,
    /// <summary>Material glyph U+F775.</summary>
    FolderManaged = 0xF775,
    /// <summary>Material glyph U+F3D4.</summary>
    FolderMatch = 0xF3D4,
    /// <summary>Material glyph U+EB83.</summary>
    FolderOff = 0xEB83,
    /// <summary>Material glyph U+E2C8.</summary>
    FolderOpen = 0xE2C8,
    /// <summary>Material glyph U+E2C9.</summary>
    FolderShared = 0xE2C9,
    /// <summary>Material glyph U+E617.</summary>
    FolderSpecial = 0xE617,
    /// <summary>Material glyph U+F774.</summary>
    FolderSupervised = 0xF774,
    /// <summary>Material glyph U+EB2C.</summary>
    FolderZip = 0xEB2C,
    /// <summary>Material glyph U+F222.</summary>
    FollowTheSigns = 0xF222,
    /// <summary>Material glyph U+E167.</summary>
    FontDownload = 0xE167,
    /// <summary>Material glyph U+E4F9.</summary>
    FontDownloadOff = 0xE4F9,
    /// <summary>Material glyph U+F1F2.</summary>
    FoodBank = 0xF1F2,
    /// <summary>Material glyph U+F893.</summary>
    FootBones = 0xF893,
    /// <summary>Material glyph U+F87D.</summary>
    Footprint = 0xF87D,
    /// <summary>Material glyph U+E9AC.</summary>
    ForYou = 0xE9AC,
    /// <summary>Material glyph U+EA99.</summary>
    Forest = 0xEA99,
    /// <summary>Material glyph U+FFFA6.</summary>
    ForkChart = 0xFFFA6,
    /// <summary>Material glyph U+EBA0.</summary>
    ForkLeft = 0xEBA0,
    /// <summary>Material glyph U+EBAC.</summary>
    ForkRight = 0xEBAC,
    /// <summary>Material glyph U+F3E4.</summary>
    ForkSpoon = 0xF3E4,
    /// <summary>Material glyph U+F868.</summary>
    Forklift = 0xF868,
    /// <summary>Material glyph U+E234.</summary>
    FormatAlignCenter = 0xE234,
    /// <summary>Material glyph U+E235.</summary>
    FormatAlignJustify = 0xE235,
    /// <summary>Material glyph U+E236.</summary>
    FormatAlignLeft = 0xE236,
    /// <summary>Material glyph U+E237.</summary>
    FormatAlignRight = 0xE237,
    /// <summary>Material glyph U+E238.</summary>
    FormatBold = 0xE238,
    /// <summary>Material glyph U+E239.</summary>
    FormatClear = 0xE239,
    /// <summary>Material glyph U+E23A.</summary>
    FormatColorFill = 0xE23A,
    /// <summary>Material glyph U+E23B.</summary>
    FormatColorReset = 0xE23B,
    /// <summary>Material glyph U+E23C.</summary>
    FormatColorText = 0xE23C,
    /// <summary>Material glyph U+F85D.</summary>
    FormatH1 = 0xF85D,
    /// <summary>Material glyph U+F85E.</summary>
    FormatH2 = 0xF85E,
    /// <summary>Material glyph U+F85F.</summary>
    FormatH3 = 0xF85F,
    /// <summary>Material glyph U+F860.</summary>
    FormatH4 = 0xF860,
    /// <summary>Material glyph U+F861.</summary>
    FormatH5 = 0xF861,
    /// <summary>Material glyph U+F862.</summary>
    FormatH6 = 0xF862,
    /// <summary>Material glyph U+EEB0.</summary>
    FormatImageBack = 0xEEB0,
    /// <summary>Material glyph U+EEAF.</summary>
    FormatImageBreakLeft = 0xEEAF,
    /// <summary>Material glyph U+EEAE.</summary>
    FormatImageBreakRight = 0xEEAE,
    /// <summary>Material glyph U+EEAD.</summary>
    FormatImageFront = 0xEEAD,
    /// <summary>Material glyph U+EEAC.</summary>
    FormatImageInlineLeft = 0xEEAC,
    /// <summary>Material glyph U+FFFFD.</summary>
    FormatImageInlineRight = 0xFFFFD,
    /// <summary>Material glyph U+F863.</summary>
    FormatImageLeft = 0xF863,
    /// <summary>Material glyph U+F864.</summary>
    FormatImageRight = 0xF864,
    /// <summary>Material glyph U+E23D.</summary>
    FormatIndentDecrease = 0xE23D,
    /// <summary>Material glyph U+E23E.</summary>
    FormatIndentIncrease = 0xE23E,
    /// <summary>Material glyph U+F82B.</summary>
    FormatInkHighlighter = 0xF82B,
    /// <summary>Material glyph U+E23F.</summary>
    FormatItalic = 0xE23F,
    /// <summary>Material glyph U+F773.</summary>
    FormatLetterSpacing = 0xF773,
    /// <summary>Material glyph U+F618.</summary>
    FormatLetterSpacing2 = 0xF618,
    /// <summary>Material glyph U+F617.</summary>
    FormatLetterSpacingStandard = 0xF617,
    /// <summary>Material glyph U+F616.</summary>
    FormatLetterSpacingWide = 0xF616,
    /// <summary>Material glyph U+F615.</summary>
    FormatLetterSpacingWider = 0xF615,
    /// <summary>Material glyph U+E240.</summary>
    FormatLineSpacing = 0xE240,
    /// <summary>Material glyph U+E241.</summary>
    FormatListBulleted = 0xE241,
    /// <summary>Material glyph U+F849.</summary>
    FormatListBulletedAdd = 0xF849,
    /// <summary>Material glyph U+E242.</summary>
    FormatListNumbered = 0xE242,
    /// <summary>Material glyph U+E267.</summary>
    FormatListNumberedRtl = 0xE267,
    /// <summary>Material glyph U+EB65.</summary>
    FormatOverline = 0xEB65,
    /// <summary>Material glyph U+E243.</summary>
    FormatPaint = 0xE243,
    /// <summary>Material glyph U+FFF97.</summary>
    FormatPaintOff = 0xFFF97,
    /// <summary>Material glyph U+F865.</summary>
    FormatParagraph = 0xF865,
    /// <summary>Material glyph U+E244.</summary>
    FormatQuote = 0xE244,
    /// <summary>Material glyph U+F413.</summary>
    FormatQuoteOff = 0xF413,
    /// <summary>Material glyph U+E25E.</summary>
    FormatShapes = 0xE25E,
    /// <summary>Material glyph U+E245.</summary>
    FormatSize = 0xE245,
    /// <summary>Material glyph U+E246.</summary>
    FormatStrikethrough = 0xE246,
    /// <summary>Material glyph U+F82A.</summary>
    FormatTextClip = 0xF82A,
    /// <summary>Material glyph U+F829.</summary>
    FormatTextOverflow = 0xF829,
    /// <summary>Material glyph U+F828.</summary>
    FormatTextWrap = 0xF828,
    /// <summary>Material glyph U+E247.</summary>
    FormatTextdirectionLToR = 0xE247,
    /// <summary>Material glyph U+E248.</summary>
    FormatTextdirectionRToL = 0xE248,
    /// <summary>Material glyph U+F4B8.</summary>
    FormatTextdirectionVertical = 0xF4B8,
    /// <summary>Material glyph U+E249.</summary>
    FormatUnderlined = 0xE249,
    /// <summary>Material glyph U+F885.</summary>
    FormatUnderlinedSquiggle = 0xF885,
    /// <summary>Material glyph U+F0C7.</summary>
    FormsAddOn = 0xF0C7,
    /// <summary>Material glyph U+F0C8.</summary>
    FormsAppsScript = 0xF0C8,
    /// <summary>Material glyph U+EAAD.</summary>
    Fort = 0xEAAD,
    /// <summary>Material glyph U+E8AF.</summary>
    Forum = 0xE8AF,
    /// <summary>Material glyph U+F57A.</summary>
    Forward = 0xF57A,
    /// <summary>Material glyph U+E056.</summary>
    Forward10 = 0xE056,
    /// <summary>Material glyph U+E057.</summary>
    Forward30 = 0xE057,
    /// <summary>Material glyph U+E058.</summary>
    Forward5 = 0xE058,
    /// <summary>Material glyph U+F6F5.</summary>
    ForwardCircle = 0xF6F5,
    /// <summary>Material glyph U+F6F4.</summary>
    ForwardMedia = 0xF6F4,
    /// <summary>Material glyph U+F187.</summary>
    ForwardToInbox = 0xF187,
    /// <summary>Material glyph U+F200.</summary>
    Foundation = 0xF200,
    /// <summary>Material glyph U+F345.</summary>
    Fragrance = 0xF345,
    /// <summary>Material glyph U+EEEF.</summary>
    FrameBug = 0xEEEF,
    /// <summary>Material glyph U+EEEE.</summary>
    FrameExclamation = 0xEEEE,
    /// <summary>Material glyph U+F772.</summary>
    FrameInspect = 0xF772,
    /// <summary>Material glyph U+F8A6.</summary>
    FramePerson = 0xF8A6,
    /// <summary>Material glyph U+F4D5.</summary>
    FramePersonMic = 0xF4D5,
    /// <summary>Material glyph U+F7D1.</summary>
    FramePersonOff = 0xF7D1,
    /// <summary>Material glyph U+F771.</summary>
    FrameReload = 0xF771,
    /// <summary>Material glyph U+F770.</summary>
    FrameSource = 0xF770,
    /// <summary>Material glyph U+EB44.</summary>
    FreeBreakfast = 0xEB44,
    /// <summary>Material glyph U+E748.</summary>
    FreeCancellation = 0xE748,
    /// <summary>Material glyph U+E769.</summary>
    FrontHand = 0xE769,
    /// <summary>Material glyph U+F869.</summary>
    FrontLoader = 0xF869,
    /// <summary>Material glyph U+EB12.</summary>
    FullCoverage = 0xEB12,
    /// <summary>Material glyph U+F58B.</summary>
    FullHd = 0xF58B,
    /// <summary>Material glyph U+F212.</summary>
    FullStackedBarChart = 0xF212,
    /// <summary>Material glyph U+E5D0.</summary>
    Fullscreen = 0xE5D0,
    /// <summary>Material glyph U+E5D1.</summary>
    FullscreenExit = 0xE5D1,
    /// <summary>Material glyph U+F45A.</summary>
    FullscreenPortrait = 0xF45A,
    /// <summary>Material glyph U+F866.</summary>
    Function = 0xF866,
    /// <summary>Material glyph U+FFEA2.</summary>
    FunctionSearch = 0xFFEA2,
    /// <summary>Material glyph U+E24A.</summary>
    Functions = 0xE24A,
    /// <summary>Material glyph U+F477.</summary>
    Funicular = 0xF477,
    /// <summary>Material glyph U+F010.</summary>
    GMobiledata = 0xF010,
    /// <summary>Material glyph U+F7E1.</summary>
    GMobiledataBadge = 0xF7E1,
    /// <summary>Material glyph U+E927.</summary>
    GTranslate = 0xE927,
    /// <summary>Material glyph U+F86F.</summary>
    GalleryThumbnail = 0xF86F,
    /// <summary>Material glyph U+EEE0.</summary>
    GameBumperLeft = 0xEEE0,
    /// <summary>Material glyph U+EEDF.</summary>
    GameBumperRight = 0xEEDF,
    /// <summary>Material glyph U+EEDE.</summary>
    GameButtonL = 0xEEDE,
    /// <summary>Material glyph U+EEDD.</summary>
    GameButtonL1 = 0xEEDD,
    /// <summary>Material glyph U+EEDC.</summary>
    GameButtonL2 = 0xEEDC,
    /// <summary>Material glyph U+EEDB.</summary>
    GameButtonR = 0xEEDB,
    /// <summary>Material glyph U+EEDA.</summary>
    GameButtonR1 = 0xEEDA,
    /// <summary>Material glyph U+EED9.</summary>
    GameButtonR2 = 0xEED9,
    /// <summary>Material glyph U+EED8.</summary>
    GameButtonZl = 0xEED8,
    /// <summary>Material glyph U+EED7.</summary>
    GameButtonZr = 0xEED7,
    /// <summary>Material glyph U+EED6.</summary>
    GameStickL3 = 0xEED6,
    /// <summary>Material glyph U+EED5.</summary>
    GameStickLeft = 0xEED5,
    /// <summary>Material glyph U+EED4.</summary>
    GameStickR3 = 0xEED4,
    /// <summary>Material glyph U+EED3.</summary>
    GameStickRight = 0xEED3,
    /// <summary>Material glyph U+EED2.</summary>
    GameTriggerLeft = 0xEED2,
    /// <summary>Material glyph U+EED1.</summary>
    GameTriggerRight = 0xEED1,
    /// <summary>Material glyph U+E30F.</summary>
    Gamepad = 0xE30F,
    /// <summary>Material glyph U+EED0.</summary>
    GamepadCircleDown = 0xEED0,
    /// <summary>Material glyph U+EECF.</summary>
    GamepadCircleLeft = 0xEECF,
    /// <summary>Material glyph U+EECE.</summary>
    GamepadCircleRight = 0xEECE,
    /// <summary>Material glyph U+EECD.</summary>
    GamepadCircleUp = 0xEECD,
    /// <summary>Material glyph U+EECC.</summary>
    GamepadDown = 0xEECC,
    /// <summary>Material glyph U+EECB.</summary>
    GamepadLeft = 0xEECB,
    /// <summary>Material glyph U+EECA.</summary>
    GamepadRight = 0xEECA,
    /// <summary>Material glyph U+EEC9.</summary>
    GamepadUp = 0xEEC9,
    /// <summary>Material glyph U+F011.</summary>
    Garage = 0xF011,
    /// <summary>Material glyph U+F28D.</summary>
    GarageCheck = 0xF28D,
    /// <summary>Material glyph U+E714.</summary>
    GarageDoor = 0xE714,
    /// <summary>Material glyph U+FFF77.</summary>
    GarageDoorOpen = 0xFFF77,
    /// <summary>Material glyph U+E82D.</summary>
    GarageHome = 0xE82D,
    /// <summary>Material glyph U+F28C.</summary>
    GarageMoney = 0xF28C,
    /// <summary>Material glyph U+F8A9.</summary>
    GardenCart = 0xF8A9,
    /// <summary>Material glyph U+EC19.</summary>
    GasMeter = 0xEC19,
    /// <summary>Material glyph U+E0F1.</summary>
    Gastroenterology = 0xE0F1,
    /// <summary>Material glyph U+E277.</summary>
    Gate = 0xE277,
    /// <summary>Material glyph U+E90E.</summary>
    Gavel = 0xE90E,
    /// <summary>Material glyph U+E6DE.</summary>
    GeneralDevice = 0xE6DE,
    /// <summary>Material glyph U+E749.</summary>
    GeneratingTokens = 0xE749,
    /// <summary>Material glyph U+E0F3.</summary>
    Genetics = 0xE0F3,
    /// <summary>Material glyph U+E6EE.</summary>
    Genres = 0xE6EE,
    /// <summary>Material glyph U+E155.</summary>
    Gesture = 0xE155,
    /// <summary>Material glyph U+F657.</summary>
    GestureSelect = 0xF657,
    /// <summary>Material glyph U+E908.</summary>
    Gif = 0xE908,
    /// <summary>Material glyph U+F40E.</summary>
    Gif2 = 0xF40E,
    /// <summary>Material glyph U+E7A3.</summary>
    GifBox = 0xE7A3,
    /// <summary>Material glyph U+EB68.</summary>
    Girl = 0xEB68,
    /// <summary>Material glyph U+E58B.</summary>
    Gite = 0xE58B,
    /// <summary>Material glyph U+F6E3.</summary>
    GlassCup = 0xF6E3,
    /// <summary>Material glyph U+E64C.</summary>
    Globe = 0xE64C,
    /// <summary>Material glyph U+FFFB7.</summary>
    Globe2Cancel = 0xFFFB7,
    /// <summary>Material glyph U+FFFB6.</summary>
    Globe2Question = 0xFFFB6,
    /// <summary>Material glyph U+F799.</summary>
    GlobeAsia = 0xF799,
    /// <summary>Material glyph U+F3C9.</summary>
    GlobeBook = 0xF3C9,
    /// <summary>Material glyph U+FFED1.</summary>
    GlobeClock = 0xFFED1,
    /// <summary>Material glyph U+F35D.</summary>
    GlobeLocationPin = 0xF35D,
    /// <summary>Material glyph U+F798.</summary>
    GlobeUk = 0xF798,
    /// <summary>Material glyph U+E4A0.</summary>
    Glucose = 0xE4A0,
    /// <summary>Material glyph U+F8A3.</summary>
    Glyphs = 0xF8A3,
    /// <summary>Material glyph U+F71D.</summary>
    GoToLine = 0xF71D,
    /// <summary>Material glyph U+EB45.</summary>
    GolfCourse = 0xEB45,
    /// <summary>Material glyph U+F476.</summary>
    GondolaLift = 0xF476,
    /// <summary>Material glyph U+E715.</summary>
    GoogleHomeDevices = 0xE715,
    /// <summary>Material glyph U+F5DB.</summary>
    GoogleTvRemote = 0xF5DB,
    /// <summary>Material glyph U+F579.</summary>
    GoogleWifi = 0xF579,
    /// <summary>Material glyph U+F012.</summary>
    GppBad = 0xF012,
    /// <summary>Material glyph U+F013.</summary>
    GppGood = 0xF013,
    /// <summary>Material glyph U+F014.</summary>
    GppMaybe = 0xF014,
    /// <summary>Material glyph U+E55C.</summary>
    GpsFixed = 0xE55C,
    /// <summary>Material glyph U+E1B7.</summary>
    GpsNotFixed = 0xE1B7,
    /// <summary>Material glyph U+E1B6.</summary>
    GpsOff = 0xE1B6,
    /// <summary>Material glyph U+F09A.</summary>
    Grade = 0xF09A,
    /// <summary>Material glyph U+E3E9.</summary>
    Gradient = 0xE3E9,
    /// <summary>Material glyph U+EA4F.</summary>
    Grading = 0xEA4F,
    /// <summary>Material glyph U+E3EA.</summary>
    Grain = 0xE3EA,
    /// <summary>Material glyph U+F3A0.</summary>
    Graph1 = 0xF3A0,
    /// <summary>Material glyph U+F39F.</summary>
    Graph2 = 0xF39F,
    /// <summary>Material glyph U+F39E.</summary>
    Graph3 = 0xF39E,
    /// <summary>Material glyph U+F39D.</summary>
    Graph4 = 0xF39D,
    /// <summary>Material glyph U+F39C.</summary>
    Graph5 = 0xF39C,
    /// <summary>Material glyph U+F39B.</summary>
    Graph6 = 0xF39B,
    /// <summary>Material glyph U+F346.</summary>
    Graph7 = 0xF346,
    /// <summary>Material glyph U+FFFEC.</summary>
    Graph8 = 0xFFFEC,
    /// <summary>Material glyph U+E1B8.</summary>
    GraphicEq = 0xE1B8,
    /// <summary>Material glyph U+FFF98.</summary>
    GraphicEqOff = 0xFFF98,
    /// <summary>Material glyph U+F205.</summary>
    Grass = 0xF205,
    /// <summary>Material glyph U+F015.</summary>
    Grid3X3 = 0xF015,
    /// <summary>Material glyph U+F67C.</summary>
    Grid3X3Off = 0xF67C,
    /// <summary>Material glyph U+F016.</summary>
    Grid4X4 = 0xF016,
    /// <summary>Material glyph U+F017.</summary>
    GridGoldenratio = 0xF017,
    /// <summary>Material glyph U+F76F.</summary>
    GridGuides = 0xF76F,
    /// <summary>Material glyph U+FFF8D.</summary>
    GridLayoutSide = 0xFFF8D,
    /// <summary>Material glyph U+E3EB.</summary>
    GridOff = 0xE3EB,
    /// <summary>Material glyph U+E3EC.</summary>
    GridOn = 0xE3EC,
    /// <summary>Material glyph U+E9B0.</summary>
    GridView = 0xE9B0,
    /// <summary>Material glyph U+EF97.</summary>
    Grocery = 0xEF97,
    /// <summary>Material glyph U+EA21.</summary>
    Group = 0xEA21,
    /// <summary>Material glyph U+E7F0.</summary>
    GroupAdd = 0xE7F0,
    /// <summary>Material glyph U+FFEA1.</summary>
    GroupEye = 0xFFEA1,
    /// <summary>Material glyph U+E747.</summary>
    GroupOff = 0xE747,
    /// <summary>Material glyph U+E7AD.</summary>
    GroupRemove = 0xE7AD,
    /// <summary>Material glyph U+F3CE.</summary>
    GroupSearch = 0xF3CE,
    /// <summary>Material glyph U+E886.</summary>
    GroupWork = 0xE886,
    /// <summary>Material glyph U+F211.</summary>
    GroupedBarChart = 0xF211,
    /// <summary>Material glyph U+F233.</summary>
    Groups = 0xF233,
    /// <summary>Material glyph U+F8DF.</summary>
    Groups2 = 0xF8DF,
    /// <summary>Material glyph U+F8E0.</summary>
    Groups3 = 0xF8E0,
    /// <summary>Material glyph U+F4C1.</summary>
    Guardian = 0xF4C1,
    /// <summary>Material glyph U+E0F4.</summary>
    Gynecology = 0xE0F4,
    /// <summary>Material glyph U+F018.</summary>
    HMobiledata = 0xF018,
    /// <summary>Material glyph U+F7E0.</summary>
    HMobiledataBadge = 0xF7E0,
    /// <summary>Material glyph U+F019.</summary>
    HPlusMobiledata = 0xF019,
    /// <summary>Material glyph U+F7DF.</summary>
    HPlusMobiledataBadge = 0xF7DF,
    /// <summary>Material glyph U+E9B1.</summary>
    Hail = 0xE9B1,
    /// <summary>Material glyph U+E6F8.</summary>
    Hallway = 0xE6F8,
    /// <summary>Material glyph U+F23F.</summary>
    HanamiDango = 0xF23F,
    /// <summary>Material glyph U+F894.</summary>
    HandBones = 0xF894,
    /// <summary>Material glyph U+EF9C.</summary>
    HandGesture = 0xEF9C,
    /// <summary>Material glyph U+F3F3.</summary>
    HandGestureOff = 0xF3F3,
    /// <summary>Material glyph U+F294.</summary>
    HandMeal = 0xF294,
    /// <summary>Material glyph U+F293.</summary>
    HandPackage = 0xF293,
    /// <summary>Material glyph U+F4C6.</summary>
    HandheldController = 0xF4C6,
    /// <summary>Material glyph U+EBCB.</summary>
    Handshake = 0xEBCB,
    /// <summary>Material glyph U+EB02.</summary>
    HandwritingRecognition = 0xEB02,
    /// <summary>Material glyph U+F10B.</summary>
    Handyman = 0xF10B,
    /// <summary>Material glyph U+E0C1.</summary>
    HangoutVideo = 0xE0C1,
    /// <summary>Material glyph U+E0C2.</summary>
    HangoutVideoOff = 0xE0C2,
    /// <summary>Material glyph U+F3DA.</summary>
    HardDisk = 0xF3DA,
    /// <summary>Material glyph U+F80E.</summary>
    HardDrive = 0xF80E,
    /// <summary>Material glyph U+F7A4.</summary>
    HardDrive2 = 0xF7A4,
    /// <summary>Material glyph U+EA59.</summary>
    Hardware = 0xEA59,
    /// <summary>Material glyph U+E052.</summary>
    Hd = 0xE052,
    /// <summary>Material glyph U+F01A.</summary>
    HdrAuto = 0xF01A,
    /// <summary>Material glyph U+F01B.</summary>
    HdrAutoSelect = 0xF01B,
    /// <summary>Material glyph U+EF51.</summary>
    HdrEnhancedSelect = 0xEF51,
    /// <summary>Material glyph U+E3ED.</summary>
    HdrOff = 0xE3ED,
    /// <summary>Material glyph U+F01C.</summary>
    HdrOffSelect = 0xF01C,
    /// <summary>Material glyph U+E3EE.</summary>
    HdrOn = 0xE3EE,
    /// <summary>Material glyph U+F01D.</summary>
    HdrOnSelect = 0xF01D,
    /// <summary>Material glyph U+F01E.</summary>
    HdrPlus = 0xF01E,
    /// <summary>Material glyph U+E3EF.</summary>
    HdrPlusOff = 0xE3EF,
    /// <summary>Material glyph U+E3F1.</summary>
    HdrStrong = 0xE3F1,
    /// <summary>Material glyph U+E3F2.</summary>
    HdrWeak = 0xE3F2,
    /// <summary>Material glyph U+F4C5.</summary>
    HeadMountedDevice = 0xF4C5,
    /// <summary>Material glyph U+F01F.</summary>
    Headphones = 0xF01F,
    /// <summary>Material glyph U+F020.</summary>
    HeadphonesBattery = 0xF020,
    /// <summary>Material glyph U+E311.</summary>
    HeadsetMic = 0xE311,
    /// <summary>Material glyph U+E33A.</summary>
    HeadsetOff = 0xE33A,
    /// <summary>Material glyph U+E3F3.</summary>
    Healing = 0xE3F3,
    /// <summary>Material glyph U+EF9D.</summary>
    HealthAndBeauty = 0xEF9D,
    /// <summary>Material glyph U+E1D5.</summary>
    HealthAndSafety = 0xE1D5,
    /// <summary>Material glyph U+F2C3.</summary>
    HealthCross = 0xF2C3,
    /// <summary>Material glyph U+F6E2.</summary>
    HealthMetrics = 0xF6E2,
    /// <summary>Material glyph U+F76E.</summary>
    HeapSnapshotLarge = 0xF76E,
    /// <summary>Material glyph U+F76D.</summary>
    HeapSnapshotMultiple = 0xF76D,
    /// <summary>Material glyph U+F76C.</summary>
    HeapSnapshotThumbnail = 0xF76C,
    /// <summary>Material glyph U+E023.</summary>
    Hearing = 0xE023,
    /// <summary>Material glyph U+F464.</summary>
    HearingAid = 0xF464,
    /// <summary>Material glyph U+F3B0.</summary>
    HearingAidDisabled = 0xF3B0,
    /// <summary>Material glyph U+F2EC.</summary>
    HearingAidDisabledLeft = 0xF2EC,
    /// <summary>Material glyph U+F2ED.</summary>
    HearingAidLeft = 0xF2ED,
    /// <summary>Material glyph U+F104.</summary>
    HearingDisabled = 0xF104,
    /// <summary>Material glyph U+EAC2.</summary>
    HeartBroken = 0xEAC2,
    /// <summary>Material glyph U+F60A.</summary>
    HeartCheck = 0xF60A,
    /// <summary>Material glyph U+F883.</summary>
    HeartMinus = 0xF883,
    /// <summary>Material glyph U+F884.</summary>
    HeartPlus = 0xF884,
    /// <summary>Material glyph U+F292.</summary>
    HeartSmile = 0xF292,
    /// <summary>Material glyph U+F537.</summary>
    Heat = 0xF537,
    /// <summary>Material glyph U+EC18.</summary>
    HeatPump = 0xEC18,
    /// <summary>Material glyph U+E27E.</summary>
    HeatPumpBalance = 0xE27E,
    /// <summary>Material glyph U+EA16.</summary>
    Height = 0xEA16,
    /// <summary>Material glyph U+F60C.</summary>
    Helicopter = 0xF60C,
    /// <summary>Material glyph U+E8FD.</summary>
    Help = 0xE8FD,
    /// <summary>Material glyph U+F1C0.</summary>
    HelpCenter = 0xF1C0,
    /// <summary>Material glyph U+F810.</summary>
    HelpClinic = 0xF810,
    /// <summary>Material glyph U+E0F6.</summary>
    Hematology = 0xE0F6,
    /// <summary>Material glyph U+F021.</summary>
    Hevc = 0xF021,
    /// <summary>Material glyph U+EB39.</summary>
    Hexagon = 0xEB39,
    /// <summary>Material glyph U+EF9E.</summary>
    Hide = 0xEF9E,
    /// <summary>Material glyph U+F022.</summary>
    HideImage = 0xF022,
    /// <summary>Material glyph U+F023.</summary>
    HideSource = 0xF023,
    /// <summary>Material glyph U+F29A.</summary>
    HighChair = 0xF29A,
    /// <summary>Material glyph U+F79C.</summary>
    HighDensity = 0xF79C,
    /// <summary>Material glyph U+E024.</summary>
    HighQuality = 0xE024,
    /// <summary>Material glyph U+FFED6.</summary>
    HighQualityOff = 0xFFED6,
    /// <summary>Material glyph U+F54B.</summary>
    HighRes = 0xF54B,
    /// <summary>Material glyph U+E25F.</summary>
    Highlight = 0xE25F,
    /// <summary>Material glyph U+EF52.</summary>
    HighlightAlt = 0xEF52,
    /// <summary>Material glyph U+F510.</summary>
    HighlightKeyboardFocus = 0xF510,
    /// <summary>Material glyph U+F511.</summary>
    HighlightMouseCursor = 0xF511,
    /// <summary>Material glyph U+F512.</summary>
    HighlightTextCursor = 0xF512,
    /// <summary>Material glyph U+F76B.</summary>
    HighlighterSize1 = 0xF76B,
    /// <summary>Material glyph U+F76A.</summary>
    HighlighterSize2 = 0xF76A,
    /// <summary>Material glyph U+F769.</summary>
    HighlighterSize3 = 0xF769,
    /// <summary>Material glyph U+F768.</summary>
    HighlighterSize4 = 0xF768,
    /// <summary>Material glyph U+F767.</summary>
    HighlighterSize5 = 0xF767,
    /// <summary>Material glyph U+E50A.</summary>
    Hiking = 0xE50A,
    /// <summary>Material glyph U+F3E6.</summary>
    History2 = 0xF3E6,
    /// <summary>Material glyph U+EA3E.</summary>
    HistoryEdu = 0xEA3E,
    /// <summary>Material glyph U+F4DA.</summary>
    HistoryOff = 0xF4DA,
    /// <summary>Material glyph U+F17D.</summary>
    HistoryToggleOff = 0xF17D,
    /// <summary>Material glyph U+EAA6.</summary>
    Hive = 0xEAA6,
    /// <summary>Material glyph U+EB8A.</summary>
    Hls = 0xEB8A,
    /// <summary>Material glyph U+EB8C.</summary>
    HlsOff = 0xEB8C,
    /// <summary>Material glyph U+E58A.</summary>
    HolidayVillage = 0xE58A,
    /// <summary>Material glyph U+E9B2.</summary>
    Home = 0xE9B2,
    /// <summary>Material glyph U+EF9F.</summary>
    HomeAndGarden = 0xEF9F,
    /// <summary>Material glyph U+E295.</summary>
    HomeAppLogo = 0xE295,
    /// <summary>Material glyph U+E4B9.</summary>
    HomeHealth = 0xE4B9,
    /// <summary>Material glyph U+EFA0.</summary>
    HomeImprovementAndTools = 0xEFA0,
    /// <summary>Material glyph U+E283.</summary>
    HomeIotDevice = 0xE283,
    /// <summary>Material glyph U+F024.</summary>
    HomeMax = 0xF024,
    /// <summary>Material glyph U+E849.</summary>
    HomeMaxDots = 0xE849,
    /// <summary>Material glyph U+F025.</summary>
    HomeMini = 0xF025,
    /// <summary>Material glyph U+F14D.</summary>
    HomePin = 0xF14D,
    /// <summary>Material glyph U+F100.</summary>
    HomeRepairService = 0xF100,
    /// <summary>Material glyph U+F11C.</summary>
    HomeSpeaker = 0xF11C,
    /// <summary>Material glyph U+F86C.</summary>
    HomeStorage = 0xF86C,
    /// <summary>Material glyph U+FFF7E.</summary>
    HomeStorageGear = 0xFFF7E,
    /// <summary>Material glyph U+F030.</summary>
    HomeWork = 0xF030,
    /// <summary>Material glyph U+FFF9C.</summary>
    HorizontalAlignCenter = 0xFFF9C,
    /// <summary>Material glyph U+FFF9B.</summary>
    HorizontalAlignLeft = 0xFFF9B,
    /// <summary>Material glyph U+FFF9A.</summary>
    HorizontalAlignRight = 0xFFF9A,
    /// <summary>Material glyph U+E014.</summary>
    HorizontalDistribute = 0xE014,
    /// <summary>Material glyph U+F108.</summary>
    HorizontalRule = 0xF108,
    /// <summary>Material glyph U+E947.</summary>
    HorizontalSplit = 0xE947,
    /// <summary>Material glyph U+F3D9.</summary>
    Host = 0xF3D9,
    /// <summary>Material glyph U+EB46.</summary>
    HotTub = 0xEB46,
    /// <summary>Material glyph U+E549.</summary>
    Hotel = 0xE549,
    /// <summary>Material glyph U+E743.</summary>
    HotelClass = 0xE743,
    /// <summary>Material glyph U+EBFF.</summary>
    Hourglass = 0xEBFF,
    /// <summary>Material glyph U+F37E.</summary>
    HourglassArrowDown = 0xF37E,
    /// <summary>Material glyph U+F37D.</summary>
    HourglassArrowUp = 0xF37D,
    /// <summary>Material glyph U+EA5C.</summary>
    HourglassBottom = 0xEA5C,
    /// <summary>Material glyph U+FFFED.</summary>
    HourglassCheck = 0xFFFED,
    /// <summary>Material glyph U+EF53.</summary>
    HourglassDisabled = 0xEF53,
    /// <summary>Material glyph U+E88B.</summary>
    HourglassEmpty = 0xE88B,
    /// <summary>Material glyph U+E88C.</summary>
    HourglassFull = 0xE88C,
    /// <summary>Material glyph U+F38C.</summary>
    HourglassPause = 0xF38C,
    /// <summary>Material glyph U+EA5B.</summary>
    HourglassTop = 0xEA5B,
    /// <summary>Material glyph U+EA44.</summary>
    House = 0xEA44,
    /// <summary>Material glyph U+F202.</summary>
    HouseSiding = 0xF202,
    /// <summary>Material glyph U+E786.</summary>
    HouseWithShield = 0xE786,
    /// <summary>Material glyph U+E584.</summary>
    Houseboat = 0xE584,
    /// <summary>Material glyph U+EFA1.</summary>
    HouseholdSupplies = 0xEFA1,
    /// <summary>Material glyph U+F475.</summary>
    Hov = 0xF475,
    /// <summary>Material glyph U+E174.</summary>
    HowToReg = 0xE174,
    /// <summary>Material glyph U+E175.</summary>
    HowToVote = 0xE175,
    /// <summary>Material glyph U+F6BA.</summary>
    HrResting = 0xF6BA,
    /// <summary>Material glyph U+EB7E.</summary>
    Html = 0xEB7E,
    /// <summary>Material glyph U+E902.</summary>
    Http = 0xE902,
    /// <summary>Material glyph U+E899.</summary>
    Https = 0xE899,
    /// <summary>Material glyph U+E9F4.</summary>
    Hub = 0xE9F4,
    /// <summary>Material glyph U+F895.</summary>
    Humerus = 0xF895,
    /// <summary>Material glyph U+F896.</summary>
    HumerusAlt = 0xF896,
    /// <summary>Material glyph U+F163.</summary>
    HumidityHigh = 0xF163,
    /// <summary>Material glyph U+F558.</summary>
    HumidityIndoor = 0xF558,
    /// <summary>Material glyph U+F164.</summary>
    HumidityLow = 0xF164,
    /// <summary>Material glyph U+F165.</summary>
    HumidityMid = 0xF165,
    /// <summary>Material glyph U+F87E.</summary>
    HumidityPercentage = 0xF87E,
    /// <summary>Material glyph U+F10E.</summary>
    Hvac = 0xF10E,
    /// <summary>Material glyph U+F332.</summary>
    HvacMaxDefrost = 0xF332,
    /// <summary>Material glyph U+E50B.</summary>
    IceSkating = 0xE50B,
    /// <summary>Material glyph U+EA69.</summary>
    Icecream = 0xEA69,
    /// <summary>Material glyph U+F4CA.</summary>
    IdCard = 0xF4CA,
    /// <summary>Material glyph U+FFEEA.</summary>
    IdCard2 = 0xFFEEA,
    /// <summary>Material glyph U+E2DD.</summary>
    IdentityAwareProxy = 0xE2DD,
    /// <summary>Material glyph U+EBB7.</summary>
    IdentityPlatform = 0xEBB7,
    /// <summary>Material glyph U+E025.</summary>
    Ifl = 0xE025,
    /// <summary>Material glyph U+F71B.</summary>
    Iframe = 0xF71B,
    /// <summary>Material glyph U+F71C.</summary>
    IframeOff = 0xF71C,
    /// <summary>Material glyph U+F317.</summary>
    ImageArrowUp = 0xF317,
    /// <summary>Material glyph U+E6A6.</summary>
    ImageAspectRatio = 0xE6A6,
    /// <summary>Material glyph U+F247.</summary>
    ImageInset = 0xF247,
    /// <summary>Material glyph U+F116.</summary>
    ImageNotSupported = 0xF116,
    /// <summary>Material glyph U+E43F.</summary>
    ImageSearch = 0xE43F,
    /// <summary>Material glyph U+E9B4.</summary>
    ImagesearchRoller = 0xE9B4,
    /// <summary>Material glyph U+EFA2.</summary>
    Imagesmode = 0xEFA2,
    /// <summary>Material glyph U+E0FB.</summary>
    Immunology = 0xE0FB,
    /// <summary>Material glyph U+E0E0.</summary>
    ImportContacts = 0xE0E0,
    /// <summary>Material glyph U+E8D5.</summary>
    ImportExport = 0xE8D5,
    /// <summary>Material glyph U+E912.</summary>
    ImportantDevices = 0xE912,
    /// <summary>Material glyph U+E833.</summary>
    InHomeMode = 0xE833,
    /// <summary>Material glyph U+E0FC.</summary>
    InactiveOrder = 0xE0FC,
    /// <summary>Material glyph U+E156.</summary>
    Inbox = 0xE156,
    /// <summary>Material glyph U+F859.</summary>
    InboxCustomize = 0xF859,
    /// <summary>Material glyph U+F399.</summary>
    InboxText = 0xF399,
    /// <summary>Material glyph U+F360.</summary>
    InboxTextAsterisk = 0xF360,
    /// <summary>Material glyph U+F35E.</summary>
    InboxTextPerson = 0xF35E,
    /// <summary>Material glyph U+F35C.</summary>
    InboxTextShare = 0xF35C,
    /// <summary>Material glyph U+E79B.</summary>
    IncompleteCircle = 0xE79B,
    /// <summary>Material glyph U+E909.</summary>
    IndeterminateCheckBox = 0xE909,
    /// <summary>Material glyph U+F56D.</summary>
    IndeterminateQuestionBox = 0xF56D,
    /// <summary>Material glyph U+E88E.</summary>
    Info = 0xE88E,
    /// <summary>Material glyph U+F59B.</summary>
    InfoI = 0xF59B,
    /// <summary>Material glyph U+F87C.</summary>
    Infrared = 0xF87C,
    /// <summary>Material glyph U+E6D0.</summary>
    InkEraser = 0xE6D0,
    /// <summary>Material glyph U+E7E3.</summary>
    InkEraserOff = 0xE7E3,
    /// <summary>Material glyph U+E6D1.</summary>
    InkHighlighter = 0xE6D1,
    /// <summary>Material glyph U+F524.</summary>
    InkHighlighterMove = 0xF524,
    /// <summary>Material glyph U+FFF14.</summary>
    InkHighlighterOff = 0xFFF14,
    /// <summary>Material glyph U+E6D2.</summary>
    InkMarker = 0xE6D2,
    /// <summary>Material glyph U+E6D3.</summary>
    InkPen = 0xE6D3,
    /// <summary>Material glyph U+E0FE.</summary>
    Inpatient = 0xE0FE,
    /// <summary>Material glyph U+E890.</summary>
    Input = 0xE890,
    /// <summary>Material glyph U+F71A.</summary>
    InputCircle = 0xF71A,
    /// <summary>Material glyph U+E250.</summary>
    InsertLink = 0xE250,
    /// <summary>Material glyph U+EACA.</summary>
    InsertPageBreak = 0xEACA,
    /// <summary>Material glyph U+F827.</summary>
    InsertText = 0xF827,
    /// <summary>Material glyph U+F092.</summary>
    Insights = 0xF092,
    /// <summary>Material glyph U+EB71.</summary>
    InstallDesktop = 0xEB71,
    /// <summary>Material glyph U+E026.</summary>
    InstantMix = 0xE026,
    /// <summary>Material glyph U+EF54.</summary>
    IntegrationInstructions = 0xEF54,
    /// <summary>Material glyph U+F7FF.</summary>
    InteractiveSpace = 0xF7FF,
    /// <summary>Material glyph U+E7C8.</summary>
    Interests = 0xE7C8,
    /// <summary>Material glyph U+E83B.</summary>
    InterpreterMode = 0xE83B,
    /// <summary>Material glyph U+E179.</summary>
    Inventory = 0xE179,
    /// <summary>Material glyph U+E1A1.</summary>
    Inventory2 = 0xE1A1,
    /// <summary>Material glyph U+E891.</summary>
    InvertColors = 0xE891,
    /// <summary>Material glyph U+E0C4.</summary>
    InvertColorsOff = 0xE0C4,
    /// <summary>Material glyph U+E027.</summary>
    Ios = 0xE027,
    /// <summary>Material glyph U+E6B8.</summary>
    IosShare = 0xE6B8,
    /// <summary>Material glyph U+E583.</summary>
    Iron = 0xE583,
    /// <summary>Material glyph U+E9B5.</summary>
    JamboardKiosk = 0xE9B5,
    /// <summary>Material glyph U+F284.</summary>
    JapaneseCurry = 0xF284,
    /// <summary>Material glyph U+F283.</summary>
    JapaneseFlag = 0xF283,
    /// <summary>Material glyph U+EB7C.</summary>
    Javascript = 0xEB7C,
    /// <summary>Material glyph U+FFEDB.</summary>
    Jewelry = 0xFFEDB,
    /// <summary>Material glyph U+F84F.</summary>
    Join = 0xF84F,
    /// <summary>Material glyph U+EAF4.</summary>
    JoinInner = 0xEAF4,
    /// <summary>Material glyph U+EAF2.</summary>
    JoinLeft = 0xEAF2,
    /// <summary>Material glyph U+EAEA.</summary>
    JoinRight = 0xEAEA,
    /// <summary>Material glyph U+F5EE.</summary>
    Joystick = 0xF5EE,
    /// <summary>Material glyph U+F719.</summary>
    JumpToElement = 0xF719,
    /// <summary>Material glyph U+F23E.</summary>
    KanjiAlcohol = 0xF23E,
    /// <summary>Material glyph U+E50C.</summary>
    Kayaking = 0xE50C,
    /// <summary>Material glyph U+E842.</summary>
    KebabDining = 0xE842,
    /// <summary>Material glyph U+F027.</summary>
    Keep = 0xF027,
    /// <summary>Material glyph U+E6F9.</summary>
    KeepOff = 0xE6F9,
    /// <summary>Material glyph U+F56F.</summary>
    KeepPublic = 0xF56F,
    /// <summary>Material glyph U+E2B9.</summary>
    Kettle = 0xE2B9,
    /// <summary>Material glyph U+E73C.</summary>
    Key = 0xE73C,
    /// <summary>Material glyph U+EB84.</summary>
    KeyOff = 0xEB84,
    /// <summary>Material glyph U+F51A.</summary>
    KeyVertical = 0xF51A,
    /// <summary>Material glyph U+F199.</summary>
    KeyVisualizer = 0xF199,
    /// <summary>Material glyph U+E312.</summary>
    Keyboard = 0xE312,
    /// <summary>Material glyph U+F028.</summary>
    KeyboardAlt = 0xF028,
    /// <summary>Material glyph U+E313.</summary>
    KeyboardArrowDown = 0xE313,
    /// <summary>Material glyph U+E314.</summary>
    KeyboardArrowLeft = 0xE314,
    /// <summary>Material glyph U+E315.</summary>
    KeyboardArrowRight = 0xE315,
    /// <summary>Material glyph U+E316.</summary>
    KeyboardArrowUp = 0xE316,
    /// <summary>Material glyph U+E317.</summary>
    KeyboardBackspace = 0xE317,
    /// <summary>Material glyph U+E318.</summary>
    KeyboardCapslock = 0xE318,
    /// <summary>Material glyph U+F7DE.</summary>
    KeyboardCapslockBadge = 0xF7DE,
    /// <summary>Material glyph U+EAE7.</summary>
    KeyboardCommandKey = 0xEAE7,
    /// <summary>Material glyph U+EAE6.</summary>
    KeyboardControlKey = 0xEAE6,
    /// <summary>Material glyph U+EAD0.</summary>
    KeyboardDoubleArrowDown = 0xEAD0,
    /// <summary>Material glyph U+EAC3.</summary>
    KeyboardDoubleArrowLeft = 0xEAC3,
    /// <summary>Material glyph U+EAC9.</summary>
    KeyboardDoubleArrowRight = 0xEAC9,
    /// <summary>Material glyph U+EACF.</summary>
    KeyboardDoubleArrowUp = 0xEACF,
    /// <summary>Material glyph U+F7DD.</summary>
    KeyboardExternalInput = 0xF7DD,
    /// <summary>Material glyph U+F7DC.</summary>
    KeyboardFull = 0xF7DC,
    /// <summary>Material glyph U+E31A.</summary>
    KeyboardHide = 0xE31A,
    /// <summary>Material glyph U+F67B.</summary>
    KeyboardKeys = 0xF67B,
    /// <summary>Material glyph U+F492.</summary>
    KeyboardLock = 0xF492,
    /// <summary>Material glyph U+F491.</summary>
    KeyboardLockOff = 0xF491,
    /// <summary>Material glyph U+F67A.</summary>
    KeyboardOff = 0xF67A,
    /// <summary>Material glyph U+F7DB.</summary>
    KeyboardOnscreen = 0xF7DB,
    /// <summary>Material glyph U+EAE8.</summary>
    KeyboardOptionKey = 0xEAE8,
    /// <summary>Material glyph U+F7DA.</summary>
    KeyboardPreviousLanguage = 0xF7DA,
    /// <summary>Material glyph U+E31B.</summary>
    KeyboardReturn = 0xE31B,
    /// <summary>Material glyph U+E31C.</summary>
    KeyboardTab = 0xE31C,
    /// <summary>Material glyph U+EC73.</summary>
    KeyboardTabRtl = 0xEC73,
    /// <summary>Material glyph U+E31D.</summary>
    KeyboardVoice = 0xE31D,
    /// <summary>Material glyph U+F526.</summary>
    KidStar = 0xF526,
    /// <summary>Material glyph U+EA45.</summary>
    KingBed = 0xEA45,
    /// <summary>Material glyph U+EB47.</summary>
    Kitchen = 0xEB47,
    /// <summary>Material glyph U+E50D.</summary>
    Kitesurfing = 0xE50D,
    /// <summary>Material glyph U+E103.</summary>
    LabPanel = 0xE103,
    /// <summary>Material glyph U+E104.</summary>
    LabProfile = 0xE104,
    /// <summary>Material glyph U+F80B.</summary>
    LabResearch = 0xF80B,
    /// <summary>Material glyph U+E893.</summary>
    Label = 0xE893,
    /// <summary>Material glyph U+E948.</summary>
    LabelImportant = 0xE948,
    /// <summary>Material glyph U+E9B6.</summary>
    LabelOff = 0xE9B6,
    /// <summary>Material glyph U+E105.</summary>
    Labs = 0xE105,
    /// <summary>Material glyph U+EB2F.</summary>
    Lan = 0xEB2F,
    /// <summary>Material glyph U+E564.</summary>
    Landscape = 0xE564,
    /// <summary>Material glyph U+F4C4.</summary>
    Landscape2 = 0xF4C4,
    /// <summary>Material glyph U+F310.</summary>
    Landscape2Edit = 0xF310,
    /// <summary>Material glyph U+F4C3.</summary>
    Landscape2Off = 0xF4C3,
    /// <summary>Material glyph U+EBD7.</summary>
    Landslide = 0xEBD7,
    /// <summary>Material glyph U+EA07.</summary>
    Language = 0xEA07,
    /// <summary>Material glyph U+F766.</summary>
    LanguageChineseArray = 0xF766,
    /// <summary>Material glyph U+F765.</summary>
    LanguageChineseCangjie = 0xF765,
    /// <summary>Material glyph U+F764.</summary>
    LanguageChineseDayi = 0xF764,
    /// <summary>Material glyph U+F763.</summary>
    LanguageChinesePinyin = 0xF763,
    /// <summary>Material glyph U+F762.</summary>
    LanguageChineseQuick = 0xF762,
    /// <summary>Material glyph U+F761.</summary>
    LanguageChineseWubi = 0xF761,
    /// <summary>Material glyph U+F760.</summary>
    LanguageFrench = 0xF760,
    /// <summary>Material glyph U+F75F.</summary>
    LanguageGbEnglish = 0xF75F,
    /// <summary>Material glyph U+F75E.</summary>
    LanguageInternational = 0xF75E,
    /// <summary>Material glyph U+F513.</summary>
    LanguageJapaneseKana = 0xF513,
    /// <summary>Material glyph U+F75D.</summary>
    LanguageKoreanLatin = 0xF75D,
    /// <summary>Material glyph U+F75C.</summary>
    LanguagePinyin = 0xF75C,
    /// <summary>Material glyph U+F5E9.</summary>
    LanguageSpanish = 0xF5E9,
    /// <summary>Material glyph U+F759.</summary>
    LanguageUs = 0xF759,
    /// <summary>Material glyph U+F75B.</summary>
    LanguageUsColemak = 0xF75B,
    /// <summary>Material glyph U+F75A.</summary>
    LanguageUsDvorak = 0xF75A,
    /// <summary>Material glyph U+F6B9.</summary>
    Laps = 0xF6B9,
    /// <summary>Material glyph U+F3CD.</summary>
    LaptopCar = 0xF3CD,
    /// <summary>Material glyph U+E31F.</summary>
    LaptopChromebook = 0xE31F,
    /// <summary>Material glyph U+E320.</summary>
    LaptopMac = 0xE320,
    /// <summary>Material glyph U+E321.</summary>
    LaptopWindows = 0xE321,
    /// <summary>Material glyph U+EB03.</summary>
    LassoSelect = 0xEB03,
    /// <summary>Material glyph U+E5DD.</summary>
    LastPage = 0xE5DD,
    /// <summary>Material glyph U+E89E.</summary>
    Launch = 0xE89E,
    /// <summary>Material glyph U+E2A8.</summary>
    Laundry = 0xE2A8,
    /// <summary>Material glyph U+E53B.</summary>
    Layers = 0xE53B,
    /// <summary>Material glyph U+E53C.</summary>
    LayersClear = 0xE53C,
    /// <summary>Material glyph U+E106.</summary>
    Lda = 0xE106,
    /// <summary>Material glyph U+F20C.</summary>
    Leaderboard = 0xF20C,
    /// <summary>Material glyph U+E3F8.</summary>
    LeakAdd = 0xE3F8,
    /// <summary>Material glyph U+E3F9.</summary>
    LeakRemove = 0xE3F9,
    /// <summary>Material glyph U+F718.</summary>
    LeftClick = 0xF718,
    /// <summary>Material glyph U+F717.</summary>
    LeftPanelClose = 0xF717,
    /// <summary>Material glyph U+F716.</summary>
    LeftPanelOpen = 0xF716,
    /// <summary>Material glyph U+F11B.</summary>
    LegendToggle = 0xF11B,
    /// <summary>Material glyph U+F029.</summary>
    LensBlur = 0xF029,
    /// <summary>Material glyph U+F758.</summary>
    LetterSwitch = 0xF758,
    /// <summary>Material glyph U+E03C.</summary>
    LibraryAdd = 0xE03C,
    /// <summary>Material glyph U+E9B7.</summary>
    LibraryAddCheck = 0xE9B7,
    /// <summary>Material glyph U+E02F.</summary>
    LibraryBooks = 0xE02F,
    /// <summary>Material glyph U+E030.</summary>
    LibraryMusic = 0xE030,
    /// <summary>Material glyph U+EB04.</summary>
    License = 0xEB04,
    /// <summary>Material glyph U+EFA3.</summary>
    LiftToTalk = 0xEFA3,
    /// <summary>Material glyph U+F02A.</summary>
    Light = 0xF02A,
    /// <summary>Material glyph U+E28B.</summary>
    LightGroup = 0xE28B,
    /// <summary>Material glyph U+FFF76.</summary>
    LightGroup2 = 0xFFF76,
    /// <summary>Material glyph U+E518.</summary>
    LightMode = 0xE518,
    /// <summary>Material glyph U+FFF00.</summary>
    LightModeAuto = 0xFFF00,
    /// <summary>Material glyph U+E9B8.</summary>
    LightOff = 0xE9B8,
    /// <summary>Material glyph U+E90F.</summary>
    Lightbulb = 0xE90F,
    /// <summary>Material glyph U+F3E3.</summary>
    Lightbulb2 = 0xF3E3,
    /// <summary>Material glyph U+EBFE.</summary>
    LightbulbCircle = 0xEBFE,
    /// <summary>Material glyph U+EFA4.</summary>
    LightningStand = 0xEFA4,
    /// <summary>Material glyph U+FFF75.</summary>
    Lightstrip = 0xFFF75,
    /// <summary>Material glyph U+EA9A.</summary>
    LineAxis = 0xEA9A,
    /// <summary>Material glyph U+F757.</summary>
    LineCurve = 0xF757,
    /// <summary>Material glyph U+F826.</summary>
    LineEnd = 0xF826,
    /// <summary>Material glyph U+F81D.</summary>
    LineEndArrow = 0xF81D,
    /// <summary>Material glyph U+F81C.</summary>
    LineEndArrowNotch = 0xF81C,
    /// <summary>Material glyph U+F81B.</summary>
    LineEndCircle = 0xF81B,
    /// <summary>Material glyph U+F81A.</summary>
    LineEndDiamond = 0xF81A,
    /// <summary>Material glyph U+F819.</summary>
    LineEndSquare = 0xF819,
    /// <summary>Material glyph U+F825.</summary>
    LineStart = 0xF825,
    /// <summary>Material glyph U+F818.</summary>
    LineStartArrow = 0xF818,
    /// <summary>Material glyph U+F817.</summary>
    LineStartArrowNotch = 0xF817,
    /// <summary>Material glyph U+F816.</summary>
    LineStartCircle = 0xF816,
    /// <summary>Material glyph U+F815.</summary>
    LineStartDiamond = 0xF815,
    /// <summary>Material glyph U+F814.</summary>
    LineStartSquare = 0xF814,
    /// <summary>Material glyph U+E919.</summary>
    LineStyle = 0xE919,
    /// <summary>Material glyph U+E91A.</summary>
    LineWeight = 0xE91A,
    /// <summary>Material glyph U+E260.</summary>
    LinearScale = 0xE260,
    /// <summary>Material glyph U+FFFB5.</summary>
    Link2 = 0xFFFB5,
    /// <summary>Material glyph U+E16F.</summary>
    LinkOff = 0xE16F,
    /// <summary>Material glyph U+E438.</summary>
    LinkedCamera = 0xE438,
    /// <summary>Material glyph U+F535.</summary>
    LinkedServices = 0xF535,
    /// <summary>Material glyph U+EEB2.</summary>
    Lips = 0xEEB2,
    /// <summary>Material glyph U+EA60.</summary>
    Liquor = 0xEA60,
    /// <summary>Material glyph U+E896.</summary>
    List = 0xE896,
    /// <summary>Material glyph U+FFECA.</summary>
    List2 = 0xFFECA,
    /// <summary>Material glyph U+E0EE.</summary>
    ListAlt = 0xE0EE,
    /// <summary>Material glyph U+F756.</summary>
    ListAltAdd = 0xF756,
    /// <summary>Material glyph U+F3DE.</summary>
    ListAltCheck = 0xF3DE,
    /// <summary>Material glyph U+FFF33.</summary>
    ListArrow = 0xFFF33,
    /// <summary>Material glyph U+E9B9.</summary>
    Lists = 0xE9B9,
    /// <summary>Material glyph U+E0C6.</summary>
    LiveHelp = 0xE0C6,
    /// <summary>Material glyph U+E63A.</summary>
    LiveTv = 0xE63A,
    /// <summary>Material glyph U+F02B.</summary>
    Living = 0xF02B,
    /// <summary>Material glyph U+E553.</summary>
    LocalActivity = 0xE553,
    /// <summary>Material glyph U+E53E.</summary>
    LocalAtm = 0xE53E,
    /// <summary>Material glyph U+E540.</summary>
    LocalBar = 0xE540,
    /// <summary>Material glyph U+E542.</summary>
    LocalCarWash = 0xE542,
    /// <summary>Material glyph U+E543.</summary>
    LocalConvenienceStore = 0xE543,
    /// <summary>Material glyph U+E561.</summary>
    LocalDining = 0xE561,
    /// <summary>Material glyph U+E544.</summary>
    LocalDrink = 0xE544,
    /// <summary>Material glyph U+EF55.</summary>
    LocalFireDepartment = 0xEF55,
    /// <summary>Material glyph U+E545.</summary>
    LocalFlorist = 0xE545,
    /// <summary>Material glyph U+E546.</summary>
    LocalGasStation = 0xE546,
    /// <summary>Material glyph U+E8CC.</summary>
    LocalGroceryStore = 0xE8CC,
    /// <summary>Material glyph U+E548.</summary>
    LocalHospital = 0xE548,
    /// <summary>Material glyph U+E54A.</summary>
    LocalLaundryService = 0xE54A,
    /// <summary>Material glyph U+E54B.</summary>
    LocalLibrary = 0xE54B,
    /// <summary>Material glyph U+E54C.</summary>
    LocalMall = 0xE54C,
    /// <summary>Material glyph U+E8DA.</summary>
    LocalMovies = 0xE8DA,
    /// <summary>Material glyph U+F05B.</summary>
    LocalOffer = 0xF05B,
    /// <summary>Material glyph U+E54F.</summary>
    LocalParking = 0xE54F,
    /// <summary>Material glyph U+E550.</summary>
    LocalPharmacy = 0xE550,
    /// <summary>Material glyph U+E552.</summary>
    LocalPizza = 0xE552,
    /// <summary>Material glyph U+EF56.</summary>
    LocalPolice = 0xEF56,
    /// <summary>Material glyph U+E554.</summary>
    LocalPostOffice = 0xE554,
    /// <summary>Material glyph U+E8AD.</summary>
    LocalPrintshop = 0xE8AD,
    /// <summary>Material glyph U+E557.</summary>
    LocalSee = 0xE557,
    /// <summary>Material glyph U+E558.</summary>
    LocalShipping = 0xE558,
    /// <summary>Material glyph U+E559.</summary>
    LocalTaxi = 0xE559,
    /// <summary>Material glyph U+F14F.</summary>
    LocationAutomation = 0xF14F,
    /// <summary>Material glyph U+F150.</summary>
    LocationAway = 0xF150,
    /// <summary>Material glyph U+F850.</summary>
    LocationChip = 0xF850,
    /// <summary>Material glyph U+E7F1.</summary>
    LocationCity = 0xE7F1,
    /// <summary>Material glyph U+F152.</summary>
    LocationHome = 0xF152,
    /// <summary>Material glyph U+E0C7.</summary>
    LocationOff = 0xE0C7,
    /// <summary>Material glyph U+F8C1.</summary>
    LocatorTag = 0xF8C1,
    /// <summary>Material glyph U+EF57.</summary>
    LockClock = 0xEF57,
    /// <summary>Material glyph U+E898.</summary>
    LockOpen = 0xE898,
    /// <summary>Material glyph U+F361.</summary>
    LockOpenCircle = 0xF361,
    /// <summary>Material glyph U+F656.</summary>
    LockOpenRight = 0xF656,
    /// <summary>Material glyph U+F8F3.</summary>
    LockPerson = 0xF8F3,
    /// <summary>Material glyph U+EADE.</summary>
    LockReset = 0xEADE,
    /// <summary>Material glyph U+EA77.</summary>
    Login = 0xEA77,
    /// <summary>Material glyph U+EAD6.</summary>
    LogoDev = 0xEAD6,
    /// <summary>Material glyph U+E9BA.</summary>
    Logout = 0xE9BA,
    /// <summary>Material glyph U+E3FC.</summary>
    Looks = 0xE3FC,
    /// <summary>Material glyph U+FFE97.</summary>
    Looks0 = 0xFFE97,
    /// <summary>Material glyph U+E3FB.</summary>
    Looks3 = 0xE3FB,
    /// <summary>Material glyph U+E3FD.</summary>
    Looks4 = 0xE3FD,
    /// <summary>Material glyph U+E3FE.</summary>
    Looks5 = 0xE3FE,
    /// <summary>Material glyph U+E3FF.</summary>
    Looks6 = 0xE3FF,
    /// <summary>Material glyph U+FFE9A.</summary>
    Looks7 = 0xFFE9A,
    /// <summary>Material glyph U+FFE99.</summary>
    Looks8 = 0xFFE99,
    /// <summary>Material glyph U+FFE98.</summary>
    Looks9 = 0xFFE98,
    /// <summary>Material glyph U+E400.</summary>
    LooksOne = 0xE400,
    /// <summary>Material glyph U+E401.</summary>
    LooksTwo = 0xE401,
    /// <summary>Material glyph U+E402.</summary>
    Loupe = 0xE402,
    /// <summary>Material glyph U+F79B.</summary>
    LowDensity = 0xF79B,
    /// <summary>Material glyph U+E16D.</summary>
    LowPriority = 0xE16D,
    /// <summary>Material glyph U+F48A.</summary>
    Lowercase = 0xF48A,
    /// <summary>Material glyph U+E89A.</summary>
    Loyalty = 0xE89A,
    /// <summary>Material glyph U+F02C.</summary>
    LteMobiledata = 0xF02C,
    /// <summary>Material glyph U+F7D9.</summary>
    LteMobiledataBadge = 0xF7D9,
    /// <summary>Material glyph U+F02D.</summary>
    LtePlusMobiledata = 0xF02D,
    /// <summary>Material glyph U+F7D8.</summary>
    LtePlusMobiledataBadge = 0xF7D8,
    /// <summary>Material glyph U+F235.</summary>
    Luggage = 0xF235,
    /// <summary>Material glyph U+EA61.</summary>
    LunchDining = 0xEA61,
    /// <summary>Material glyph U+EC0B.</summary>
    Lyrics = 0xEC0B,
    /// <summary>Material glyph U+F6F2.</summary>
    MacroAuto = 0xF6F2,
    /// <summary>Material glyph U+F8D2.</summary>
    MacroOff = 0xF8D2,
    /// <summary>Material glyph U+F136.</summary>
    MagicButton = 0xF136,
    /// <summary>Material glyph U+F7F4.</summary>
    MagicExchange = 0xF7F4,
    /// <summary>Material glyph U+F7D7.</summary>
    MagicTether = 0xF7D7,
    /// <summary>Material glyph U+F83D.</summary>
    MagnificationLarge = 0xF83D,
    /// <summary>Material glyph U+F83C.</summary>
    MagnificationSmall = 0xF83C,
    /// <summary>Material glyph U+F7D6.</summary>
    MagnifyDocked = 0xF7D6,
    /// <summary>Material glyph U+F7D5.</summary>
    MagnifyFullscreen = 0xF7D5,
    /// <summary>Material glyph U+EEF4.</summary>
    MailAsterisk = 0xEEF4,
    /// <summary>Material glyph U+EC0A.</summary>
    MailLock = 0xEC0A,
    /// <summary>Material glyph U+F48B.</summary>
    MailOff = 0xF48B,
    /// <summary>Material glyph U+F249.</summary>
    MailShield = 0xF249,
    /// <summary>Material glyph U+E58E.</summary>
    Male = 0xE58E,
    /// <summary>Material glyph U+E4EB.</summary>
    Man = 0xE4EB,
    /// <summary>Material glyph U+F8E1.</summary>
    Man2 = 0xF8E1,
    /// <summary>Material glyph U+F8E2.</summary>
    Man3 = 0xF8E2,
    /// <summary>Material glyph U+F8E3.</summary>
    Man4 = 0xF8E3,
    /// <summary>Material glyph U+F02E.</summary>
    ManageAccounts = 0xF02E,
    /// <summary>Material glyph U+EBE7.</summary>
    ManageHistory = 0xEBE7,
    /// <summary>Material glyph U+F02F.</summary>
    ManageSearch = 0xF02F,
    /// <summary>Material glyph U+F5E3.</summary>
    Manga = 0xF5E3,
    /// <summary>Material glyph U+E726.</summary>
    Manufacturing = 0xE726,
    /// <summary>Material glyph U+E55B.</summary>
    Map = 0xE55B,
    /// <summary>Material glyph U+F298.</summary>
    MapPinHeart = 0xF298,
    /// <summary>Material glyph U+F297.</summary>
    MapPinReview = 0xF297,
    /// <summary>Material glyph U+F3CA.</summary>
    MapSearch = 0xF3CA,
    /// <summary>Material glyph U+EF58.</summary>
    MapsUgc = 0xEF58,
    /// <summary>Material glyph U+E9BB.</summary>
    Margin = 0xE9BB,
    /// <summary>Material glyph U+E9BC.</summary>
    MarkAsUnread = 0xE9BC,
    /// <summary>Material glyph U+F18B.</summary>
    MarkChatRead = 0xF18B,
    /// <summary>Material glyph U+F189.</summary>
    MarkChatUnread = 0xF189,
    /// <summary>Material glyph U+F18C.</summary>
    MarkEmailRead = 0xF18C,
    /// <summary>Material glyph U+F18A.</summary>
    MarkEmailUnread = 0xF18A,
    /// <summary>Material glyph U+EB9D.</summary>
    MarkUnreadChatAlt = 0xEB9D,
    /// <summary>Material glyph U+F552.</summary>
    Markdown = 0xF552,
    /// <summary>Material glyph U+FFEA0.</summary>
    MarkdownConvert = 0xFFEA0,
    /// <summary>Material glyph U+F553.</summary>
    MarkdownCopy = 0xF553,
    /// <summary>Material glyph U+FFE9F.</summary>
    MarkdownDocument = 0xFFE9F,
    /// <summary>Material glyph U+F554.</summary>
    MarkdownPaste = 0xF554,
    /// <summary>Material glyph U+E89B.</summary>
    MarkunreadMailbox = 0xE89B,
    /// <summary>Material glyph U+E72E.</summary>
    MaskedTransitions = 0xE72E,
    /// <summary>Material glyph U+F42B.</summary>
    MaskedTransitionsAdd = 0xF42B,
    /// <summary>Material glyph U+F218.</summary>
    Masks = 0xF218,
    /// <summary>Material glyph U+F2C2.</summary>
    Massage = 0xF2C2,
    /// <summary>Material glyph U+F6F1.</summary>
    MatchCase = 0xF6F1,
    /// <summary>Material glyph U+F36F.</summary>
    MatchCaseOff = 0xF36F,
    /// <summary>Material glyph U+F6F0.</summary>
    MatchWord = 0xF6F0,
    /// <summary>Material glyph U+E907.</summary>
    Matter = 0xE907,
    /// <summary>Material glyph U+E930.</summary>
    Maximize = 0xE930,
    /// <summary>Material glyph U+F23D.</summary>
    MealDinner = 0xF23D,
    /// <summary>Material glyph U+F23C.</summary>
    MealLunch = 0xF23C,
    /// <summary>Material glyph U+F6AF.</summary>
    MeasuringTape = 0xF6AF,
    /// <summary>Material glyph U+F031.</summary>
    MediaBluetoothOff = 0xF031,
    /// <summary>Material glyph U+F032.</summary>
    MediaBluetoothOn = 0xF032,
    /// <summary>Material glyph U+F83F.</summary>
    MediaLink = 0xF83F,
    /// <summary>Material glyph U+F4F2.</summary>
    MediaOutput = 0xF4F2,
    /// <summary>Material glyph U+F4F3.</summary>
    MediaOutputOff = 0xF4F3,
    /// <summary>Material glyph U+EFA7.</summary>
    Mediation = 0xEFA7,
    /// <summary>Material glyph U+EBED.</summary>
    MedicalInformation = 0xEBED,
    /// <summary>Material glyph U+F80A.</summary>
    MedicalMask = 0xF80A,
    /// <summary>Material glyph U+F109.</summary>
    MedicalServices = 0xF109,
    /// <summary>Material glyph U+F033.</summary>
    Medication = 0xF033,
    /// <summary>Material glyph U+EA87.</summary>
    MedicationLiquid = 0xEA87,
    /// <summary>Material glyph U+EB4F.</summary>
    MeetingRoom = 0xEB4F,
    /// <summary>Material glyph U+E322.</summary>
    Memory = 0xE322,
    /// <summary>Material glyph U+F7A3.</summary>
    MemoryAlt = 0xF7A3,
    /// <summary>Material glyph U+F6E1.</summary>
    MenstrualHealth = 0xF6E1,
    /// <summary>Material glyph U+E5D2.</summary>
    Menu = 0xE5D2,
    /// <summary>Material glyph U+EA19.</summary>
    MenuBook = 0xEA19,
    /// <summary>Material glyph U+F291.</summary>
    MenuBook2 = 0xF291,
    /// <summary>Material glyph U+E9BD.</summary>
    MenuOpen = 0xE9BD,
    /// <summary>Material glyph U+EB98.</summary>
    Merge = 0xEB98,
    /// <summary>Material glyph U+E252.</summary>
    MergeType = 0xE252,
    /// <summary>Material glyph U+E10B.</summary>
    Metabolism = 0xE10B,
    /// <summary>Material glyph U+F474.</summary>
    Metro = 0xF474,
    /// <summary>Material glyph U+F11D.</summary>
    MfgNestYaleLock = 0xF11D,
    /// <summary>Material glyph U+F392.</summary>
    MicAlert = 0xF392,
    /// <summary>Material glyph U+F5D1.</summary>
    MicDouble = 0xF5D1,
    /// <summary>Material glyph U+EF59.</summary>
    MicExternalOff = 0xEF59,
    /// <summary>Material glyph U+EF5A.</summary>
    MicExternalOn = 0xEF5A,
    /// <summary>Material glyph U+EEBA.</summary>
    MicGear = 0xEEBA,
    /// <summary>Material glyph U+E02B.</summary>
    MicOff = 0xE02B,
    /// <summary>Material glyph U+E10C.</summary>
    Microbiology = 0xE10C,
    /// <summary>Material glyph U+F204.</summary>
    Microwave = 0xF204,
    /// <summary>Material glyph U+E847.</summary>
    MicrowaveGen = 0xE847,
    /// <summary>Material glyph U+EA3F.</summary>
    MilitaryTech = 0xEA3F,
    /// <summary>Material glyph U+E9BE.</summary>
    Mimo = 0xE9BE,
    /// <summary>Material glyph U+E9BF.</summary>
    MimoDisconnect = 0xE9BF,
    /// <summary>Material glyph U+F6E0.</summary>
    Mindfulness = 0xF6E0,
    /// <summary>Material glyph U+E931.</summary>
    Minimize = 0xE931,
    /// <summary>Material glyph U+EBF1.</summary>
    MinorCrash = 0xEBF1,
    /// <summary>Material glyph U+EFA9.</summary>
    Mintmark = 0xEFA9,
    /// <summary>Material glyph U+F0CE.</summary>
    MissedVideoCall = 0xF0CE,
    /// <summary>Material glyph U+E701.</summary>
    MissingController = 0xE701,
    /// <summary>Material glyph U+E188.</summary>
    Mist = 0xE188,
    /// <summary>Material glyph U+F547.</summary>
    Mitre = 0xF547,
    /// <summary>Material glyph U+E4C8.</summary>
    MixtureMed = 0xE4C8,
    /// <summary>Material glyph U+E618.</summary>
    Mms = 0xE618,
    /// <summary>Material glyph U+E7BA.</summary>
    Mobile = 0xE7BA,
    /// <summary>Material glyph U+F2DB.</summary>
    Mobile2 = 0xF2DB,
    /// <summary>Material glyph U+F2DA.</summary>
    Mobile3 = 0xF2DA,
    /// <summary>Material glyph U+F2D3.</summary>
    MobileAlert = 0xF2D3,
    /// <summary>Material glyph U+F2D2.</summary>
    MobileArrowRight = 0xF2D2,
    /// <summary>Material glyph U+F44E.</summary>
    MobileCamera = 0xF44E,
    /// <summary>Material glyph U+F2EA.</summary>
    MobileCancel = 0xF2EA,
    /// <summary>Material glyph U+F2CC.</summary>
    MobileCast = 0xF2CC,
    /// <summary>Material glyph U+F79F.</summary>
    MobileChat = 0xF79F,
    /// <summary>Material glyph U+F073.</summary>
    MobileCheck = 0xF073,
    /// <summary>Material glyph U+F2D0.</summary>
    MobileDots = 0xF2D0,
    /// <summary>Material glyph U+F323.</summary>
    MobileHand = 0xF323,
    /// <summary>Material glyph U+F313.</summary>
    MobileHandLeft = 0xF313,
    /// <summary>Material glyph U+F312.</summary>
    MobileHandLeftOff = 0xF312,
    /// <summary>Material glyph U+F314.</summary>
    MobileHandOff = 0xF314,
    /// <summary>Material glyph U+F2DC.</summary>
    MobileInfo = 0xF2DC,
    /// <summary>Material glyph U+ED3E.</summary>
    MobileLandscape = 0xED3E,
    /// <summary>Material glyph U+F2BF.</summary>
    MobileLayout = 0xF2BF,
    /// <summary>Material glyph U+F2D8.</summary>
    MobileLockLandscape = 0xF2D8,
    /// <summary>Material glyph U+F2BE.</summary>
    MobileLockPortrait = 0xF2BE,
    /// <summary>Material glyph U+F322.</summary>
    MobileLoupe = 0xF322,
    /// <summary>Material glyph U+F2D1.</summary>
    MobileMenu = 0xF2D1,
    /// <summary>Material glyph U+E201.</summary>
    MobileOff = 0xE201,
    /// <summary>Material glyph U+F2D5.</summary>
    MobileRotate = 0xF2D5,
    /// <summary>Material glyph U+F2D6.</summary>
    MobileRotateLock = 0xF2D6,
    /// <summary>Material glyph U+F321.</summary>
    MobileScreensaver = 0xF321,
    /// <summary>Material glyph U+F2DE.</summary>
    MobileShareStack = 0xF2DE,
    /// <summary>Material glyph U+F2E8.</summary>
    MobileSound = 0xF2E8,
    /// <summary>Material glyph U+F318.</summary>
    MobileSound2 = 0xF318,
    /// <summary>Material glyph U+F7AA.</summary>
    MobileSoundOff = 0xF7AA,
    /// <summary>Material glyph U+F320.</summary>
    MobileSpeaker = 0xF320,
    /// <summary>Material glyph U+FFEB2.</summary>
    MobileTap = 0xFFEB2,
    /// <summary>Material glyph U+F2A9.</summary>
    MobileTheft = 0xF2A9,
    /// <summary>Material glyph U+EEEA.</summary>
    MobileUnlock = 0xEEEA,
    /// <summary>Material glyph U+F2CB.</summary>
    MobileVibrate = 0xF2CB,
    /// <summary>Material glyph U+F2B0.</summary>
    MobileWrench = 0xF2B0,
    /// <summary>Material glyph U+FFFA3.</summary>
    MobiledataArrows = 0xFFFA3,
    /// <summary>Material glyph U+F034.</summary>
    MobiledataOff = 0xF034,
    /// <summary>Material glyph U+E253.</summary>
    ModeComment = 0xE253,
    /// <summary>Material glyph U+F166.</summary>
    ModeCool = 0xF166,
    /// <summary>Material glyph U+F167.</summary>
    ModeCoolOff = 0xF167,
    /// <summary>Material glyph U+F557.</summary>
    ModeDual = 0xF557,
    /// <summary>Material glyph U+F168.</summary>
    ModeFan = 0xF168,
    /// <summary>Material glyph U+FFFD0.</summary>
    ModeFan2 = 0xFFFD0,
    /// <summary>Material glyph U+EC17.</summary>
    ModeFanOff = 0xEC17,
    /// <summary>Material glyph U+F16A.</summary>
    ModeHeat = 0xF16A,
    /// <summary>Material glyph U+F16B.</summary>
    ModeHeatCool = 0xF16B,
    /// <summary>Material glyph U+F16D.</summary>
    ModeHeatOff = 0xF16D,
    /// <summary>Material glyph U+E7CE.</summary>
    ModeOfTravel = 0xE7CE,
    /// <summary>Material glyph U+F16F.</summary>
    ModeOffOn = 0xF16F,
    /// <summary>Material glyph U+F037.</summary>
    ModeStandby = 0xF037,
    /// <summary>Material glyph U+F0CF.</summary>
    ModelTraining = 0xF0CF,
    /// <summary>Material glyph U+F3AA.</summary>
    Modeling = 0xF3AA,
    /// <summary>Material glyph U+E263.</summary>
    MonetizationOn = 0xE263,
    /// <summary>Material glyph U+E57D.</summary>
    Money = 0xE57D,
    /// <summary>Material glyph U+F3EE.</summary>
    MoneyBag = 0xF3EE,
    /// <summary>Material glyph U+F038.</summary>
    MoneyOff = 0xF038,
    /// <summary>Material glyph U+F245.</summary>
    MoneyRange = 0xF245,
    /// <summary>Material glyph U+EF5B.</summary>
    Monitor = 0xEF5B,
    /// <summary>Material glyph U+EAA2.</summary>
    MonitorHeart = 0xEAA2,
    /// <summary>Material glyph U+F039.</summary>
    MonitorWeight = 0xF039,
    /// <summary>Material glyph U+F6DF.</summary>
    MonitorWeightGain = 0xF6DF,
    /// <summary>Material glyph U+F6DE.</summary>
    MonitorWeightLoss = 0xF6DE,
    /// <summary>Material glyph U+F190.</summary>
    Monitoring = 0xF190,
    /// <summary>Material glyph U+E403.</summary>
    MonochromePhotos = 0xE403,
    /// <summary>Material glyph U+F473.</summary>
    Monorail = 0xF473,
    /// <summary>Material glyph U+E7F3.</summary>
    MoodBad = 0xE7F3,
    /// <summary>Material glyph U+FFFB4.</summary>
    MoodHeart = 0xFFFB4,
    /// <summary>Material glyph U+F34F.</summary>
    MoonStars = 0xF34F,
    /// <summary>Material glyph U+E28D.</summary>
    Mop = 0xE28D,
    /// <summary>Material glyph U+F28B.</summary>
    MopedPackage = 0xF28B,
    /// <summary>Material glyph U+E619.</summary>
    More = 0xE619,
    /// <summary>Material glyph U+F196.</summary>
    MoreDown = 0xF196,
    /// <summary>Material glyph U+E5D3.</summary>
    MoreHoriz = 0xE5D3,
    /// <summary>Material glyph U+EA5D.</summary>
    MoreTime = 0xEA5D,
    /// <summary>Material glyph U+F197.</summary>
    MoreUp = 0xF197,
    /// <summary>Material glyph U+E5D4.</summary>
    MoreVert = 0xE5D4,
    /// <summary>Material glyph U+EAB2.</summary>
    Mosque = 0xEAB2,
    /// <summary>Material glyph U+F0D0.</summary>
    MotionBlur = 0xF0D0,
    /// <summary>Material glyph U+F842.</summary>
    MotionMode = 0xF842,
    /// <summary>Material glyph U+F03A.</summary>
    MotionPhotosAuto = 0xF03A,
    /// <summary>Material glyph U+E9C0.</summary>
    MotionPhotosOff = 0xE9C0,
    /// <summary>Material glyph U+E9C1.</summary>
    MotionPhotosOn = 0xE9C1,
    /// <summary>Material glyph U+F227.</summary>
    MotionPhotosPause = 0xF227,
    /// <summary>Material glyph U+F40B.</summary>
    MotionPlay = 0xF40B,
    /// <summary>Material glyph U+E792.</summary>
    MotionSensorActive = 0xE792,
    /// <summary>Material glyph U+E784.</summary>
    MotionSensorAlert = 0xE784,
    /// <summary>Material glyph U+E783.</summary>
    MotionSensorIdle = 0xE783,
    /// <summary>Material glyph U+E78E.</summary>
    MotionSensorUrgent = 0xE78E,
    /// <summary>Material glyph U+E91B.</summary>
    Motorcycle = 0xE91B,
    /// <summary>Material glyph U+F5E2.</summary>
    MountainFlag = 0xF5E2,
    /// <summary>Material glyph U+F282.</summary>
    MountainSteam = 0xF282,
    /// <summary>Material glyph U+E323.</summary>
    Mouse = 0xE323,
    /// <summary>Material glyph U+F490.</summary>
    MouseLock = 0xF490,
    /// <summary>Material glyph U+F48F.</summary>
    MouseLockOff = 0xF48F,
    /// <summary>Material glyph U+E740.</summary>
    Move = 0xE740,
    /// <summary>Material glyph U+EB61.</summary>
    MoveDown = 0xEB61,
    /// <summary>Material glyph U+F715.</summary>
    MoveGroup = 0xF715,
    /// <summary>Material glyph U+F1FF.</summary>
    MoveItem = 0xF1FF,
    /// <summary>Material glyph U+E741.</summary>
    MoveLocation = 0xE741,
    /// <summary>Material glyph U+F714.</summary>
    MoveSelectionDown = 0xF714,
    /// <summary>Material glyph U+F713.</summary>
    MoveSelectionLeft = 0xF713,
    /// <summary>Material glyph U+F712.</summary>
    MoveSelectionRight = 0xF712,
    /// <summary>Material glyph U+F711.</summary>
    MoveSelectionUp = 0xF711,
    /// <summary>Material glyph U+E168.</summary>
    MoveToInbox = 0xE168,
    /// <summary>Material glyph U+EB64.</summary>
    MoveUp = 0xEB64,
    /// <summary>Material glyph U+E594.</summary>
    MovedLocation = 0xE594,
    /// <summary>Material glyph U+E404.</summary>
    Movie = 0xE404,
    /// <summary>Material glyph U+F840.</summary>
    MovieEdit = 0xF840,
    /// <summary>Material glyph U+FFF7D.</summary>
    MovieEditOff = 0xFFF7D,
    /// <summary>Material glyph U+E43A.</summary>
    MovieFilter = 0xE43A,
    /// <summary>Material glyph U+E02D.</summary>
    MovieInfo = 0xE02D,
    /// <summary>Material glyph U+F499.</summary>
    MovieOff = 0xF499,
    /// <summary>Material glyph U+F2A3.</summary>
    MovieSpeaker = 0xF2A3,
    /// <summary>Material glyph U+E501.</summary>
    Moving = 0xE501,
    /// <summary>Material glyph U+E73D.</summary>
    MovingBeds = 0xE73D,
    /// <summary>Material glyph U+E73E.</summary>
    MovingMinistry = 0xE73E,
    /// <summary>Material glyph U+E9C3.</summary>
    Mp = 0xE9C3,
    /// <summary>Material glyph U+E293.</summary>
    Multicooker = 0xE293,
    /// <summary>Material glyph U+E6DF.</summary>
    MultilineChart = 0xE6DF,
    /// <summary>Material glyph U+F41B.</summary>
    MultimodalHandEye = 0xF41B,
    /// <summary>Material glyph U+EFAB.</summary>
    MultipleAirports = 0xEFAB,
    /// <summary>Material glyph U+F1B9.</summary>
    MultipleStop = 0xF1B9,
    /// <summary>Material glyph U+EA36.</summary>
    Museum = 0xEA36,
    /// <summary>Material glyph U+EB1A.</summary>
    MusicCast = 0xEB1A,
    /// <summary>Material glyph U+F2C1.</summary>
    MusicHistory = 0xF2C1,
    /// <summary>Material glyph U+FFFD8.</summary>
    MusicNote2 = 0xFFFD8,
    /// <summary>Material glyph U+F391.</summary>
    MusicNoteAdd = 0xF391,
    /// <summary>Material glyph U+E440.</summary>
    MusicOff = 0xE440,
    /// <summary>Material glyph U+E063.</summary>
    MusicVideo = 0xE063,
    /// <summary>Material glyph U+F5E1.</summary>
    Mystery = 0xF5E1,
    /// <summary>Material glyph U+EF5C.</summary>
    Nat = 0xEF5C,
    /// <summary>Material glyph U+E406.</summary>
    Nature = 0xE406,
    /// <summary>Material glyph U+E407.</summary>
    NaturePeople = 0xE407,
    /// <summary>Material glyph U+E55D.</summary>
    Navigation = 0xE55D,
    /// <summary>Material glyph U+E569.</summary>
    NearMe = 0xE569,
    /// <summary>Material glyph U+F1EF.</summary>
    NearMeDisabled = 0xF1EF,
    /// <summary>Material glyph U+E6B7.</summary>
    Nearby = 0xE6B7,
    /// <summary>Material glyph U+F03B.</summary>
    NearbyError = 0xF03B,
    /// <summary>Material glyph U+F03C.</summary>
    NearbyOff = 0xF03C,
    /// <summary>Material glyph U+E10D.</summary>
    Nephrology = 0xE10D,
    /// <summary>Material glyph U+EBBF.</summary>
    NestAudio = 0xEBBF,
    /// <summary>Material glyph U+F8B7.</summary>
    NestCamFloodlight = 0xF8B7,
    /// <summary>Material glyph U+F11E.</summary>
    NestCamIndoor = 0xF11E,
    /// <summary>Material glyph U+F11F.</summary>
    NestCamIq = 0xF11F,
    /// <summary>Material glyph U+F120.</summary>
    NestCamIqOutdoor = 0xF120,
    /// <summary>Material glyph U+F8B8.</summary>
    NestCamMagnetMount = 0xF8B8,
    /// <summary>Material glyph U+F121.</summary>
    NestCamOutdoor = 0xF121,
    /// <summary>Material glyph U+F8B9.</summary>
    NestCamStand = 0xF8B9,
    /// <summary>Material glyph U+F8BA.</summary>
    NestCamWallMount = 0xF8BA,
    /// <summary>Material glyph U+EC16.</summary>
    NestCamWiredStand = 0xEC16,
    /// <summary>Material glyph U+F8BB.</summary>
    NestClockFarsightAnalog = 0xF8BB,
    /// <summary>Material glyph U+F8BC.</summary>
    NestClockFarsightDigital = 0xF8BC,
    /// <summary>Material glyph U+F122.</summary>
    NestConnect = 0xF122,
    /// <summary>Material glyph U+F123.</summary>
    NestDetect = 0xF123,
    /// <summary>Material glyph U+F124.</summary>
    NestDisplay = 0xF124,
    /// <summary>Material glyph U+F125.</summary>
    NestDisplayMax = 0xF125,
    /// <summary>Material glyph U+F8BD.</summary>
    NestDoorbellVisitor = 0xF8BD,
    /// <summary>Material glyph U+F8BE.</summary>
    NestEcoLeaf = 0xF8BE,
    /// <summary>Material glyph U+F27D.</summary>
    NestFarsightCool = 0xF27D,
    /// <summary>Material glyph U+F27C.</summary>
    NestFarsightDual = 0xF27C,
    /// <summary>Material glyph U+F27B.</summary>
    NestFarsightEco = 0xF27B,
    /// <summary>Material glyph U+F27A.</summary>
    NestFarsightHeat = 0xF27A,
    /// <summary>Material glyph U+F279.</summary>
    NestFarsightSeasonal = 0xF279,
    /// <summary>Material glyph U+F8BF.</summary>
    NestFarsightWeather = 0xF8BF,
    /// <summary>Material glyph U+F8C0.</summary>
    NestFoundSavings = 0xF8C0,
    /// <summary>Material glyph U+F126.</summary>
    NestHeatLinkE = 0xF126,
    /// <summary>Material glyph U+F127.</summary>
    NestHeatLinkGen3 = 0xF127,
    /// <summary>Material glyph U+E82C.</summary>
    NestHelloDoorbell = 0xE82C,
    /// <summary>Material glyph U+E789.</summary>
    NestMini = 0xE789,
    /// <summary>Material glyph U+F8C2.</summary>
    NestMultiRoom = 0xF8C2,
    /// <summary>Material glyph U+E68E.</summary>
    NestProtect = 0xE68E,
    /// <summary>Material glyph U+F12A.</summary>
    NestRemoteComfortSensor = 0xF12A,
    /// <summary>Material glyph U+F12B.</summary>
    NestSecureAlarm = 0xF12B,
    /// <summary>Material glyph U+F8C3.</summary>
    NestSunblock = 0xF8C3,
    /// <summary>Material glyph U+E68F.</summary>
    NestThermostat = 0xE68F,
    /// <summary>Material glyph U+F12D.</summary>
    NestThermostatEEu = 0xF12D,
    /// <summary>Material glyph U+F12E.</summary>
    NestThermostatGen3 = 0xF12E,
    /// <summary>Material glyph U+F12F.</summary>
    NestThermostatSensor = 0xF12F,
    /// <summary>Material glyph U+F130.</summary>
    NestThermostatSensorEu = 0xF130,
    /// <summary>Material glyph U+F131.</summary>
    NestThermostatZirconiumEu = 0xF131,
    /// <summary>Material glyph U+F8C4.</summary>
    NestTrueRadiant = 0xF8C4,
    /// <summary>Material glyph U+F8C5.</summary>
    NestWakeOnApproach = 0xF8C5,
    /// <summary>Material glyph U+F8C6.</summary>
    NestWakeOnPress = 0xF8C6,
    /// <summary>Material glyph U+F132.</summary>
    NestWifiGale = 0xF132,
    /// <summary>Material glyph U+F133.</summary>
    NestWifiMistral = 0xF133,
    /// <summary>Material glyph U+F134.</summary>
    NestWifiPoint = 0xF134,
    /// <summary>Material glyph U+F56B.</summary>
    NestWifiPro = 0xF56B,
    /// <summary>Material glyph U+F56A.</summary>
    NestWifiPro2 = 0xF56A,
    /// <summary>Material glyph U+E1B9.</summary>
    NetworkCell = 0xE1B9,
    /// <summary>Material glyph U+E640.</summary>
    NetworkCheck = 0xE640,
    /// <summary>Material glyph U+F371.</summary>
    NetworkIntelNode = 0xF371,
    /// <summary>Material glyph U+EFAC.</summary>
    NetworkIntelligence = 0xEFAC,
    /// <summary>Material glyph U+F5F6.</summary>
    NetworkIntelligenceHistory = 0xF5F6,
    /// <summary>Material glyph U+F5F5.</summary>
    NetworkIntelligenceUpdate = 0xF5F5,
    /// <summary>Material glyph U+E61A.</summary>
    NetworkLocked = 0xE61A,
    /// <summary>Material glyph U+F7AB.</summary>
    NetworkManage = 0xF7AB,
    /// <summary>Material glyph U+F56E.</summary>
    NetworkNode = 0xF56E,
    /// <summary>Material glyph U+EBCA.</summary>
    NetworkPing = 0xEBCA,
    /// <summary>Material glyph U+E1BA.</summary>
    NetworkWifi = 0xE1BA,
    /// <summary>Material glyph U+EBE4.</summary>
    NetworkWifi1Bar = 0xEBE4,
    /// <summary>Material glyph U+F58F.</summary>
    NetworkWifi1BarLocked = 0xF58F,
    /// <summary>Material glyph U+EBD6.</summary>
    NetworkWifi2Bar = 0xEBD6,
    /// <summary>Material glyph U+F58E.</summary>
    NetworkWifi2BarLocked = 0xF58E,
    /// <summary>Material glyph U+EBE1.</summary>
    NetworkWifi3Bar = 0xEBE1,
    /// <summary>Material glyph U+F58D.</summary>
    NetworkWifi3BarLocked = 0xF58D,
    /// <summary>Material glyph U+F532.</summary>
    NetworkWifiLocked = 0xF532,
    /// <summary>Material glyph U+E10E.</summary>
    Neurology = 0xE10E,
    /// <summary>Material glyph U+E609.</summary>
    NewLabel = 0xE609,
    /// <summary>Material glyph U+EF76.</summary>
    NewReleases = 0xEF76,
    /// <summary>Material glyph U+F710.</summary>
    NewWindow = 0xF710,
    /// <summary>Material glyph U+E032.</summary>
    News = 0xE032,
    /// <summary>Material glyph U+EFAD.</summary>
    Newsmode = 0xEFAD,
    /// <summary>Material glyph U+EB81.</summary>
    Newspaper = 0xEB81,
    /// <summary>Material glyph U+E9C4.</summary>
    Newsstand = 0xE9C4,
    /// <summary>Material glyph U+EF5D.</summary>
    NextPlan = 0xEF5D,
    /// <summary>Material glyph U+E16A.</summary>
    NextWeek = 0xE16A,
    /// <summary>Material glyph U+E1BB.</summary>
    Nfc = 0xE1BB,
    /// <summary>Material glyph U+F369.</summary>
    NfcOff = 0xF369,
    /// <summary>Material glyph U+F1F1.</summary>
    NightShelter = 0xF1F1,
    /// <summary>Material glyph U+F1D7.</summary>
    NightSightAuto = 0xF1D7,
    /// <summary>Material glyph U+F1F9.</summary>
    NightSightAutoOff = 0xF1F9,
    /// <summary>Material glyph U+F6C3.</summary>
    NightSightMax = 0xF6C3,
    /// <summary>Material glyph U+EA62.</summary>
    Nightlife = 0xEA62,
    /// <summary>Material glyph U+F03D.</summary>
    Nightlight = 0xF03D,
    /// <summary>Material glyph U+F174.</summary>
    NightsStay = 0xF174,
    /// <summary>Material glyph U+F03E.</summary>
    NoAccounts = 0xF03E,
    /// <summary>Material glyph U+F8FE.</summary>
    NoAdultContent = 0xF8FE,
    /// <summary>Material glyph U+F237.</summary>
    NoBackpack = 0xF237,
    /// <summary>Material glyph U+EBF0.</summary>
    NoCrash = 0xEBF0,
    /// <summary>Material glyph U+F1A5.</summary>
    NoDrinks = 0xF1A5,
    /// <summary>Material glyph U+F03F.</summary>
    NoEncryption = 0xF03F,
    /// <summary>Material glyph U+F1A6.</summary>
    NoFlash = 0xF1A6,
    /// <summary>Material glyph U+F1A7.</summary>
    NoFood = 0xF1A7,
    /// <summary>Material glyph U+F23B.</summary>
    NoLuggage = 0xF23B,
    /// <summary>Material glyph U+F1D6.</summary>
    NoMeals = 0xF1D6,
    /// <summary>Material glyph U+EB4E.</summary>
    NoMeetingRoom = 0xEB4E,
    /// <summary>Material glyph U+F1A8.</summary>
    NoPhotography = 0xF1A8,
    /// <summary>Material glyph U+E1CE.</summary>
    NoSim = 0xE1CE,
    /// <summary>Material glyph U+E710.</summary>
    NoSound = 0xE710,
    /// <summary>Material glyph U+F1AF.</summary>
    NoStroller = 0xF1AF,
    /// <summary>Material glyph U+F1D5.</summary>
    NoTransfer = 0xF1D5,
    /// <summary>Material glyph U+EBEC.</summary>
    NoiseAware = 0xEBEC,
    /// <summary>Material glyph U+EBF3.</summary>
    NoiseControlOff = 0xEBF3,
    /// <summary>Material glyph U+F8A8.</summary>
    NoiseControlOn = 0xF8A8,
    /// <summary>Material glyph U+E50E.</summary>
    NordicWalking = 0xE50E,
    /// <summary>Material glyph U+F1E0.</summary>
    North = 0xF1E0,
    /// <summary>Material glyph U+F1E1.</summary>
    NorthEast = 0xF1E1,
    /// <summary>Material glyph U+F1E2.</summary>
    NorthWest = 0xF1E2,
    /// <summary>Material glyph U+F0FE.</summary>
    NotAccessible = 0xF0FE,
    /// <summary>Material glyph U+F54A.</summary>
    NotAccessibleForward = 0xF54A,
    /// <summary>Material glyph U+E575.</summary>
    NotListedLocation = 0xE575,
    /// <summary>Material glyph U+F0D1.</summary>
    NotStarted = 0xF0D1,
    /// <summary>Material glyph U+E89C.</summary>
    NoteAdd = 0xE89C,
    /// <summary>Material glyph U+F040.</summary>
    NoteAlt = 0xF040,
    /// <summary>Material glyph U+F562.</summary>
    NoteStack = 0xF562,
    /// <summary>Material glyph U+F563.</summary>
    NoteStackAdd = 0xF563,
    /// <summary>Material glyph U+E26C.</summary>
    Notes = 0xE26C,
    /// <summary>Material glyph U+E399.</summary>
    NotificationAdd = 0xE399,
    /// <summary>Material glyph U+EEC1.</summary>
    NotificationAudio = 0xEEC1,
    /// <summary>Material glyph U+EEC0.</summary>
    NotificationAudioOff = 0xEEC0,
    /// <summary>Material glyph U+E004.</summary>
    NotificationImportant = 0xE004,
    /// <summary>Material glyph U+E6C2.</summary>
    NotificationMultiple = 0xE6C2,
    /// <summary>Material glyph U+F367.</summary>
    NotificationSettings = 0xF367,
    /// <summary>Material glyph U+F353.</summary>
    NotificationSound = 0xF353,
    /// <summary>Material glyph U+E7F5.</summary>
    Notifications = 0xE7F5,
    /// <summary>Material glyph U+E7F7.</summary>
    NotificationsActive = 0xE7F7,
    /// <summary>Material glyph U+E7F6.</summary>
    NotificationsOff = 0xE7F6,
    /// <summary>Material glyph U+E7F8.</summary>
    NotificationsPaused = 0xE7F8,
    /// <summary>Material glyph U+F4FE.</summary>
    NotificationsUnread = 0xF4FE,
    /// <summary>Material glyph U+EAC7.</summary>
    Numbers = 0xEAC7,
    /// <summary>Material glyph U+E110.</summary>
    Nutrition = 0xE110,
    /// <summary>Material glyph U+E6E8.</summary>
    Ods = 0xE6E8,
    /// <summary>Material glyph U+E6E9.</summary>
    Odt = 0xE6E9,
    /// <summary>Material glyph U+E932.</summary>
    OfflineBolt = 0xE932,
    /// <summary>Material glyph U+E90A.</summary>
    OfflinePin = 0xE90A,
    /// <summary>Material glyph U+F4D0.</summary>
    OfflinePinOff = 0xF4D0,
    /// <summary>Material glyph U+EC15.</summary>
    OilBarrel = 0xEC15,
    /// <summary>Material glyph U+F281.</summary>
    Okonomiyaki = 0xF281,
    /// <summary>Material glyph U+EBFD.</summary>
    OnDeviceTraining = 0xEBFD,
    /// <summary>Material glyph U+E6C3.</summary>
    OnHubDevice = 0xE6C3,
    /// <summary>Material glyph U+E114.</summary>
    Oncology = 0xE114,
    /// <summary>Material glyph U+F0EB.</summary>
    OnlinePrediction = 0xF0EB,
    /// <summary>Material glyph U+F6F8.</summary>
    Onsen = 0xF6F8,
    /// <summary>Material glyph U+E91C.</summary>
    Opacity = 0xE91C,
    /// <summary>Material glyph U+E89D.</summary>
    OpenInBrowser = 0xE89D,
    /// <summary>Material glyph U+F1CE.</summary>
    OpenInFull = 0xF1CE,
    /// <summary>Material glyph U+F70F.</summary>
    OpenInNewDown = 0xF70F,
    /// <summary>Material glyph U+E4F6.</summary>
    OpenInNewOff = 0xE4F6,
    /// <summary>Material glyph U+EFAE.</summary>
    OpenJam = 0xEFAE,
    /// <summary>Material glyph U+F4B7.</summary>
    OpenRun = 0xF4B7,
    /// <summary>Material glyph U+E89F.</summary>
    OpenWith = 0xE89F,
    /// <summary>Material glyph U+E115.</summary>
    Ophthalmology = 0xE115,
    /// <summary>Material glyph U+E116.</summary>
    OralDisease = 0xE116,
    /// <summary>Material glyph U+F426.</summary>
    Orbit = 0xF426,
    /// <summary>Material glyph U+F812.</summary>
    OrderApprove = 0xF812,
    /// <summary>Material glyph U+F811.</summary>
    OrderPlay = 0xF811,
    /// <summary>Material glyph U+EB14.</summary>
    Orders = 0xEB14,
    /// <summary>Material glyph U+F897.</summary>
    Orthopedics = 0xF897,
    /// <summary>Material glyph U+E47B.</summary>
    OtherAdmission = 0xE47B,
    /// <summary>Material glyph U+E58C.</summary>
    OtherHouses = 0xE58C,
    /// <summary>Material glyph U+E1CA.</summary>
    Outbound = 0xE1CA,
    /// <summary>Material glyph U+EF5F.</summary>
    Outbox = 0xEF5F,
    /// <summary>Material glyph U+EB17.</summary>
    OutboxAlt = 0xEB17,
    /// <summary>Material glyph U+E205.</summary>
    OutdoorGarden = 0xE205,
    /// <summary>Material glyph U+EA47.</summary>
    OutdoorGrill = 0xEA47,
    /// <summary>Material glyph U+F0D2.</summary>
    OutgoingMail = 0xF0D2,
    /// <summary>Material glyph U+F1D4.</summary>
    Outlet = 0xF1D4,
    /// <summary>Material glyph U+E118.</summary>
    Outpatient = 0xE118,
    /// <summary>Material glyph U+E119.</summary>
    OutpatientMed = 0xE119,
    /// <summary>Material glyph U+EBBE.</summary>
    Output = 0xEBBE,
    /// <summary>Material glyph U+F70E.</summary>
    OutputCircle = 0xF70E,
    /// <summary>Material glyph U+E9C7.</summary>
    Oven = 0xE9C7,
    /// <summary>Material glyph U+E843.</summary>
    OvenGen = 0xE843,
    /// <summary>Material glyph U+E4A7.</summary>
    Overview = 0xE4A7,
    /// <summary>Material glyph U+F7D4.</summary>
    OverviewKey = 0xF7D4,
    /// <summary>Material glyph U+F3B4.</summary>
    Owl = 0xF3B4,
    /// <summary>Material glyph U+E4DE.</summary>
    OxygenSaturation = 0xE4DE,
    /// <summary>Material glyph U+F52A.</summary>
    P2P = 0xF52A,
    /// <summary>Material glyph U+F6B8.</summary>
    Pace = 0xF6B8,
    /// <summary>Material glyph U+E656.</summary>
    Pacemaker = 0xE656,
    /// <summary>Material glyph U+E48F.</summary>
    Package = 0xE48F,
    /// <summary>Material glyph U+F569.</summary>
    Package2 = 0xF569,
    /// <summary>Material glyph U+E9C8.</summary>
    Padding = 0xE9C8,
    /// <summary>Material glyph U+F2A7.</summary>
    Padel = 0xF2A7,
    /// <summary>Material glyph U+E731.</summary>
    PageControl = 0xE731,
    /// <summary>Material glyph U+F383.</summary>
    PageFooter = 0xF383,
    /// <summary>Material glyph U+F384.</summary>
    PageHeader = 0xF384,
    /// <summary>Material glyph U+F614.</summary>
    PageInfo = 0xF614,
    /// <summary>Material glyph U+EEFB.</summary>
    PageMenuIos = 0xEEFB,
    /// <summary>Material glyph U+F509.</summary>
    Pageless = 0xF509,
    /// <summary>Material glyph U+E7F9.</summary>
    Pages = 0xE7F9,
    /// <summary>Material glyph U+E8A0.</summary>
    Pageview = 0xE8A0,
    /// <summary>Material glyph U+F041.</summary>
    Paid = 0xF041,
    /// <summary>Material glyph U+F86A.</summary>
    Pallet = 0xF86A,
    /// <summary>Material glyph U+E925.</summary>
    PanTool = 0xE925,
    /// <summary>Material glyph U+EBB9.</summary>
    PanToolAlt = 0xEBB9,
    /// <summary>Material glyph U+F655.</summary>
    PanZoom = 0xF655,
    /// <summary>Material glyph U+E691.</summary>
    Panorama = 0xE691,
    /// <summary>Material glyph U+E40C.</summary>
    PanoramaFishEye = 0xE40C,
    /// <summary>Material glyph U+E40D.</summary>
    PanoramaHorizontal = 0xE40D,
    /// <summary>Material glyph U+E9C9.</summary>
    PanoramaPhotosphere = 0xE9C9,
    /// <summary>Material glyph U+E40E.</summary>
    PanoramaVertical = 0xE40E,
    /// <summary>Material glyph U+E40F.</summary>
    PanoramaWideAngle = 0xE40F,
    /// <summary>Material glyph U+E50F.</summary>
    Paragliding = 0xE50F,
    /// <summary>Material glyph U+F22D.</summary>
    ParentChildDining = 0xF22D,
    /// <summary>Material glyph U+EA63.</summary>
    Park = 0xEA63,
    /// <summary>Material glyph U+F28A.</summary>
    ParkingMeter = 0xF28A,
    /// <summary>Material glyph U+F289.</summary>
    ParkingSign = 0xF289,
    /// <summary>Material glyph U+F288.</summary>
    ParkingValet = 0xF288,
    /// <summary>Material glyph U+F172.</summary>
    PartlyCloudyDay = 0xF172,
    /// <summary>Material glyph U+F7F9.</summary>
    PartnerExchange = 0xF7F9,
    /// <summary>Material glyph U+EF2E.</summary>
    PartnerHeart = 0xEF2E,
    /// <summary>Material glyph U+EFAF.</summary>
    PartnerReports = 0xEFAF,
    /// <summary>Material glyph U+E7FA.</summary>
    PartyMode = 0xE7FA,
    /// <summary>Material glyph U+F87F.</summary>
    Passkey = 0xF87F,
    /// <summary>Material glyph U+EEC4.</summary>
    Passport = 0xEEC4,
    /// <summary>Material glyph U+F042.</summary>
    Password = 0xF042,
    /// <summary>Material glyph U+F4A9.</summary>
    Password2 = 0xF4A9,
    /// <summary>Material glyph U+F4A8.</summary>
    Password2Off = 0xF4A8,
    /// <summary>Material glyph U+E653.</summary>
    PatientList = 0xE653,
    /// <summary>Material glyph U+F043.</summary>
    Pattern = 0xF043,
    /// <summary>Material glyph U+E034.</summary>
    Pause = 0xE034,
    /// <summary>Material glyph U+E1A2.</summary>
    PauseCircle = 0xE1A2,
    /// <summary>Material glyph U+E0EA.</summary>
    PausePresentation = 0xE0EA,
    /// <summary>Material glyph U+F2C0.</summary>
    PaymentArrowDown = 0xF2C0,
    /// <summary>Material glyph U+F2A1.</summary>
    PaymentCard = 0xF2A1,
    /// <summary>Material glyph U+EF63.</summary>
    Payments = 0xEF63,
    /// <summary>Material glyph U+EB29.</summary>
    PedalBike = 0xEB29,
    /// <summary>Material glyph U+E11D.</summary>
    Pediatrics = 0xE11D,
    /// <summary>Material glyph U+F755.</summary>
    PenSize1 = 0xF755,
    /// <summary>Material glyph U+F754.</summary>
    PenSize2 = 0xF754,
    /// <summary>Material glyph U+F753.</summary>
    PenSize3 = 0xF753,
    /// <summary>Material glyph U+F752.</summary>
    PenSize4 = 0xF752,
    /// <summary>Material glyph U+F751.</summary>
    PenSize5 = 0xF751,
    /// <summary>Material glyph U+EF64.</summary>
    Pending = 0xEF64,
    /// <summary>Material glyph U+F1BB.</summary>
    PendingActions = 0xF1BB,
    /// <summary>Material glyph U+EB50.</summary>
    Pentagon = 0xEB50,
    /// <summary>Material glyph U+FFEB1.</summary>
    PeopleSizeDecrease = 0xFFEB1,
    /// <summary>Material glyph U+FFEB0.</summary>
    PeopleSizeIncrease = 0xFFEB0,
    /// <summary>Material glyph U+EB58.</summary>
    Percent = 0xEB58,
    /// <summary>Material glyph U+F244.</summary>
    PercentDiscount = 0xF244,
    /// <summary>Material glyph U+E51A.</summary>
    PerformanceMax = 0xE51A,
    /// <summary>Material glyph U+E203.</summary>
    Pergola = 0xE203,
    /// <summary>Material glyph U+E8A2.</summary>
    PermCameraMic = 0xE8A2,
    /// <summary>Material glyph U+E8A3.</summary>
    PermContactCalendar = 0xE8A3,
    /// <summary>Material glyph U+E8A4.</summary>
    PermDataSetting = 0xE8A4,
    /// <summary>Material glyph U+F0D3.</summary>
    PermIdentity = 0xF0D3,
    /// <summary>Material glyph U+E8A7.</summary>
    PermMedia = 0xE8A7,
    /// <summary>Material glyph U+E8A8.</summary>
    PermPhoneMsg = 0xE8A8,
    /// <summary>Material glyph U+E8A9.</summary>
    PermScanWifi = 0xE8A9,
    /// <summary>Material glyph U+F8E4.</summary>
    Person2 = 0xF8E4,
    /// <summary>Material glyph U+F8E5.</summary>
    Person3 = 0xF8E5,
    /// <summary>Material glyph U+F8E6.</summary>
    Person4 = 0xF8E6,
    /// <summary>Material glyph U+EA4D.</summary>
    PersonAdd = 0xEA4D,
    /// <summary>Material glyph U+E9CB.</summary>
    PersonAddDisabled = 0xE9CB,
    /// <summary>Material glyph U+F567.</summary>
    PersonAlert = 0xF567,
    /// <summary>Material glyph U+F5A3.</summary>
    PersonApron = 0xF5A3,
    /// <summary>Material glyph U+F5E8.</summary>
    PersonBook = 0xF5E8,
    /// <summary>Material glyph U+F566.</summary>
    PersonCancel = 0xF566,
    /// <summary>Material glyph U+F7FE.</summary>
    PersonCelebrate = 0xF7FE,
    /// <summary>Material glyph U+F565.</summary>
    PersonCheck = 0xF565,
    /// <summary>Material glyph U+F4FA.</summary>
    PersonEdit = 0xF4FA,
    /// <summary>Material glyph U+FFE9E.</summary>
    PersonEye = 0xFFE9E,
    /// <summary>Material glyph U+F290.</summary>
    PersonHeart = 0xF290,
    /// <summary>Material glyph U+E510.</summary>
    PersonOff = 0xE510,
    /// <summary>Material glyph U+E55A.</summary>
    PersonPin = 0xE55A,
    /// <summary>Material glyph U+E56A.</summary>
    PersonPinCircle = 0xE56A,
    /// <summary>Material glyph U+F7FD.</summary>
    PersonPlay = 0xF7FD,
    /// <summary>Material glyph U+F59A.</summary>
    PersonRaisedHand = 0xF59A,
    /// <summary>Material glyph U+EF66.</summary>
    PersonRemove = 0xEF66,
    /// <summary>Material glyph U+F106.</summary>
    PersonSearch = 0xF106,
    /// <summary>Material glyph U+E384.</summary>
    PersonShield = 0xE384,
    /// <summary>Material glyph U+EEBD.</summary>
    PersonText = 0xEEBD,
    /// <summary>Material glyph U+EB0E.</summary>
    PersonalBag = 0xEB0E,
    /// <summary>Material glyph U+EB0F.</summary>
    PersonalBagOff = 0xEB0F,
    /// <summary>Material glyph U+EB10.</summary>
    PersonalBagQuestion = 0xEB10,
    /// <summary>Material glyph U+E6DA.</summary>
    PersonalInjury = 0xE6DA,
    /// <summary>Material glyph U+E703.</summary>
    PersonalPlaces = 0xE703,
    /// <summary>Material glyph U+E63B.</summary>
    PersonalVideo = 0xE63B,
    /// <summary>Material glyph U+F0FA.</summary>
    PestControl = 0xF0FA,
    /// <summary>Material glyph U+F0FD.</summary>
    PestControlRodent = 0xF0FD,
    /// <summary>Material glyph U+EFB1.</summary>
    PetSupplies = 0xEFB1,
    /// <summary>Material glyph U+E91D.</summary>
    Pets = 0xE91D,
    /// <summary>Material glyph U+EAD7.</summary>
    Phishing = 0xEAD7,
    /// <summary>Material glyph U+E61B.</summary>
    PhoneBluetoothSpeaker = 0xE61B,
    /// <summary>Material glyph U+E649.</summary>
    PhoneCallback = 0xE649,
    /// <summary>Material glyph U+FFF9D.</summary>
    PhoneCancel = 0xFFF9D,
    /// <summary>Material glyph U+E9CC.</summary>
    PhoneDisabled = 0xE9CC,
    /// <summary>Material glyph U+E9CD.</summary>
    PhoneEnabled = 0xE9CD,
    /// <summary>Material glyph U+E61C.</summary>
    PhoneForwarded = 0xE61C,
    /// <summary>Material glyph U+E61D.</summary>
    PhoneInTalk = 0xE61D,
    /// <summary>Material glyph U+E61E.</summary>
    PhoneLocked = 0xE61E,
    /// <summary>Material glyph U+E61F.</summary>
    PhoneMissed = 0xE61F,
    /// <summary>Material glyph U+E620.</summary>
    PhonePaused = 0xE620,
    /// <summary>Material glyph U+E693.</summary>
    Photo = 0xE693,
    /// <summary>Material glyph U+E411.</summary>
    PhotoAlbum = 0xE411,
    /// <summary>Material glyph U+F530.</summary>
    PhotoAutoMerge = 0xF530,
    /// <summary>Material glyph U+EF68.</summary>
    PhotoCameraBack = 0xEF68,
    /// <summary>Material glyph U+EF69.</summary>
    PhotoCameraFront = 0xEF69,
    /// <summary>Material glyph U+E43B.</summary>
    PhotoFilter = 0xE43B,
    /// <summary>Material glyph U+F0D9.</summary>
    PhotoFrame = 0xF0D9,
    /// <summary>Material glyph U+E413.</summary>
    PhotoLibrary = 0xE413,
    /// <summary>Material glyph U+EFB2.</summary>
    PhotoPrints = 0xEFB2,
    /// <summary>Material glyph U+E433.</summary>
    PhotoSizeSelectLarge = 0xE433,
    /// <summary>Material glyph U+E434.</summary>
    PhotoSizeSelectSmall = 0xE434,
    /// <summary>Material glyph U+EB8F.</summary>
    Php = 0xEB8F,
    /// <summary>Material glyph U+E11E.</summary>
    PhysicalTherapy = 0xE11E,
    /// <summary>Material glyph U+E521.</summary>
    Piano = 0xE521,
    /// <summary>Material glyph U+E520.</summary>
    PianoOff = 0xE520,
    /// <summary>Material glyph U+F2A6.</summary>
    Pickleball = 0xF2A6,
    /// <summary>Material glyph U+E415.</summary>
    PictureAsPdf = 0xE415,
    /// <summary>Material glyph U+E8AA.</summary>
    PictureInPicture = 0xE8AA,
    /// <summary>Material glyph U+E911.</summary>
    PictureInPictureAlt = 0xE911,
    /// <summary>Material glyph U+F550.</summary>
    PictureInPictureCenter = 0xF550,
    /// <summary>Material glyph U+F54F.</summary>
    PictureInPictureLarge = 0xF54F,
    /// <summary>Material glyph U+F54E.</summary>
    PictureInPictureMedium = 0xF54E,
    /// <summary>Material glyph U+F517.</summary>
    PictureInPictureMobile = 0xF517,
    /// <summary>Material glyph U+F52F.</summary>
    PictureInPictureOff = 0xF52F,
    /// <summary>Material glyph U+F54D.</summary>
    PictureInPictureSmall = 0xF54D,
    /// <summary>Material glyph U+F0DA.</summary>
    PieChart = 0xF0DA,
    /// <summary>Material glyph U+E11F.</summary>
    Pill = 0xE11F,
    /// <summary>Material glyph U+F809.</summary>
    PillOff = 0xF809,
    /// <summary>Material glyph U+F045.</summary>
    Pin = 0xF045,
    /// <summary>Material glyph U+E55E.</summary>
    PinDrop = 0xE55E,
    /// <summary>Material glyph U+E767.</summary>
    PinEnd = 0xE767,
    /// <summary>Material glyph U+FFF2E.</summary>
    PinHistory = 0xFFF2E,
    /// <summary>Material glyph U+E763.</summary>
    PinInvoke = 0xE763,
    /// <summary>Material glyph U+FFF2D.</summary>
    PinRoad = 0xFFF2D,
    /// <summary>Material glyph U+FFEEB.</summary>
    PinRoad2 = 0xFFEEB,
    /// <summary>Material glyph U+F3AB.</summary>
    Pinboard = 0xF3AB,
    /// <summary>Material glyph U+F3AC.</summary>
    PinboardUnread = 0xF3AC,
    /// <summary>Material glyph U+EB38.</summary>
    Pinch = 0xEB38,
    /// <summary>Material glyph U+F1FA.</summary>
    PinchZoomIn = 0xF1FA,
    /// <summary>Material glyph U+F1FB.</summary>
    PinchZoomOut = 0xF1FB,
    /// <summary>Material glyph U+F64D.</summary>
    Pip = 0xF64D,
    /// <summary>Material glyph U+F70D.</summary>
    PipExit = 0xF70D,
    /// <summary>Material glyph U+E9CE.</summary>
    PivotTableChart = 0xE9CE,
    /// <summary>Material glyph U+F1F0.</summary>
    PlaceItem = 0xF1F0,
    /// <summary>Material glyph U+EA5A.</summary>
    Plagiarism = 0xEA5A,
    /// <summary>Material glyph U+F2AC.</summary>
    PlaneContrails = 0xF2AC,
    /// <summary>Material glyph U+F387.</summary>
    Planet = 0xF387,
    /// <summary>Material glyph U+E692.</summary>
    PlannerBannerAdPt = 0xE692,
    /// <summary>Material glyph U+E694.</summary>
    PlannerReview = 0xE694,
    /// <summary>Material glyph U+E037.</summary>
    PlayArrow = 0xE037,
    /// <summary>Material glyph U+E1C4.</summary>
    PlayCircle = 0xE1C4,
    /// <summary>Material glyph U+EF6A.</summary>
    PlayDisabled = 0xEF6A,
    /// <summary>Material glyph U+E906.</summary>
    PlayForWork = 0xE906,
    /// <summary>Material glyph U+F047.</summary>
    PlayLesson = 0xF047,
    /// <summary>Material glyph U+F137.</summary>
    PlayPause = 0xF137,
    /// <summary>Material glyph U+F7FC.</summary>
    PlayShapes = 0xF7FC,
    /// <summary>Material glyph U+F28E.</summary>
    Playground = 0xF28E,
    /// <summary>Material glyph U+F28F.</summary>
    Playground2 = 0xF28F,
    /// <summary>Material glyph U+F5DC.</summary>
    PlayingCards = 0xF5DC,
    /// <summary>Material glyph U+E03B.</summary>
    PlaylistAdd = 0xE03B,
    /// <summary>Material glyph U+E065.</summary>
    PlaylistAddCheck = 0xE065,
    /// <summary>Material glyph U+E7E6.</summary>
    PlaylistAddCheckCircle = 0xE7E6,
    /// <summary>Material glyph U+E7E5.</summary>
    PlaylistAddCircle = 0xE7E5,
    /// <summary>Material glyph U+E05F.</summary>
    PlaylistPlay = 0xE05F,
    /// <summary>Material glyph U+EB80.</summary>
    PlaylistRemove = 0xEB80,
    /// <summary>Material glyph U+F35A.</summary>
    PlugConnect = 0xF35A,
    /// <summary>Material glyph U+F107.</summary>
    Plumbing = 0xF107,
    /// <summary>Material glyph U+F048.</summary>
    Podcasts = 0xF048,
    /// <summary>Material glyph U+E120.</summary>
    Podiatry = 0xE120,
    /// <summary>Material glyph U+F7FB.</summary>
    Podium = 0xF7FB,
    /// <summary>Material glyph U+F17E.</summary>
    PointOfSale = 0xF17E,
    /// <summary>Material glyph U+F70C.</summary>
    PointScan = 0xF70C,
    /// <summary>Material glyph U+F49B.</summary>
    PokerChip = 0xF49B,
    /// <summary>Material glyph U+EA17.</summary>
    Policy = 0xEA17,
    /// <summary>Material glyph U+F407.</summary>
    PolicyAlert = 0xF407,
    /// <summary>Material glyph U+EBBB.</summary>
    Polyline = 0xEBBB,
    /// <summary>Material glyph U+E8AB.</summary>
    Polymer = 0xE8AB,
    /// <summary>Material glyph U+EB48.</summary>
    Pool = 0xEB48,
    /// <summary>Material glyph U+F087.</summary>
    PortableWifiOff = 0xF087,
    /// <summary>Material glyph U+F70B.</summary>
    PositionBottomLeft = 0xF70B,
    /// <summary>Material glyph U+F70A.</summary>
    PositionBottomRight = 0xF70A,
    /// <summary>Material glyph U+F709.</summary>
    PositionTopRight = 0xF709,
    /// <summary>Material glyph U+E705.</summary>
    Post = 0xE705,
    /// <summary>Material glyph U+EA20.</summary>
    PostAdd = 0xEA20,
    /// <summary>Material glyph U+F8AA.</summary>
    PottedPlant = 0xF8AA,
    /// <summary>Material glyph U+E63C.</summary>
    Power = 0xE63C,
    /// <summary>Material glyph U+E336.</summary>
    PowerInput = 0xE336,
    /// <summary>Material glyph U+E646.</summary>
    PowerOff = 0xE646,
    /// <summary>Material glyph U+F8C7.</summary>
    PowerRounded = 0xF8C7,
    /// <summary>Material glyph U+F418.</summary>
    PowerSettingsCircle = 0xF418,
    /// <summary>Material glyph U+F838.</summary>
    PrayerTimes = 0xF838,
    /// <summary>Material glyph U+F049.</summary>
    PrecisionManufacturing = 0xF049,
    /// <summary>Material glyph U+F5F1.</summary>
    Pregnancy = 0xF5F1,
    /// <summary>Material glyph U+E7D8.</summary>
    Preliminary = 0xE7D8,
    /// <summary>Material glyph U+E121.</summary>
    Prescriptions = 0xE121,
    /// <summary>Material glyph U+E0DF.</summary>
    PresentToAll = 0xE0DF,
    /// <summary>Material glyph U+F1C5.</summary>
    Preview = 0xF1C5,
    /// <summary>Material glyph U+F7AF.</summary>
    PreviewOff = 0xF7AF,
    /// <summary>Material glyph U+F04A.</summary>
    PriceChange = 0xF04A,
    /// <summary>Material glyph U+F04B.</summary>
    PriceCheck = 0xF04B,
    /// <summary>Material glyph U+F7A2.</summary>
    PrintAdd = 0xF7A2,
    /// <summary>Material glyph U+F7A1.</summary>
    PrintConnect = 0xF7A1,
    /// <summary>Material glyph U+E9CF.</summary>
    PrintDisabled = 0xE9CF,
    /// <summary>Material glyph U+F7A0.</summary>
    PrintError = 0xF7A0,
    /// <summary>Material glyph U+F651.</summary>
    PrintLock = 0xF651,
    /// <summary>Material glyph U+EFB4.</summary>
    Priority = 0xEFB4,
    /// <summary>Material glyph U+E645.</summary>
    PriorityHigh = 0xE645,
    /// <summary>Material glyph U+F148.</summary>
    Privacy = 0xF148,
    /// <summary>Material glyph U+F0DC.</summary>
    PrivacyTip = 0xF0DC,
    /// <summary>Material glyph U+E744.</summary>
    PrivateConnectivity = 0xE744,
    /// <summary>Material glyph U+E122.</summary>
    Problem = 0xE122,
    /// <summary>Material glyph U+E651.</summary>
    Procedure = 0xE651,
    /// <summary>Material glyph U+F855.</summary>
    ProcessChart = 0xF855,
    /// <summary>Material glyph U+E1D1.</summary>
    ProductionQuantityLimits = 0xE1D1,
    /// <summary>Material glyph U+E296.</summary>
    Productivity = 0xE296,
    /// <summary>Material glyph U+E9D0.</summary>
    ProgressActivity = 0xE9D0,
    /// <summary>Material glyph U+F4F6.</summary>
    PromptSuggestion = 0xF4F6,
    /// <summary>Material glyph U+EC14.</summary>
    Propane = 0xEC14,
    /// <summary>Material glyph U+EC13.</summary>
    PropaneTank = 0xEC13,
    /// <summary>Material glyph U+E123.</summary>
    Psychiatry = 0xE123,
    /// <summary>Material glyph U+EA4A.</summary>
    Psychology = 0xEA4A,
    /// <summary>Material glyph U+F8EA.</summary>
    PsychologyAlt = 0xF8EA,
    /// <summary>Material glyph U+E80B.</summary>
    Public = 0xE80B,
    /// <summary>Material glyph U+F1CA.</summary>
    PublicOff = 0xF1CA,
    /// <summary>Material glyph U+E255.</summary>
    Publish = 0xE255,
    /// <summary>Material glyph U+F232.</summary>
    PublishedWithChanges = 0xF232,
    /// <summary>Material glyph U+E124.</summary>
    Pulmonology = 0xE124,
    /// <summary>Material glyph U+F501.</summary>
    PulseAlert = 0xF501,
    /// <summary>Material glyph U+EAA8.</summary>
    PunchClock = 0xEAA8,
    /// <summary>Material glyph U+F10D.</summary>
    PushPin = 0xF10D,
    /// <summary>Material glyph U+EF6B.</summary>
    QrCode = 0xEF6B,
    /// <summary>Material glyph U+E00A.</summary>
    QrCode2 = 0xE00A,
    /// <summary>Material glyph U+F658.</summary>
    QrCode2Add = 0xF658,
    /// <summary>Material glyph U+F206.</summary>
    QrCodeScanner = 0xF206,
    /// <summary>Material glyph U+E4FC.</summary>
    QueryStats = 0xE4FC,
    /// <summary>Material glyph U+F7F3.</summary>
    QuestionExchange = 0xF7F3,
    /// <summary>Material glyph U+EB8B.</summary>
    QuestionMark = 0xEB8B,
    /// <summary>Material glyph U+E03D.</summary>
    QueueMusic = 0xE03D,
    /// <summary>Material glyph U+E066.</summary>
    QueuePlayNext = 0xE066,
    /// <summary>Material glyph U+E7D1.</summary>
    QuickPhrases = 0xE7D1,
    /// <summary>Material glyph U+E46E.</summary>
    QuickReference = 0xE46E,
    /// <summary>Material glyph U+F801.</summary>
    QuickReferenceAll = 0xF801,
    /// <summary>Material glyph U+EB15.</summary>
    QuickReorder = 0xEB15,
    /// <summary>Material glyph U+EF6C.</summary>
    Quickreply = 0xEF6C,
    /// <summary>Material glyph U+F04C.</summary>
    Quiz = 0xF04C,
    /// <summary>Material glyph U+F04D.</summary>
    RMobiledata = 0xF04D,
    /// <summary>Material glyph U+F04E.</summary>
    Radar = 0xF04E,
    /// <summary>Material glyph U+E03E.</summary>
    Radio = 0xE03E,
    /// <summary>Material glyph U+E837.</summary>
    RadioButtonChecked = 0xE837,
    /// <summary>Material glyph U+F560.</summary>
    RadioButtonPartial = 0xF560,
    /// <summary>Material glyph U+E836.</summary>
    RadioButtonUnchecked = 0xE836,
    /// <summary>Material glyph U+E125.</summary>
    Radiology = 0xE125,
    /// <summary>Material glyph U+E9D1.</summary>
    RailwayAlert = 0xE9D1,
    /// <summary>Material glyph U+F461.</summary>
    RailwayAlert2 = 0xF461,
    /// <summary>Material glyph U+F176.</summary>
    Rainy = 0xF176,
    /// <summary>Material glyph U+F61F.</summary>
    RainyHeavy = 0xF61F,
    /// <summary>Material glyph U+F61E.</summary>
    RainyLight = 0xF61E,
    /// <summary>Material glyph U+F61D.</summary>
    RainySnow = 0xF61D,
    /// <summary>Material glyph U+EA64.</summary>
    RamenDining = 0xEA64,
    /// <summary>Material glyph U+EB9C.</summary>
    RampLeft = 0xEB9C,
    /// <summary>Material glyph U+EB96.</summary>
    RampRight = 0xEB96,
    /// <summary>Material glyph U+E1EA.</summary>
    RangeHood = 0xE1EA,
    /// <summary>Material glyph U+E560.</summary>
    RateReview = 0xE560,
    /// <summary>Material glyph U+E706.</summary>
    RateReviewRtl = 0xE706,
    /// <summary>Material glyph U+F555.</summary>
    Raven = 0xF555,
    /// <summary>Material glyph U+F04F.</summary>
    RawOff = 0xF04F,
    /// <summary>Material glyph U+F050.</summary>
    RawOn = 0xF050,
    /// <summary>Material glyph U+EF6D.</summary>
    ReadMore = 0xEF6D,
    /// <summary>Material glyph U+F6DD.</summary>
    ReadinessScore = 0xF6DD,
    /// <summary>Material glyph U+E73A.</summary>
    RealEstateAgent = 0xE73A,
    /// <summary>Material glyph U+F6C2.</summary>
    RearCamera = 0xF6C2,
    /// <summary>Material glyph U+F845.</summary>
    Rebase = 0xF845,
    /// <summary>Material glyph U+F846.</summary>
    RebaseEdit = 0xF846,
    /// <summary>Material glyph U+E8B0.</summary>
    Receipt = 0xE8B0,
    /// <summary>Material glyph U+EF6E.</summary>
    ReceiptLong = 0xEF6E,
    /// <summary>Material glyph U+F40A.</summary>
    ReceiptLongOff = 0xF40A,
    /// <summary>Material glyph U+E03F.</summary>
    RecentActors = 0xE03F,
    /// <summary>Material glyph U+F808.</summary>
    RecentPatient = 0xF808,
    /// <summary>Material glyph U+F4C0.</summary>
    Recenter = 0xF4C0,
    /// <summary>Material glyph U+E9D2.</summary>
    Recommend = 0xE9D2,
    /// <summary>Material glyph U+E91F.</summary>
    RecordVoiceOver = 0xE91F,
    /// <summary>Material glyph U+EB54.</summary>
    Rectangle = 0xEB54,
    /// <summary>Material glyph U+EEC8.</summary>
    RectangleAdd = 0xEEC8,
    /// <summary>Material glyph U+E760.</summary>
    Recycling = 0xE760,
    /// <summary>Material glyph U+E15A.</summary>
    Redo = 0xE15A,
    /// <summary>Material glyph U+F21C.</summary>
    ReduceCapacity = 0xF21C,
    /// <summary>Material glyph U+E5D5.</summary>
    Refresh = 0xE5D5,
    /// <summary>Material glyph U+F750.</summary>
    RegularExpression = 0xF750,
    /// <summary>Material glyph U+F6DC.</summary>
    Relax = 0xF6DC,
    /// <summary>Material glyph U+F654.</summary>
    ReleaseAlert = 0xF654,
    /// <summary>Material glyph U+F051.</summary>
    RememberMe = 0xF051,
    /// <summary>Material glyph U+E6C6.</summary>
    Reminder = 0xE6C6,
    /// <summary>Material glyph U+E83E.</summary>
    RemoteGen = 0xE83E,
    /// <summary>Material glyph U+E15B.</summary>
    Remove = 0xE15B,
    /// <summary>Material glyph U+E9D3.</summary>
    RemoveDone = 0xE9D3,
    /// <summary>Material glyph U+E067.</summary>
    RemoveFromQueue = 0xE067,
    /// <summary>Material glyph U+E9D4.</summary>
    RemoveModerator = 0xE9D4,
    /// <summary>Material glyph U+E8F4.</summary>
    RemoveRedEye = 0xE8F4,
    /// <summary>Material glyph U+EBFC.</summary>
    RemoveRoad = 0xEBFC,
    /// <summary>Material glyph U+E9D5.</summary>
    RemoveSelection = 0xE9D5,
    /// <summary>Material glyph U+E928.</summary>
    RemoveShoppingCart = 0xE928,
    /// <summary>Material glyph U+F708.</summary>
    ReopenWindow = 0xF708,
    /// <summary>Material glyph U+E8FE.</summary>
    Reorder = 0xE8FE,
    /// <summary>Material glyph U+F8E8.</summary>
    Repartition = 0xF8E8,
    /// <summary>Material glyph U+E040.</summary>
    Repeat = 0xE040,
    /// <summary>Material glyph U+E9D6.</summary>
    RepeatOn = 0xE9D6,
    /// <summary>Material glyph U+E041.</summary>
    RepeatOne = 0xE041,
    /// <summary>Material glyph U+E9D7.</summary>
    RepeatOneOn = 0xE9D7,
    /// <summary>Material glyph U+F451.</summary>
    ReplaceAudio = 0xF451,
    /// <summary>Material glyph U+F450.</summary>
    ReplaceImage = 0xF450,
    /// <summary>Material glyph U+F44F.</summary>
    ReplaceVideo = 0xF44F,
    /// <summary>Material glyph U+E042.</summary>
    Replay = 0xE042,
    /// <summary>Material glyph U+E059.</summary>
    Replay10 = 0xE059,
    /// <summary>Material glyph U+E05A.</summary>
    Replay30 = 0xE05A,
    /// <summary>Material glyph U+E05B.</summary>
    Replay5 = 0xE05B,
    /// <summary>Material glyph U+E9D8.</summary>
    ReplayCircleFilled = 0xE9D8,
    /// <summary>Material glyph U+E15E.</summary>
    Reply = 0xE15E,
    /// <summary>Material glyph U+E15F.</summary>
    ReplyAll = 0xE15F,
    /// <summary>Material glyph U+F052.</summary>
    Report = 0xF052,
    /// <summary>Material glyph U+E170.</summary>
    ReportOff = 0xE170,
    /// <summary>Material glyph U+F083.</summary>
    ReportProblem = 0xF083,
    /// <summary>Material glyph U+F22C.</summary>
    RequestPage = 0xF22C,
    /// <summary>Material glyph U+F1B6.</summary>
    RequestQuote = 0xF1B6,
    /// <summary>Material glyph U+F482.</summary>
    ResetBrightness = 0xF482,
    /// <summary>Material glyph U+FFEE2.</summary>
    ResetColors = 0xFFEE2,
    /// <summary>Material glyph U+F266.</summary>
    ResetExposure = 0xF266,
    /// <summary>Material glyph U+F481.</summary>
    ResetFocus = 0xF481,
    /// <summary>Material glyph U+F824.</summary>
    ResetImage = 0xF824,
    /// <summary>Material glyph U+F480.</summary>
    ResetIso = 0xF480,
    /// <summary>Material glyph U+F47F.</summary>
    ResetSettings = 0xF47F,
    /// <summary>Material glyph U+F47E.</summary>
    ResetShadow = 0xF47E,
    /// <summary>Material glyph U+F47D.</summary>
    ResetShutterSpeed = 0xF47D,
    /// <summary>Material glyph U+E9D9.</summary>
    ResetTv = 0xE9D9,
    /// <summary>Material glyph U+F47C.</summary>
    ResetWhiteBalance = 0xF47C,
    /// <summary>Material glyph U+F56C.</summary>
    ResetWrench = 0xF56C,
    /// <summary>Material glyph U+F707.</summary>
    Resize = 0xF707,
    /// <summary>Material glyph U+FFF99.</summary>
    ResizeWindow = 0xFFF99,
    /// <summary>Material glyph U+E127.</summary>
    RespiratoryRate = 0xE127,
    /// <summary>Material glyph U+E9DA.</summary>
    ResponsiveLayout = 0xE9DA,
    /// <summary>Material glyph U+F22A.</summary>
    RestArea = 0xF22A,
    /// <summary>Material glyph U+F053.</summary>
    RestartAlt = 0xF053,
    /// <summary>Material glyph U+E56C.</summary>
    Restaurant = 0xE56C,
    /// <summary>Material glyph U+E938.</summary>
    RestoreFromTrash = 0xE938,
    /// <summary>Material glyph U+E929.</summary>
    RestorePage = 0xE929,
    /// <summary>Material glyph U+F7D0.</summary>
    Resume = 0xF7D0,
    /// <summary>Material glyph U+F07C.</summary>
    Reviews = 0xF07C,
    /// <summary>Material glyph U+EFB6.</summary>
    RewardedAds = 0xEFB6,
    /// <summary>Material glyph U+E128.</summary>
    Rheumatology = 0xE128,
    /// <summary>Material glyph U+F898.</summary>
    RibCage = 0xF898,
    /// <summary>Material glyph U+F1F5.</summary>
    RiceBowl = 0xF1F5,
    /// <summary>Material glyph U+F706.</summary>
    RightClick = 0xF706,
    /// <summary>Material glyph U+F705.</summary>
    RightPanelClose = 0xF705,
    /// <summary>Material glyph U+F704.</summary>
    RightPanelOpen = 0xF704,
    /// <summary>Material glyph U+F0DD.</summary>
    RingVolume = 0xF0DD,
    /// <summary>Material glyph U+E9DB.</summary>
    Ripples = 0xE9DB,
    /// <summary>Material glyph U+F472.</summary>
    Road = 0xF472,
    /// <summary>Material glyph U+F882.</summary>
    Robot = 0xF882,
    /// <summary>Material glyph U+F5D0.</summary>
    Robot2 = 0xF5D0,
    /// <summary>Material glyph U+EBA5.</summary>
    Rocket = 0xEBA5,
    /// <summary>Material glyph U+EB9B.</summary>
    RocketLaunch = 0xEB9B,
    /// <summary>Material glyph U+EC12.</summary>
    RollerShades = 0xEC12,
    /// <summary>Material glyph U+EC11.</summary>
    RollerShadesClosed = 0xEC11,
    /// <summary>Material glyph U+EBCD.</summary>
    RollerSkating = 0xEBCD,
    /// <summary>Material glyph U+F201.</summary>
    Roofing = 0xF201,
    /// <summary>Material glyph U+F1B8.</summary>
    RoomPreferences = 0xF1B8,
    /// <summary>Material glyph U+EB49.</summary>
    RoomService = 0xEB49,
    /// <summary>Material glyph U+E418.</summary>
    Rotate90DegreesCcw = 0xE418,
    /// <summary>Material glyph U+EAAB.</summary>
    Rotate90DegreesCw = 0xEAAB,
    /// <summary>Material glyph U+F417.</summary>
    RotateAuto = 0xF417,
    /// <summary>Material glyph U+E419.</summary>
    RotateLeft = 0xE419,
    /// <summary>Material glyph U+E41A.</summary>
    RotateRight = 0xE41A,
    /// <summary>Material glyph U+EB99.</summary>
    RoundaboutLeft = 0xEB99,
    /// <summary>Material glyph U+EBA3.</summary>
    RoundaboutRight = 0xEBA3,
    /// <summary>Material glyph U+E920.</summary>
    RoundedCorner = 0xE920,
    /// <summary>Material glyph U+EACD.</summary>
    Route = 0xEACD,
    /// <summary>Material glyph U+E328.</summary>
    Router = 0xE328,
    /// <summary>Material glyph U+F2F4.</summary>
    RouterOff = 0xF2F4,
    /// <summary>Material glyph U+E20C.</summary>
    Routine = 0xE20C,
    /// <summary>Material glyph U+E921.</summary>
    Rowing = 0xE921,
    /// <summary>Material glyph U+E0E5.</summary>
    RssFeed = 0xE0E5,
    /// <summary>Material glyph U+F055.</summary>
    Rsvp = 0xF055,
    /// <summary>Material glyph U+E9AD.</summary>
    Rtt = 0xE9AD,
    /// <summary>Material glyph U+EB27.</summary>
    Rubric = 0xEB27,
    /// <summary>Material glyph U+F1C2.</summary>
    Rule = 0xF1C2,
    /// <summary>Material glyph U+F1C9.</summary>
    RuleFolder = 0xF1C9,
    /// <summary>Material glyph U+F64C.</summary>
    RuleSettings = 0xF64C,
    /// <summary>Material glyph U+EF6F.</summary>
    RunCircle = 0xEF6F,
    /// <summary>Material glyph U+E51D.</summary>
    RunningWithErrors = 0xE51D,
    /// <summary>Material glyph U+E642.</summary>
    RvHookup = 0xE642,
    /// <summary>Material glyph U+EBEF.</summary>
    SafetyCheck = 0xEBEF,
    /// <summary>Material glyph U+F59D.</summary>
    SafetyCheckOff = 0xF59D,
    /// <summary>Material glyph U+E1CC.</summary>
    SafetyDivider = 0xE1CC,
    /// <summary>Material glyph U+E502.</summary>
    Sailing = 0xE502,
    /// <summary>Material glyph U+F876.</summary>
    Salinity = 0xF876,
    /// <summary>Material glyph U+F21D.</summary>
    Sanitizer = 0xF21D,
    /// <summary>Material glyph U+E562.</summary>
    Satellite = 0xE562,
    /// <summary>Material glyph U+EB3A.</summary>
    SatelliteAlt = 0xEB3A,
    /// <summary>Material glyph U+F6F7.</summary>
    Sauna = 0xF6F7,
    /// <summary>Material glyph U+E161.</summary>
    Save = 0xE161,
    /// <summary>Material glyph U+EB60.</summary>
    SaveAs = 0xEB60,
    /// <summary>Material glyph U+F398.</summary>
    SaveClock = 0xF398,
    /// <summary>Material glyph U+EA11.</summary>
    SavedSearch = 0xEA11,
    /// <summary>Material glyph U+E2EB.</summary>
    Savings = 0xE2EB,
    /// <summary>Material glyph U+EB5F.</summary>
    Scale = 0xEB5F,
    /// <summary>Material glyph U+F74E.</summary>
    Scan = 0xF74E,
    /// <summary>Material glyph U+F74F.</summary>
    ScanDelete = 0xF74F,
    /// <summary>Material glyph U+E329.</summary>
    Scanner = 0xE329,
    /// <summary>Material glyph U+E268.</summary>
    ScatterPlot = 0xE268,
    /// <summary>Material glyph U+E2A7.</summary>
    Scene = 0xE2A7,
    /// <summary>Material glyph U+EA0A.</summary>
    ScheduleSend = 0xEA0A,
    /// <summary>Material glyph U+E4FD.</summary>
    Schema = 0xE4FD,
    /// <summary>Material glyph U+E80C.</summary>
    School = 0xE80C,
    /// <summary>Material glyph U+EA4B.</summary>
    Science = 0xEA4B,
    /// <summary>Material glyph U+F542.</summary>
    ScienceOff = 0xF542,
    /// <summary>Material glyph U+F471.</summary>
    Scooter = 0xF471,
    /// <summary>Material glyph U+E269.</summary>
    Score = 0xE269,
    /// <summary>Material glyph U+EBD0.</summary>
    Scoreboard = 0xEBD0,
    /// <summary>Material glyph U+F679.</summary>
    ScreenRecord = 0xF679,
    /// <summary>Material glyph U+EBEE.</summary>
    ScreenRotationAlt = 0xEBEE,
    /// <summary>Material glyph U+F678.</summary>
    ScreenRotationUp = 0xF678,
    /// <summary>Material glyph U+EF70.</summary>
    ScreenSearchDesktop = 0xEF70,
    /// <summary>Material glyph U+E0E2.</summary>
    ScreenShare = 0xE0E2,
    /// <summary>Material glyph U+F056.</summary>
    Screenshot = 0xF056,
    /// <summary>Material glyph U+F677.</summary>
    ScreenshotFrame = 0xF677,
    /// <summary>Material glyph U+F374.</summary>
    ScreenshotFrame2 = 0xF374,
    /// <summary>Material glyph U+F7D3.</summary>
    ScreenshotKeyboard = 0xF7D3,
    /// <summary>Material glyph U+EC08.</summary>
    ScreenshotMonitor = 0xEC08,
    /// <summary>Material glyph U+F7D2.</summary>
    ScreenshotRegion = 0xF7D2,
    /// <summary>Material glyph U+F697.</summary>
    ScreenshotTablet = 0xF697,
    /// <summary>Material glyph U+F45F.</summary>
    Script = 0xF45F,
    /// <summary>Material glyph U+E9DC.</summary>
    ScrollableHeader = 0xE9DC,
    /// <summary>Material glyph U+EBCE.</summary>
    ScubaDiving = 0xEBCE,
    /// <summary>Material glyph U+E9DD.</summary>
    Sd = 0xE9DD,
    /// <summary>Material glyph U+E623.</summary>
    SdCard = 0xE623,
    /// <summary>Material glyph U+F057.</summary>
    SdCardAlert = 0xF057,
    /// <summary>Material glyph U+E720.</summary>
    Sdk = 0xE720,
    /// <summary>Material glyph U+EF7A.</summary>
    Search = 0xEF7A,
    /// <summary>Material glyph U+F3E5.</summary>
    SearchActivity = 0xF3E5,
    /// <summary>Material glyph U+F800.</summary>
    SearchCheck = 0xF800,
    /// <summary>Material glyph U+F469.</summary>
    SearchCheck2 = 0xF469,
    /// <summary>Material glyph U+EEFA.</summary>
    SearchGear = 0xEEFA,
    /// <summary>Material glyph U+E696.</summary>
    SearchHandsFree = 0xE696,
    /// <summary>Material glyph U+F4BC.</summary>
    SearchInsights = 0xF4BC,
    /// <summary>Material glyph U+EA76.</summary>
    SearchOff = 0xEA76,
    /// <summary>Material glyph U+F331.</summary>
    SeatCoolLeft = 0xF331,
    /// <summary>Material glyph U+F330.</summary>
    SeatCoolRight = 0xF330,
    /// <summary>Material glyph U+F32F.</summary>
    SeatHeatLeft = 0xF32F,
    /// <summary>Material glyph U+F32E.</summary>
    SeatHeatRight = 0xF32E,
    /// <summary>Material glyph U+FFEDA.</summary>
    SeatRead = 0xFFEDA,
    /// <summary>Material glyph U+F32D.</summary>
    SeatVentLeft = 0xF32D,
    /// <summary>Material glyph U+F32C.</summary>
    SeatVentRight = 0xF32C,
    /// <summary>Material glyph U+FFEE1.</summary>
    SeatWindow = 0xFFEE1,
    /// <summary>Material glyph U+E32A.</summary>
    Security = 0xE32A,
    /// <summary>Material glyph U+F503.</summary>
    SecurityKey = 0xF503,
    /// <summary>Material glyph U+E94B.</summary>
    Segment = 0xE94B,
    /// <summary>Material glyph U+F74D.</summary>
    Select = 0xF74D,
    /// <summary>Material glyph U+E162.</summary>
    SelectAll = 0xE162,
    /// <summary>Material glyph U+F1FE.</summary>
    SelectCheckBox = 0xF1FE,
    /// <summary>Material glyph U+F7CF.</summary>
    SelectToSpeak = 0xF7CF,
    /// <summary>Material glyph U+E6FA.</summary>
    SelectWindow = 0xE6FA,
    /// <summary>Material glyph U+F4C8.</summary>
    SelectWindow2 = 0xF4C8,
    /// <summary>Material glyph U+E506.</summary>
    SelectWindowOff = 0xE506,
    /// <summary>Material glyph U+F86D.</summary>
    SelfCare = 0xF86D,
    /// <summary>Material glyph U+EA78.</summary>
    SelfImprovement = 0xEA78,
    /// <summary>Material glyph U+FFF7B.</summary>
    SellCloud = 0xFFF7B,
    /// <summary>Material glyph U+E163.</summary>
    Send = 0xE163,
    /// <summary>Material glyph U+EA0C.</summary>
    SendAndArchive = 0xEA0C,
    /// <summary>Material glyph U+E8B7.</summary>
    SendMoney = 0xE8B7,
    /// <summary>Material glyph U+EADB.</summary>
    SendTimeExtension = 0xEADB,
    /// <summary>Material glyph U+F1B5.</summary>
    SensorDoor = 0xF1B5,
    /// <summary>Material glyph U+EC10.</summary>
    SensorOccupied = 0xEC10,
    /// <summary>Material glyph U+F1B4.</summary>
    SensorWindow = 0xF1B4,
    /// <summary>Material glyph U+E51E.</summary>
    Sensors = 0xE51E,
    /// <summary>Material glyph U+F556.</summary>
    SensorsKrx = 0xF556,
    /// <summary>Material glyph U+F515.</summary>
    SensorsKrxOff = 0xF515,
    /// <summary>Material glyph U+E51F.</summary>
    SensorsOff = 0xE51F,
    /// <summary>Material glyph U+F6A7.</summary>
    SentimentCalm = 0xF6A7,
    /// <summary>Material glyph U+F6A6.</summary>
    SentimentContent = 0xF6A6,
    /// <summary>Material glyph U+E811.</summary>
    SentimentDissatisfied = 0xE811,
    /// <summary>Material glyph U+F6A5.</summary>
    SentimentExcited = 0xF6A5,
    /// <summary>Material glyph U+F194.</summary>
    SentimentExtremelyDissatisfied = 0xF194,
    /// <summary>Material glyph U+F6A4.</summary>
    SentimentFrustrated = 0xF6A4,
    /// <summary>Material glyph U+E812.</summary>
    SentimentNeutral = 0xE812,
    /// <summary>Material glyph U+F6A3.</summary>
    SentimentSad = 0xF6A3,
    /// <summary>Material glyph U+E813.</summary>
    SentimentSatisfied = 0xE813,
    /// <summary>Material glyph U+F6A2.</summary>
    SentimentStressed = 0xF6A2,
    /// <summary>Material glyph U+E814.</summary>
    SentimentVeryDissatisfied = 0xE814,
    /// <summary>Material glyph U+E815.</summary>
    SentimentVerySatisfied = 0xE815,
    /// <summary>Material glyph U+F6A1.</summary>
    SentimentWorried = 0xF6A1,
    /// <summary>Material glyph U+F4AC.</summary>
    Serif = 0xF4AC,
    /// <summary>Material glyph U+F3BD.</summary>
    ServerPerson = 0xF3BD,
    /// <summary>Material glyph U+E717.</summary>
    ServiceToolbox = 0xE717,
    /// <summary>Material glyph U+F1EA.</summary>
    SetMeal = 0xF1EA,
    /// <summary>Material glyph U+E8B8.</summary>
    Settings = 0xE8B8,
    /// <summary>Material glyph U+F05D.</summary>
    SettingsAccessibility = 0xF05D,
    /// <summary>Material glyph U+F835.</summary>
    SettingsAccountBox = 0xF835,
    /// <summary>Material glyph U+F143.</summary>
    SettingsAlert = 0xF143,
    /// <summary>Material glyph U+E8B9.</summary>
    SettingsApplications = 0xE8B9,
    /// <summary>Material glyph U+F625.</summary>
    SettingsBRoll = 0xF625,
    /// <summary>Material glyph U+E8BA.</summary>
    SettingsBackupRestore = 0xE8BA,
    /// <summary>Material glyph U+E8BB.</summary>
    SettingsBluetooth = 0xE8BB,
    /// <summary>Material glyph U+E8BD.</summary>
    SettingsBrightness = 0xE8BD,
    /// <summary>Material glyph U+F624.</summary>
    SettingsCinematicBlur = 0xF624,
    /// <summary>Material glyph U+E8BE.</summary>
    SettingsEthernet = 0xE8BE,
    /// <summary>Material glyph U+F522.</summary>
    SettingsHeart = 0xF522,
    /// <summary>Material glyph U+E8BF.</summary>
    SettingsInputAntenna = 0xE8BF,
    /// <summary>Material glyph U+E8C1.</summary>
    SettingsInputComponent = 0xE8C1,
    /// <summary>Material glyph U+E8C2.</summary>
    SettingsInputHdmi = 0xE8C2,
    /// <summary>Material glyph U+E8C3.</summary>
    SettingsInputSvideo = 0xE8C3,
    /// <summary>Material glyph U+F833.</summary>
    SettingsMotionMode = 0xF833,
    /// <summary>Material glyph U+F832.</summary>
    SettingsNightSight = 0xF832,
    /// <summary>Material glyph U+E8C4.</summary>
    SettingsOverscan = 0xE8C4,
    /// <summary>Material glyph U+F831.</summary>
    SettingsPanorama = 0xF831,
    /// <summary>Material glyph U+E8C5.</summary>
    SettingsPhone = 0xE8C5,
    /// <summary>Material glyph U+F834.</summary>
    SettingsPhotoCamera = 0xF834,
    /// <summary>Material glyph U+E8C6.</summary>
    SettingsPower = 0xE8C6,
    /// <summary>Material glyph U+E8C7.</summary>
    SettingsRemote = 0xE8C7,
    /// <summary>Material glyph U+FFEDF.</summary>
    SettingsScreen = 0xFFEDF,
    /// <summary>Material glyph U+EF2D.</summary>
    SettingsSeating = 0xEF2D,
    /// <summary>Material glyph U+F623.</summary>
    SettingsSlowMotion = 0xF623,
    /// <summary>Material glyph U+F05E.</summary>
    SettingsSuggest = 0xF05E,
    /// <summary>Material glyph U+E1C3.</summary>
    SettingsSystemDaydream = 0xE1C3,
    /// <summary>Material glyph U+F622.</summary>
    SettingsTimelapse = 0xF622,
    /// <summary>Material glyph U+F621.</summary>
    SettingsVideoCamera = 0xF621,
    /// <summary>Material glyph U+E8C8.</summary>
    SettingsVoice = 0xE8C8,
    /// <summary>Material glyph U+E2AC.</summary>
    SettopComponent = 0xE2AC,
    /// <summary>Material glyph U+EBD3.</summary>
    SevereCold = 0xEBD3,
    /// <summary>Material glyph U+FFF73.</summary>
    Shades = 0xFFF73,
    /// <summary>Material glyph U+FFF74.</summary>
    ShadesClosed = 0xFFF74,
    /// <summary>Material glyph U+E9DF.</summary>
    Shadow = 0xE9DF,
    /// <summary>Material glyph U+F584.</summary>
    ShadowAdd = 0xF584,
    /// <summary>Material glyph U+F583.</summary>
    ShadowMinus = 0xF583,
    /// <summary>Material glyph U+F8D3.</summary>
    ShapeLine = 0xF8D3,
    /// <summary>Material glyph U+EB01.</summary>
    ShapeRecognition = 0xEB01,
    /// <summary>Material glyph U+E602.</summary>
    Shapes = 0xE602,
    /// <summary>Material glyph U+E80D.</summary>
    Share = 0xE80D,
    /// <summary>Material glyph U+E5F7.</summary>
    ShareEta = 0xE5F7,
    /// <summary>Material glyph U+F05F.</summary>
    ShareLocation = 0xF05F,
    /// <summary>Material glyph U+F6CB.</summary>
    ShareOff = 0xF6CB,
    /// <summary>Material glyph U+F8A4.</summary>
    ShareReviews = 0xF8A4,
    /// <summary>Material glyph U+F613.</summary>
    ShareWindows = 0xF613,
    /// <summary>Material glyph U+F225.</summary>
    ShavedIce = 0xF225,
    /// <summary>Material glyph U+FFE9D.</summary>
    SheetsColumnSwap = 0xFFE9D,
    /// <summary>Material glyph U+F823.</summary>
    SheetsRtl = 0xF823,
    /// <summary>Material glyph U+F703.</summary>
    ShelfAutoHide = 0xF703,
    /// <summary>Material glyph U+F702.</summary>
    ShelfPosition = 0xF702,
    /// <summary>Material glyph U+F86E.</summary>
    Shelves = 0xF86E,
    /// <summary>Material glyph U+E9E0.</summary>
    Shield = 0xE9E0,
    /// <summary>Material glyph U+FFF30.</summary>
    ShieldCard = 0xFFF30,
    /// <summary>Material glyph U+F686.</summary>
    ShieldLock = 0xF686,
    /// <summary>Material glyph U+F592.</summary>
    ShieldLocked = 0xF592,
    /// <summary>Material glyph U+EAA9.</summary>
    ShieldMoon = 0xEAA9,
    /// <summary>Material glyph U+F650.</summary>
    ShieldPerson = 0xF650,
    /// <summary>Material glyph U+F529.</summary>
    ShieldQuestion = 0xF529,
    /// <summary>Material glyph U+FFF2F.</summary>
    ShieldRadar = 0xFFF2F,
    /// <summary>Material glyph U+F2AD.</summary>
    ShieldToggle = 0xF2AD,
    /// <summary>Material glyph U+F30F.</summary>
    ShieldWatch = 0xF30F,
    /// <summary>Material glyph U+E78F.</summary>
    ShieldWithHeart = 0xE78F,
    /// <summary>Material glyph U+E78D.</summary>
    ShieldWithHouse = 0xE78D,
    /// <summary>Material glyph U+E5F2.</summary>
    Shift = 0xE5F2,
    /// <summary>Material glyph U+F7AE.</summary>
    ShiftLock = 0xF7AE,
    /// <summary>Material glyph U+F483.</summary>
    ShiftLockOff = 0xF483,
    /// <summary>Material glyph U+FFFB3.</summary>
    ShoeCleats = 0xFFFB3,
    /// <summary>Material glyph U+E8C9.</summary>
    Shop = 0xE8C9,
    /// <summary>Material glyph U+E8CA.</summary>
    Shop2 = 0xE8CA,
    /// <summary>Material glyph U+F1CC.</summary>
    ShoppingBag = 0xF1CC,
    /// <summary>Material glyph U+F39A.</summary>
    ShoppingBagSpeed = 0xF39A,
    /// <summary>Material glyph U+E8CB.</summary>
    ShoppingBasket = 0xE8CB,
    /// <summary>Material glyph U+EB88.</summary>
    ShoppingCartCheckout = 0xEB88,
    /// <summary>Material glyph U+F4F7.</summary>
    ShoppingCartOff = 0xF4F7,
    /// <summary>Material glyph U+EFB7.</summary>
    Shoppingmode = 0xEFB7,
    /// <summary>Material glyph U+E4D0.</summary>
    ShortStay = 0xE4D0,
    /// <summary>Material glyph U+E261.</summary>
    ShortText = 0xE261,
    /// <summary>Material glyph U+E6E1.</summary>
    ShowChart = 0xE6E1,
    /// <summary>Material glyph U+F061.</summary>
    Shower = 0xF061,
    /// <summary>Material glyph U+E043.</summary>
    Shuffle = 0xE043,
    /// <summary>Material glyph U+E9E1.</summary>
    ShuffleOn = 0xE9E1,
    /// <summary>Material glyph U+E43D.</summary>
    ShutterSpeed = 0xE43D,
    /// <summary>Material glyph U+F57E.</summary>
    ShutterSpeedAdd = 0xF57E,
    /// <summary>Material glyph U+F57D.</summary>
    ShutterSpeedMinus = 0xF57D,
    /// <summary>Material glyph U+F220.</summary>
    Sick = 0xF220,
    /// <summary>Material glyph U+E9E2.</summary>
    SideNavigation = 0xE9E2,
    /// <summary>Material glyph U+EBE5.</summary>
    SignLanguage = 0xEBE5,
    /// <summary>Material glyph U+F258.</summary>
    SignLanguage2 = 0xF258,
    /// <summary>Material glyph U+FFEE4.</summary>
    SignLanguageOff = 0xFFEE4,
    /// <summary>Material glyph U+F0A8.</summary>
    SignalCellular0Bar = 0xF0A8,
    /// <summary>Material glyph U+F0A9.</summary>
    SignalCellular1Bar = 0xF0A9,
    /// <summary>Material glyph U+F0AA.</summary>
    SignalCellular2Bar = 0xF0AA,
    /// <summary>Material glyph U+F0AB.</summary>
    SignalCellular3Bar = 0xF0AB,
    /// <summary>Material glyph U+E1C8.</summary>
    SignalCellular4Bar = 0xE1C8,
    /// <summary>Material glyph U+F7A9.</summary>
    SignalCellularAdd = 0xF7A9,
    /// <summary>Material glyph U+E202.</summary>
    SignalCellularAlt = 0xE202,
    /// <summary>Material glyph U+EBDF.</summary>
    SignalCellularAlt1Bar = 0xEBDF,
    /// <summary>Material glyph U+EBE3.</summary>
    SignalCellularAlt2Bar = 0xEBE3,
    /// <summary>Material glyph U+FFF8A.</summary>
    SignalCellularAltOff = 0xFFF8A,
    /// <summary>Material glyph U+F0AC.</summary>
    SignalCellularConnectedNoInternet0Bar = 0xF0AC,
    /// <summary>Material glyph U+E1CD.</summary>
    SignalCellularConnectedNoInternet4Bar = 0xE1CD,
    /// <summary>Material glyph U+F062.</summary>
    SignalCellularNodata = 0xF062,
    /// <summary>Material glyph U+E1CF.</summary>
    SignalCellularNull = 0xE1CF,
    /// <summary>Material glyph U+E1D0.</summary>
    SignalCellularOff = 0xE1D0,
    /// <summary>Material glyph U+F5A7.</summary>
    SignalCellularPause = 0xF5A7,
    /// <summary>Material glyph U+F239.</summary>
    SignalDisconnected = 0xF239,
    /// <summary>Material glyph U+F0B0.</summary>
    SignalWifi0Bar = 0xF0B0,
    /// <summary>Material glyph U+F065.</summary>
    SignalWifi4Bar = 0xF065,
    /// <summary>Material glyph U+E1E1.</summary>
    SignalWifi4BarLock = 0xE1E1,
    /// <summary>Material glyph U+F064.</summary>
    SignalWifiBad = 0xF064,
    /// <summary>Material glyph U+E1DA.</summary>
    SignalWifiOff = 0xE1DA,
    /// <summary>Material glyph U+F0EF.</summary>
    SignalWifiStatusbarNotConnected = 0xF0EF,
    /// <summary>Material glyph U+F067.</summary>
    SignalWifiStatusbarNull = 0xF067,
    /// <summary>Material glyph U+F74C.</summary>
    Signature = 0xF74C,
    /// <summary>Material glyph U+EB91.</summary>
    Signpost = 0xEB91,
    /// <summary>Material glyph U+E32B.</summary>
    SimCard = 0xE32B,
    /// <summary>Material glyph U+F068.</summary>
    SimCardDownload = 0xF068,
    /// <summary>Material glyph U+FFEC1.</summary>
    SimCardLock = 0xFFEC1,
    /// <summary>Material glyph U+F3E1.</summary>
    Simulation = 0xF3E1,
    /// <summary>Material glyph U+FFED9.</summary>
    SingleArrow = 0xFFED9,
    /// <summary>Material glyph U+EA48.</summary>
    SingleBed = 0xEA48,
    /// <summary>Material glyph U+F069.</summary>
    Sip = 0xF069,
    /// <summary>Material glyph U+F3A7.</summary>
    Siren = 0xF3A7,
    /// <summary>Material glyph U+F3A6.</summary>
    SirenCheck = 0xF3A6,
    /// <summary>Material glyph U+F3A5.</summary>
    SirenOpen = 0xF3A5,
    /// <summary>Material glyph U+F3A4.</summary>
    SirenQuestion = 0xF3A4,
    /// <summary>Material glyph U+E511.</summary>
    Skateboarding = 0xE511,
    /// <summary>Material glyph U+F899.</summary>
    Skeleton = 0xF899,
    /// <summary>Material glyph U+F543.</summary>
    Skillet = 0xF543,
    /// <summary>Material glyph U+F544.</summary>
    SkilletCooktop = 0xF544,
    /// <summary>Material glyph U+E044.</summary>
    SkipNext = 0xE044,
    /// <summary>Material glyph U+E045.</summary>
    SkipPrevious = 0xE045,
    /// <summary>Material glyph U+F89A.</summary>
    Skull = 0xF89A,
    /// <summary>Material glyph U+F370.</summary>
    SkullList = 0xF370,
    /// <summary>Material glyph U+F4AB.</summary>
    SlabSerif = 0xF4AB,
    /// <summary>Material glyph U+E512.</summary>
    Sledding = 0xE512,
    /// <summary>Material glyph U+E213.</summary>
    Sleep = 0xE213,
    /// <summary>Material glyph U+F6B7.</summary>
    SleepScore = 0xF6B7,
    /// <summary>Material glyph U+F822.</summary>
    SlideLibrary = 0xF822,
    /// <summary>Material glyph U+E9E3.</summary>
    Sliders = 0xE9E3,
    /// <summary>Material glyph U+E41B.</summary>
    Slideshow = 0xE41B,
    /// <summary>Material glyph U+E068.</summary>
    SlowMotionVideo = 0xE068,
    /// <summary>Material glyph U+F1C1.</summary>
    SmartButton = 0xF1C1,
    /// <summary>Material glyph U+F4A5.</summary>
    SmartCardReader = 0xF4A5,
    /// <summary>Material glyph U+F4A6.</summary>
    SmartCardReaderOff = 0xF4A6,
    /// <summary>Material glyph U+F06A.</summary>
    SmartDisplay = 0xF06A,
    /// <summary>Material glyph U+E844.</summary>
    SmartOutlet = 0xE844,
    /// <summary>Material glyph U+F06C.</summary>
    SmartToy = 0xF06C,
    /// <summary>Material glyph U+F74B.</summary>
    SmbShare = 0xF74B,
    /// <summary>Material glyph U+EB4A.</summary>
    SmokeFree = 0xEB4A,
    /// <summary>Material glyph U+EB4B.</summary>
    SmokingRooms = 0xEB4B,
    /// <summary>Material glyph U+E625.</summary>
    Sms = 0xE625,
    /// <summary>Material glyph U+FFEDE.</summary>
    Snail = 0xFFEDE,
    /// <summary>Material glyph U+F1C7.</summary>
    SnippetFolder = 0xF1C7,
    /// <summary>Material glyph U+E046.</summary>
    Snooze = 0xE046,
    /// <summary>Material glyph U+E513.</summary>
    Snowboarding = 0xE513,
    /// <summary>Material glyph U+ED5B.</summary>
    Snowflake = 0xED5B,
    /// <summary>Material glyph U+E80F.</summary>
    Snowing = 0xE80F,
    /// <summary>Material glyph U+F61C.</summary>
    SnowingHeavy = 0xF61C,
    /// <summary>Material glyph U+E503.</summary>
    Snowmobile = 0xE503,
    /// <summary>Material glyph U+E514.</summary>
    Snowshoeing = 0xE514,
    /// <summary>Material glyph U+F1B2.</summary>
    Soap = 0xF1B2,
    /// <summary>Material glyph U+EF36.</summary>
    Soba = 0xEF36,
    /// <summary>Material glyph U+E1CB.</summary>
    SocialDistance = 0xE1CB,
    /// <summary>Material glyph U+F6A0.</summary>
    SocialLeaderboard = 0xF6A0,
    /// <summary>Material glyph U+EC0F.</summary>
    SolarPower = 0xEC0F,
    /// <summary>Material glyph U+EF35.</summary>
    SoloDining = 0xEF35,
    /// <summary>Material glyph U+E164.</summary>
    Sort = 0xE164,
    /// <summary>Material glyph U+E053.</summary>
    SortByAlpha = 0xE053,
    /// <summary>Material glyph U+EBF7.</summary>
    Sos = 0xEBF7,
    /// <summary>Material glyph U+F149.</summary>
    SoundDetectionDogBarking = 0xF149,
    /// <summary>Material glyph U+F14A.</summary>
    SoundDetectionGlassBreak = 0xF14A,
    /// <summary>Material glyph U+F14B.</summary>
    SoundDetectionLoudSound = 0xF14B,
    /// <summary>Material glyph U+F6B4.</summary>
    SoundSampler = 0xF6B4,
    /// <summary>Material glyph U+FFF72.</summary>
    Soundbar = 0xFFF72,
    /// <summary>Material glyph U+E7D3.</summary>
    SoupKitchen = 0xE7D3,
    /// <summary>Material glyph U+F1C8.</summary>
    Source = 0xF1C8,
    /// <summary>Material glyph U+E527.</summary>
    SourceEnvironment = 0xE527,
    /// <summary>Material glyph U+E12D.</summary>
    SourceNotes = 0xE12D,
    /// <summary>Material glyph U+F1E3.</summary>
    South = 0xF1E3,
    /// <summary>Material glyph U+E7E4.</summary>
    SouthAmerica = 0xE7E4,
    /// <summary>Material glyph U+F1E4.</summary>
    SouthEast = 0xF1E4,
    /// <summary>Material glyph U+F1E5.</summary>
    SouthWest = 0xF1E5,
    /// <summary>Material glyph U+EB4C.</summary>
    Spa = 0xEB4C,
    /// <summary>Material glyph U+E256.</summary>
    SpaceBar = 0xE256,
    /// <summary>Material glyph U+E66B.</summary>
    SpaceDashboard = 0xE66B,
    /// <summary>Material glyph U+FFF8C.</summary>
    SpaceDashboard2 = 0xFFF8C,
    /// <summary>Material glyph U+EBEB.</summary>
    SpatialAudio = 0xEBEB,
    /// <summary>Material glyph U+EBE8.</summary>
    SpatialAudioOff = 0xEBE8,
    /// <summary>Material glyph U+FFEB6.</summary>
    SpatialGallery = 0xFFEB6,
    /// <summary>Material glyph U+F4CF.</summary>
    SpatialSpeaker = 0xF4CF,
    /// <summary>Material glyph U+EBEA.</summary>
    SpatialTracking = 0xEBEA,
    /// <summary>Material glyph U+E32D.</summary>
    Speaker = 0xE32D,
    /// <summary>Material glyph U+FFF71.</summary>
    Speaker2 = 0xFFF71,
    /// <summary>Material glyph U+FFEB7.</summary>
    Speaker3 = 0xFFEB7,
    /// <summary>Material glyph U+E32E.</summary>
    SpeakerGroup = 0xE32E,
    /// <summary>Material glyph U+E8CD.</summary>
    SpeakerNotes = 0xE8CD,
    /// <summary>Material glyph U+E92A.</summary>
    SpeakerNotesOff = 0xE92A,
    /// <summary>Material glyph U+E0D2.</summary>
    SpeakerPhone = 0xE0D2,
    /// <summary>Material glyph U+F74A.</summary>
    SpecialCharacter = 0xF74A,
    /// <summary>Material glyph U+F872.</summary>
    SpecificGravity = 0xF872,
    /// <summary>Material glyph U+F8A7.</summary>
    SpeechToText = 0xF8A7,
    /// <summary>Material glyph U+FFEC9.</summary>
    SpeechToText2 = 0xFFEC9,
    /// <summary>Material glyph U+E9E4.</summary>
    Speed = 0xE9E4,
    /// <summary>Material glyph U+F4D4.</summary>
    Speed025 = 0xF4D4,
    /// <summary>Material glyph U+F498.</summary>
    Speed02X = 0xF498,
    /// <summary>Material glyph U+F4E2.</summary>
    Speed05 = 0xF4E2,
    /// <summary>Material glyph U+F497.</summary>
    Speed05X = 0xF497,
    /// <summary>Material glyph U+F4D3.</summary>
    Speed075 = 0xF4D3,
    /// <summary>Material glyph U+F496.</summary>
    Speed07X = 0xF496,
    /// <summary>Material glyph U+F4E1.</summary>
    Speed12 = 0xF4E1,
    /// <summary>Material glyph U+F4D2.</summary>
    Speed125 = 0xF4D2,
    /// <summary>Material glyph U+F495.</summary>
    Speed12X = 0xF495,
    /// <summary>Material glyph U+F4E0.</summary>
    Speed15 = 0xF4E0,
    /// <summary>Material glyph U+F494.</summary>
    Speed15X = 0xF494,
    /// <summary>Material glyph U+F4D1.</summary>
    Speed175 = 0xF4D1,
    /// <summary>Material glyph U+F493.</summary>
    Speed17X = 0xF493,
    /// <summary>Material glyph U+FFF38.</summary>
    Speed2 = 0xFFF38,
    /// <summary>Material glyph U+F4EB.</summary>
    Speed2X = 0xF4EB,
    /// <summary>Material glyph U+FFF37.</summary>
    Speed3 = 0xFFF37,
    /// <summary>Material glyph U+FFF36.</summary>
    Speed4 = 0xFFF36,
    /// <summary>Material glyph U+FFE94.</summary>
    Speed4Progress = 0xFFE94,
    /// <summary>Material glyph U+F470.</summary>
    SpeedCamera = 0xF470,
    /// <summary>Material glyph U+E8CE.</summary>
    Spellcheck = 0xE8CE,
    /// <summary>Material glyph U+F3BF.</summary>
    SplitScene = 0xF3BF,
    /// <summary>Material glyph U+FFEF7.</summary>
    SplitScene2 = 0xFFEF7,
    /// <summary>Material glyph U+F2FF.</summary>
    SplitSceneDown = 0xF2FF,
    /// <summary>Material glyph U+F2FE.</summary>
    SplitSceneLeft = 0xF2FE,
    /// <summary>Material glyph U+F2FD.</summary>
    SplitSceneRight = 0xF2FD,
    /// <summary>Material glyph U+F2FC.</summary>
    SplitSceneUp = 0xF2FC,
    /// <summary>Material glyph U+F06D.</summary>
    Splitscreen = 0xF06D,
    /// <summary>Material glyph U+F4FD.</summary>
    SplitscreenAdd = 0xF4FD,
    /// <summary>Material glyph U+F676.</summary>
    SplitscreenBottom = 0xF676,
    /// <summary>Material glyph U+F459.</summary>
    SplitscreenLandscape = 0xF459,
    /// <summary>Material glyph U+FFFBA.</summary>
    SplitscreenLandscapeAdd = 0xFFFBA,
    /// <summary>Material glyph U+F675.</summary>
    SplitscreenLeft = 0xF675,
    /// <summary>Material glyph U+F458.</summary>
    SplitscreenPortrait = 0xF458,
    /// <summary>Material glyph U+F674.</summary>
    SplitscreenRight = 0xF674,
    /// <summary>Material glyph U+F673.</summary>
    SplitscreenTop = 0xF673,
    /// <summary>Material glyph U+F4FC.</summary>
    SplitscreenVerticalAdd = 0xF4FC,
    /// <summary>Material glyph U+F6DB.</summary>
    Spo2 = 0xF6DB,
    /// <summary>Material glyph U+E9A7.</summary>
    Spoke = 0xE9A7,
    /// <summary>Material glyph U+EA30.</summary>
    Sports = 0xEA30,
    /// <summary>Material glyph U+EFB8.</summary>
    SportsAndOutdoors = 0xEFB8,
    /// <summary>Material glyph U+F1F3.</summary>
    SportsBar = 0xF1F3,
    /// <summary>Material glyph U+EA51.</summary>
    SportsBaseball = 0xEA51,
    /// <summary>Material glyph U+EA26.</summary>
    SportsBasketball = 0xEA26,
    /// <summary>Material glyph U+EA27.</summary>
    SportsCricket = 0xEA27,
    /// <summary>Material glyph U+EA28.</summary>
    SportsEsports = 0xEA28,
    /// <summary>Material glyph U+EA29.</summary>
    SportsFootball = 0xEA29,
    /// <summary>Material glyph U+EA2A.</summary>
    SportsGolf = 0xEA2A,
    /// <summary>Material glyph U+EBC4.</summary>
    SportsGymnastics = 0xEBC4,
    /// <summary>Material glyph U+EA33.</summary>
    SportsHandball = 0xEA33,
    /// <summary>Material glyph U+EA2B.</summary>
    SportsHockey = 0xEA2B,
    /// <summary>Material glyph U+EA34.</summary>
    SportsKabaddi = 0xEA34,
    /// <summary>Material glyph U+EAE9.</summary>
    SportsMartialArts = 0xEAE9,
    /// <summary>Material glyph U+EA2C.</summary>
    SportsMma = 0xEA2C,
    /// <summary>Material glyph U+EA2D.</summary>
    SportsMotorsports = 0xEA2D,
    /// <summary>Material glyph U+EA2E.</summary>
    SportsRugby = 0xEA2E,
    /// <summary>Material glyph U+F06E.</summary>
    SportsScore = 0xF06E,
    /// <summary>Material glyph U+EA2F.</summary>
    SportsSoccer = 0xEA2F,
    /// <summary>Material glyph U+EA32.</summary>
    SportsTennis = 0xEA32,
    /// <summary>Material glyph U+EA31.</summary>
    SportsVolleyball = 0xEA31,
    /// <summary>Material glyph U+E29A.</summary>
    Sprinkler = 0xE29A,
    /// <summary>Material glyph U+F81F.</summary>
    Sprint = 0xF81F,
    /// <summary>Material glyph U+FFF95.</summary>
    Sql = 0xFFF95,
    /// <summary>Material glyph U+EB36.</summary>
    Square = 0xEB36,
    /// <summary>Material glyph U+EEC7.</summary>
    SquareCircle = 0xEEC7,
    /// <summary>Material glyph U+F3B3.</summary>
    SquareDot = 0xF3B3,
    /// <summary>Material glyph U+EA49.</summary>
    SquareFoot = 0xEA49,
    /// <summary>Material glyph U+EB66.</summary>
    SsidChart = 0xEB66,
    /// <summary>Material glyph U+F609.</summary>
    Stack = 0xF609,
    /// <summary>Material glyph U+F359.</summary>
    StackGroup = 0xF359,
    /// <summary>Material glyph U+F41C.</summary>
    StackHexagon = 0xF41C,
    /// <summary>Material glyph U+F608.</summary>
    StackOff = 0xF608,
    /// <summary>Material glyph U+F607.</summary>
    StackStar = 0xF607,
    /// <summary>Material glyph U+E9E6.</summary>
    StackedBarChart = 0xE9E6,
    /// <summary>Material glyph U+E6C7.</summary>
    StackedEmail = 0xE6C7,
    /// <summary>Material glyph U+E6C9.</summary>
    StackedInbox = 0xE6C9,
    /// <summary>Material glyph U+F22B.</summary>
    StackedLineChart = 0xF22B,
    /// <summary>Material glyph U+F500.</summary>
    Stacks = 0xF500,
    /// <summary>Material glyph U+F135.</summary>
    StadiaController = 0xF135,
    /// <summary>Material glyph U+EB90.</summary>
    Stadium = 0xEB90,
    /// <summary>Material glyph U+F1A9.</summary>
    Stairs = 0xF1A9,
    /// <summary>Material glyph U+F46C.</summary>
    Stairs2 = 0xF46C,
    /// <summary>Material glyph U+E839.</summary>
    StarHalf = 0xE839,
    /// <summary>Material glyph U+F0EC.</summary>
    StarRate = 0xF0EC,
    /// <summary>Material glyph U+EC45.</summary>
    StarRateHalf = 0xEC45,
    /// <summary>Material glyph U+F31D.</summary>
    StarShine = 0xF31D,
    /// <summary>Material glyph U+E8D0.</summary>
    Stars = 0xE8D0,
    /// <summary>Material glyph U+F31C.</summary>
    Stars2 = 0xF31C,
    /// <summary>Material glyph U+E089.</summary>
    Start = 0xE089,
    /// <summary>Material glyph U+E697.</summary>
    Stat0 = 0xE697,
    /// <summary>Material glyph U+E698.</summary>
    Stat1 = 0xE698,
    /// <summary>Material glyph U+E699.</summary>
    Stat2 = 0xE699,
    /// <summary>Material glyph U+E69A.</summary>
    Stat3 = 0xE69A,
    /// <summary>Material glyph U+E69B.</summary>
    StatMinus1 = 0xE69B,
    /// <summary>Material glyph U+E69C.</summary>
    StatMinus2 = 0xE69C,
    /// <summary>Material glyph U+E69D.</summary>
    StatMinus3 = 0xE69D,
    /// <summary>Material glyph U+FFEBD.</summary>
    SteeringWheelCool = 0xFFEBD,
    /// <summary>Material glyph U+F32B.</summary>
    SteeringWheelHeat = 0xF32B,
    /// <summary>Material glyph U+F6FE.</summary>
    Step = 0xF6FE,
    /// <summary>Material glyph U+F701.</summary>
    StepInto = 0xF701,
    /// <summary>Material glyph U+F700.</summary>
    StepOut = 0xF700,
    /// <summary>Material glyph U+F6FF.</summary>
    StepOver = 0xF6FF,
    /// <summary>Material glyph U+E9E7.</summary>
    Steppers = 0xE9E7,
    /// <summary>Material glyph U+F6DA.</summary>
    Steps = 0xF6DA,
    /// <summary>Material glyph U+F805.</summary>
    Stethoscope = 0xF805,
    /// <summary>Material glyph U+F807.</summary>
    StethoscopeArrow = 0xF807,
    /// <summary>Material glyph U+F806.</summary>
    StethoscopeCheck = 0xF806,
    /// <summary>Material glyph U+E707.</summary>
    Sticker = 0xE707,
    /// <summary>Material glyph U+EEC2.</summary>
    StickerAdd = 0xEEC2,
    /// <summary>Material glyph U+E9E8.</summary>
    StickyNote = 0xE9E8,
    /// <summary>Material glyph U+F1FC.</summary>
    StickyNote2 = 0xF1FC,
    /// <summary>Material glyph U+F570.</summary>
    StockMedia = 0xF570,
    /// <summary>Material glyph U+F545.</summary>
    Stockpot = 0xF545,
    /// <summary>Material glyph U+E047.</summary>
    Stop = 0xE047,
    /// <summary>Material glyph U+EF71.</summary>
    StopCircle = 0xEF71,
    /// <summary>Material glyph U+E0E3.</summary>
    StopScreenShare = 0xE0E3,
    /// <summary>Material glyph U+E1DB.</summary>
    Storage = 0xE1DB,
    /// <summary>Material glyph U+E8D1.</summary>
    Store = 0xE8D1,
    /// <summary>Material glyph U+EA12.</summary>
    Storefront = 0xEA12,
    /// <summary>Material glyph U+F070.</summary>
    Storm = 0xF070,
    /// <summary>Material glyph U+EB95.</summary>
    Straight = 0xEB95,
    /// <summary>Material glyph U+E41C.</summary>
    Straighten = 0xE41C,
    /// <summary>Material glyph U+F5DF.</summary>
    Strategy = 0xF5DF,
    /// <summary>Material glyph U+E9E9.</summary>
    Stream = 0xE9E9,
    /// <summary>Material glyph U+E56E.</summary>
    Streetview = 0xE56E,
    /// <summary>Material glyph U+F6D9.</summary>
    StressManagement = 0xF6D9,
    /// <summary>Material glyph U+E257.</summary>
    StrikethroughS = 0xE257,
    /// <summary>Material glyph U+F749.</summary>
    StrokeFull = 0xF749,
    /// <summary>Material glyph U+F748.</summary>
    StrokePartial = 0xF748,
    /// <summary>Material glyph U+F1AE.</summary>
    Stroller = 0xF1AE,
    /// <summary>Material glyph U+E41D.</summary>
    Style = 0xE41D,
    /// <summary>Material glyph U+E273.</summary>
    Styler = 0xE273,
    /// <summary>Material glyph U+F604.</summary>
    Stylus = 0xF604,
    /// <summary>Material glyph U+F366.</summary>
    StylusBrush = 0xF366,
    /// <summary>Material glyph U+F365.</summary>
    StylusFountainPen = 0xF365,
    /// <summary>Material glyph U+F364.</summary>
    StylusHighlighter = 0xF364,
    /// <summary>Material glyph U+F747.</summary>
    StylusLaserPointer = 0xF747,
    /// <summary>Material glyph U+F603.</summary>
    StylusNote = 0xF603,
    /// <summary>Material glyph U+F363.</summary>
    StylusPen = 0xF363,
    /// <summary>Material glyph U+F362.</summary>
    StylusPencil = 0xF362,
    /// <summary>Material glyph U+E5D9.</summary>
    SubdirectoryArrowLeft = 0xE5D9,
    /// <summary>Material glyph U+E5DA.</summary>
    SubdirectoryArrowRight = 0xE5DA,
    /// <summary>Material glyph U+E9EA.</summary>
    Subheader = 0xE9EA,
    /// <summary>Material glyph U+E8D2.</summary>
    Subject = 0xE8D2,
    /// <summary>Material glyph U+F111.</summary>
    Subscript = 0xF111,
    /// <summary>Material glyph U+E064.</summary>
    Subscriptions = 0xE064,
    /// <summary>Material glyph U+E048.</summary>
    Subtitles = 0xE048,
    /// <summary>Material glyph U+F355.</summary>
    SubtitlesGear = 0xF355,
    /// <summary>Material glyph U+EF72.</summary>
    SubtitlesOff = 0xEF72,
    /// <summary>Material glyph U+E56F.</summary>
    Subway = 0xE56F,
    /// <summary>Material glyph U+F287.</summary>
    SubwayWalk = 0xF287,
    /// <summary>Material glyph U+FFF70.</summary>
    Subwoofer = 0xFFF70,
    /// <summary>Material glyph U+F071.</summary>
    Summarize = 0xF071,
    /// <summary>Material glyph U+E81A.</summary>
    Sunny = 0xE81A,
    /// <summary>Material glyph U+E819.</summary>
    SunnySnowing = 0xE819,
    /// <summary>Material glyph U+F112.</summary>
    Superscript = 0xF112,
    /// <summary>Material glyph U+E939.</summary>
    SupervisedUserCircle = 0xE939,
    /// <summary>Material glyph U+F60E.</summary>
    SupervisedUserCircleOff = 0xF60E,
    /// <summary>Material glyph U+E8D3.</summary>
    SupervisorAccount = 0xE8D3,
    /// <summary>Material glyph U+EF73.</summary>
    Support = 0xEF73,
    /// <summary>Material glyph U+F0E2.</summary>
    SupportAgent = 0xF0E2,
    /// <summary>Material glyph U+E515.</summary>
    Surfing = 0xE515,
    /// <summary>Material glyph U+E131.</summary>
    Surgical = 0xE131,
    /// <summary>Material glyph U+E049.</summary>
    SurroundSound = 0xE049,
    /// <summary>Material glyph U+E0D7.</summary>
    SwapCalls = 0xE0D7,
    /// <summary>Material glyph U+E69E.</summary>
    SwapDrivingApps = 0xE69E,
    /// <summary>Material glyph U+E69F.</summary>
    SwapDrivingAppsWheel = 0xE69F,
    /// <summary>Material glyph U+E8D4.</summary>
    SwapHoriz = 0xE8D4,
    /// <summary>Material glyph U+E933.</summary>
    SwapHorizontalCircle = 0xE933,
    /// <summary>Material glyph U+E8D6.</summary>
    SwapVerticalCircle = 0xE8D6,
    /// <summary>Material glyph U+E6AC.</summary>
    Sweep = 0xE6AC,
    /// <summary>Material glyph U+E9EC.</summary>
    Swipe = 0xE9EC,
    /// <summary>Material glyph U+EB53.</summary>
    SwipeDown = 0xEB53,
    /// <summary>Material glyph U+EB30.</summary>
    SwipeDownAlt = 0xEB30,
    /// <summary>Material glyph U+EB59.</summary>
    SwipeLeft = 0xEB59,
    /// <summary>Material glyph U+FFF94.</summary>
    SwipeLeft2 = 0xFFF94,
    /// <summary>Material glyph U+EB33.</summary>
    SwipeLeftAlt = 0xEB33,
    /// <summary>Material glyph U+EB52.</summary>
    SwipeRight = 0xEB52,
    /// <summary>Material glyph U+FFF93.</summary>
    SwipeRight2 = 0xFFF93,
    /// <summary>Material glyph U+EB56.</summary>
    SwipeRightAlt = 0xEB56,
    /// <summary>Material glyph U+EB2E.</summary>
    SwipeUp = 0xEB2E,
    /// <summary>Material glyph U+EB35.</summary>
    SwipeUpAlt = 0xEB35,
    /// <summary>Material glyph U+EB51.</summary>
    SwipeVertical = 0xEB51,
    /// <summary>Material glyph U+E1F4.</summary>
    Switch = 0xE1F4,
    /// <summary>Material glyph U+F6FD.</summary>
    SwitchAccess = 0xF6FD,
    /// <summary>Material glyph U+F506.</summary>
    SwitchAccess2 = 0xF506,
    /// <summary>Material glyph U+F34D.</summary>
    SwitchAccess3 = 0xF34D,
    /// <summary>Material glyph U+E7E1.</summary>
    SwitchAccessShortcut = 0xE7E1,
    /// <summary>Material glyph U+E7E2.</summary>
    SwitchAccessShortcutAdd = 0xE7E2,
    /// <summary>Material glyph U+E9ED.</summary>
    SwitchAccount = 0xE9ED,
    /// <summary>Material glyph U+E41E.</summary>
    SwitchCamera = 0xE41E,
    /// <summary>Material glyph U+F1D1.</summary>
    SwitchLeft = 0xF1D1,
    /// <summary>Material glyph U+FFF6F.</summary>
    SwitchOff = 0xFFF6F,
    /// <summary>Material glyph U+F1D2.</summary>
    SwitchRight = 0xF1D2,
    /// <summary>Material glyph U+E41F.</summary>
    SwitchVideo = 0xE41F,
    /// <summary>Material glyph U+E733.</summary>
    Switches = 0xE733,
    /// <summary>Material glyph U+F5DE.</summary>
    SwordRose = 0xF5DE,
    /// <summary>Material glyph U+F889.</summary>
    Swords = 0xF889,
    /// <summary>Material glyph U+E132.</summary>
    Symptoms = 0xE132,
    /// <summary>Material glyph U+EAB0.</summary>
    Synagogue = 0xEAB0,
    /// <summary>Material glyph U+E627.</summary>
    Sync = 0xE627,
    /// <summary>Material glyph U+EA18.</summary>
    SyncAlt = 0xEA18,
    /// <summary>Material glyph U+F37C.</summary>
    SyncArrowDown = 0xF37C,
    /// <summary>Material glyph U+F37B.</summary>
    SyncArrowUp = 0xF37B,
    /// <summary>Material glyph U+F41A.</summary>
    SyncDesktop = 0xF41A,
    /// <summary>Material glyph U+E628.</summary>
    SyncDisabled = 0xE628,
    /// <summary>Material glyph U+EAEE.</summary>
    SyncLock = 0xEAEE,
    /// <summary>Material glyph U+E629.</summary>
    SyncProblem = 0xE629,
    /// <summary>Material glyph U+F820.</summary>
    SyncSavedLocally = 0xF820,
    /// <summary>Material glyph U+F264.</summary>
    SyncSavedLocallyOff = 0xF264,
    /// <summary>Material glyph U+E133.</summary>
    Syringe = 0xE133,
    /// <summary>Material glyph U+E8D7.</summary>
    SystemUpdateAlt = 0xE8D7,
    /// <summary>Material glyph U+E8D8.</summary>
    Tab = 0xE8D8,
    /// <summary>Material glyph U+F745.</summary>
    TabClose = 0xF745,
    /// <summary>Material glyph U+F3D0.</summary>
    TabCloseInactive = 0xF3D0,
    /// <summary>Material glyph U+F746.</summary>
    TabCloseRight = 0xF746,
    /// <summary>Material glyph U+F744.</summary>
    TabDuplicate = 0xF744,
    /// <summary>Material glyph U+F743.</summary>
    TabGroup = 0xF743,
    /// <summary>Material glyph U+F43B.</summary>
    TabInactive = 0xF43B,
    /// <summary>Material glyph U+F742.</summary>
    TabMove = 0xF742,
    /// <summary>Material glyph U+F741.</summary>
    TabNewRight = 0xF741,
    /// <summary>Material glyph U+F740.</summary>
    TabRecent = 0xF740,
    /// <summary>Material glyph U+F2F2.</summary>
    TabSearch = 0xF2F2,
    /// <summary>Material glyph U+E8D9.</summary>
    TabUnselected = 0xE8D9,
    /// <summary>Material glyph U+F191.</summary>
    Table = 0xF191,
    /// <summary>Material glyph U+EAD2.</summary>
    TableBar = 0xEAD2,
    /// <summary>Material glyph U+E265.</summary>
    TableChart = 0xE265,
    /// <summary>Material glyph U+F6EF.</summary>
    TableChartView = 0xF6EF,
    /// <summary>Material glyph U+F3C7.</summary>
    TableConvert = 0xF3C7,
    /// <summary>Material glyph U+F3C6.</summary>
    TableEdit = 0xF3C6,
    /// <summary>Material glyph U+F466.</summary>
    TableEye = 0xF466,
    /// <summary>Material glyph U+E1F2.</summary>
    TableLamp = 0xE1F2,
    /// <summary>Material glyph U+F299.</summary>
    TableLarge = 0xF299,
    /// <summary>Material glyph U+EAC6.</summary>
    TableRestaurant = 0xEAC6,
    /// <summary>Material glyph U+F101.</summary>
    TableRows = 0xF101,
    /// <summary>Material glyph U+F73F.</summary>
    TableRowsNarrow = 0xF73F,
    /// <summary>Material glyph U+EF2C.</summary>
    TableSign = 0xEF2C,
    /// <summary>Material glyph U+F1BE.</summary>
    TableView = 0xF1BE,
    /// <summary>Material glyph U+E32F.</summary>
    Tablet = 0xE32F,
    /// <summary>Material glyph U+E330.</summary>
    TabletAndroid = 0xE330,
    /// <summary>Material glyph U+F44D.</summary>
    TabletCamera = 0xF44D,
    /// <summary>Material glyph U+E331.</summary>
    TabletMac = 0xE331,
    /// <summary>Material glyph U+E9EE.</summary>
    Tabs = 0xE9EE,
    /// <summary>Material glyph U+F564.</summary>
    Tactic = 0xF564,
    /// <summary>Material glyph U+E9EF.</summary>
    Tag = 0xE9EF,
    /// <summary>Material glyph U+EA74.</summary>
    TakeoutDining = 0xEA74,
    /// <summary>Material glyph U+EF34.</summary>
    TakeoutDining2 = 0xEF34,
    /// <summary>Material glyph U+E82E.</summary>
    TamperDetectionOff = 0xE82E,
    /// <summary>Material glyph U+F8C8.</summary>
    TamperDetectionOn = 0xF8C8,
    /// <summary>Material glyph U+F1E9.</summary>
    Tapas = 0xF1E9,
    /// <summary>Material glyph U+E719.</summary>
    Target = 0xE719,
    /// <summary>Material glyph U+FFEB3.</summary>
    TargetCheck = 0xFFEB3,
    /// <summary>Material glyph U+F075.</summary>
    Task = 0xF075,
    /// <summary>Material glyph U+E2E6.</summary>
    TaskAlt = 0xE2E6,
    /// <summary>Material glyph U+EF33.</summary>
    TatamiSeat = 0xEF33,
    /// <summary>Material glyph U+F69F.</summary>
    Taunt = 0xF69F,
    /// <summary>Material glyph U+EF74.</summary>
    TaxiAlert = 0xEF74,
    /// <summary>Material glyph U+E013.</summary>
    TeamDashboard = 0xE013,
    /// <summary>Material glyph U+F8C9.</summary>
    TempPreferencesCustom = 0xF8C9,
    /// <summary>Material glyph U+F8CA.</summary>
    TempPreferencesEco = 0xF8CA,
    /// <summary>Material glyph U+EAB3.</summary>
    TempleBuddhist = 0xEAB3,
    /// <summary>Material glyph U+EAAF.</summary>
    TempleHindu = 0xEAAF,
    /// <summary>Material glyph U+F0E3.</summary>
    Tenancy = 0xF0E3,
    /// <summary>Material glyph U+EB8E.</summary>
    Terminal = 0xEB8E,
    /// <summary>Material glyph U+FFF8E.</summary>
    Terminal2 = 0xFFF8E,
    /// <summary>Material glyph U+FFED3.</summary>
    TerminalAdd = 0xFFED3,
    /// <summary>Material glyph U+E728.</summary>
    TextAd = 0xE728,
    /// <summary>Material glyph U+FFF92.</summary>
    TextAdOff = 0xFFF92,
    /// <summary>Material glyph U+F3C5.</summary>
    TextCompare = 0xF3C5,
    /// <summary>Material glyph U+EADD.</summary>
    TextDecrease = 0xEADD,
    /// <summary>Material glyph U+E262.</summary>
    TextFields = 0xE262,
    /// <summary>Material glyph U+E9F1.</summary>
    TextFieldsAlt = 0xE9F1,
    /// <summary>Material glyph U+E165.</summary>
    TextFormat = 0xE165,
    /// <summary>Material glyph U+EAE2.</summary>
    TextIncrease = 0xEAE2,
    /// <summary>Material glyph U+E93A.</summary>
    TextRotateUp = 0xE93A,
    /// <summary>Material glyph U+E93B.</summary>
    TextRotateVertical = 0xE93B,
    /// <summary>Material glyph U+E93C.</summary>
    TextRotationAngledown = 0xE93C,
    /// <summary>Material glyph U+E93D.</summary>
    TextRotationAngleup = 0xE93D,
    /// <summary>Material glyph U+E93E.</summary>
    TextRotationDown = 0xE93E,
    /// <summary>Material glyph U+E93F.</summary>
    TextRotationNone = 0xE93F,
    /// <summary>Material glyph U+F73E.</summary>
    TextSelectEnd = 0xF73E,
    /// <summary>Material glyph U+F73D.</summary>
    TextSelectJumpToBeginning = 0xF73D,
    /// <summary>Material glyph U+F73C.</summary>
    TextSelectJumpToEnd = 0xF73C,
    /// <summary>Material glyph U+F73B.</summary>
    TextSelectMoveBackCharacter = 0xF73B,
    /// <summary>Material glyph U+F73A.</summary>
    TextSelectMoveBackWord = 0xF73A,
    /// <summary>Material glyph U+F739.</summary>
    TextSelectMoveDown = 0xF739,
    /// <summary>Material glyph U+F738.</summary>
    TextSelectMoveForwardCharacter = 0xF738,
    /// <summary>Material glyph U+F737.</summary>
    TextSelectMoveForwardWord = 0xF737,
    /// <summary>Material glyph U+F736.</summary>
    TextSelectMoveUp = 0xF736,
    /// <summary>Material glyph U+F735.</summary>
    TextSelectStart = 0xF735,
    /// <summary>Material glyph U+F1C6.</summary>
    TextSnippet = 0xF1C6,
    /// <summary>Material glyph U+F1BC.</summary>
    TextToSpeech = 0xF1BC,
    /// <summary>Material glyph U+F49E.</summary>
    TextUp = 0xF49E,
    /// <summary>Material glyph U+E421.</summary>
    Texture = 0xE421,
    /// <summary>Material glyph U+F57C.</summary>
    TextureAdd = 0xF57C,
    /// <summary>Material glyph U+F57B.</summary>
    TextureMinus = 0xF57B,
    /// <summary>Material glyph U+EA66.</summary>
    TheaterComedy = 0xEA66,
    /// <summary>Material glyph U+E846.</summary>
    Thermometer = 0xE846,
    /// <summary>Material glyph U+F582.</summary>
    ThermometerAdd = 0xF582,
    /// <summary>Material glyph U+FFFFB.</summary>
    ThermometerAlert = 0xFFFFB,
    /// <summary>Material glyph U+F6D8.</summary>
    ThermometerGain = 0xF6D8,
    /// <summary>Material glyph U+F6D7.</summary>
    ThermometerLoss = 0xF6D7,
    /// <summary>Material glyph U+F581.</summary>
    ThermometerMinus = 0xF581,
    /// <summary>Material glyph U+F076.</summary>
    Thermostat = 0xF076,
    /// <summary>Material glyph U+F37A.</summary>
    ThermostatArrowDown = 0xF37A,
    /// <summary>Material glyph U+F379.</summary>
    ThermostatArrowUp = 0xF379,
    /// <summary>Material glyph U+F077.</summary>
    ThermostatAuto = 0xF077,
    /// <summary>Material glyph U+F178.</summary>
    ThermostatCarbon = 0xF178,
    /// <summary>Material glyph U+EB2A.</summary>
    ThingsToDo = 0xEB2A,
    /// <summary>Material glyph U+F4F9.</summary>
    ThreadUnread = 0xF4F9,
    /// <summary>Material glyph U+EAED.</summary>
    ThreatIntelligence = 0xEAED,
    /// <summary>Material glyph U+F578.</summary>
    ThumbDown = 0xF578,
    /// <summary>Material glyph U+F577.</summary>
    ThumbUp = 0xF577,
    /// <summary>Material glyph U+F734.</summary>
    ThumbnailBar = 0xF734,
    /// <summary>Material glyph U+EEFC.</summary>
    ThumbsUpDouble = 0xEEFC,
    /// <summary>Material glyph U+E8DD.</summary>
    ThumbsUpDown = 0xE8DD,
    /// <summary>Material glyph U+EBDB.</summary>
    Thunderstorm = 0xEBDB,
    /// <summary>Material glyph U+F89B.</summary>
    Tibia = 0xF89B,
    /// <summary>Material glyph U+F89C.</summary>
    TibiaAlt = 0xF89C,
    /// <summary>Material glyph U+F3C3.</summary>
    TileLarge = 0xF3C3,
    /// <summary>Material glyph U+F3C2.</summary>
    TileMedium = 0xF3C2,
    /// <summary>Material glyph U+F3C1.</summary>
    TileSmall = 0xF3C1,
    /// <summary>Material glyph U+FFF26.</summary>
    TiltArrowDown = 0xFFF26,
    /// <summary>Material glyph U+FFF25.</summary>
    TiltArrowUp = 0xFFF25,
    /// <summary>Material glyph U+F0E4.</summary>
    TimeAuto = 0xF0E4,
    /// <summary>Material glyph U+E422.</summary>
    Timelapse = 0xE422,
    /// <summary>Material glyph U+E922.</summary>
    Timeline = 0xE922,
    /// <summary>Material glyph U+E425.</summary>
    Timer = 0xE425,
    /// <summary>Material glyph U+F2AF.</summary>
    Timer1 = 0xF2AF,
    /// <summary>Material glyph U+E423.</summary>
    Timer10 = 0xE423,
    /// <summary>Material glyph U+EFBF.</summary>
    Timer10Alt1 = 0xEFBF,
    /// <summary>Material glyph U+F07A.</summary>
    Timer10Select = 0xF07A,
    /// <summary>Material glyph U+F2AE.</summary>
    Timer2 = 0xF2AE,
    /// <summary>Material glyph U+E424.</summary>
    Timer3 = 0xE424,
    /// <summary>Material glyph U+EFC0.</summary>
    Timer3Alt1 = 0xEFC0,
    /// <summary>Material glyph U+F07B.</summary>
    Timer3Select = 0xF07B,
    /// <summary>Material glyph U+F4B1.</summary>
    Timer5 = 0xF4B1,
    /// <summary>Material glyph U+F4B2.</summary>
    Timer5Shutter = 0xF4B2,
    /// <summary>Material glyph U+F378.</summary>
    TimerArrowDown = 0xF378,
    /// <summary>Material glyph U+F377.</summary>
    TimerArrowUp = 0xF377,
    /// <summary>Material glyph U+E426.</summary>
    TimerOff = 0xE426,
    /// <summary>Material glyph U+F4BB.</summary>
    TimerPause = 0xF4BB,
    /// <summary>Material glyph U+F4BA.</summary>
    TimerPlay = 0xF4BA,
    /// <summary>Material glyph U+E79A.</summary>
    TipsAndUpdates = 0xE79A,
    /// <summary>Material glyph U+EBC8.</summary>
    TireRepair = 0xEBC8,
    /// <summary>Material glyph U+E264.</summary>
    Title = 0xE264,
    /// <summary>Material glyph U+F489.</summary>
    Titlecase = 0xF489,
    /// <summary>Material glyph U+EFC1.</summary>
    Toast = 0xEFC1,
    /// <summary>Material glyph U+E8DE.</summary>
    Toc = 0xE8DE,
    /// <summary>Material glyph U+E8DF.</summary>
    Today = 0xE8DF,
    /// <summary>Material glyph U+E9F5.</summary>
    ToggleOff = 0xE9F5,
    /// <summary>Material glyph U+E9F6.</summary>
    ToggleOn = 0xE9F6,
    /// <summary>Material glyph U+EA25.</summary>
    Token = 0xEA25,
    /// <summary>Material glyph U+E8E0.</summary>
    Toll = 0xE8E0,
    /// <summary>Material glyph U+E427.</summary>
    Tonality = 0xE427,
    /// <summary>Material glyph U+F2B4.</summary>
    Tonality2 = 0xF2B4,
    /// <summary>Material glyph U+E9F7.</summary>
    Toolbar = 0xE9F7,
    /// <summary>Material glyph U+F8CB.</summary>
    ToolsFlatHead = 0xF8CB,
    /// <summary>Material glyph U+E2AB.</summary>
    ToolsInstallationKit = 0xE2AB,
    /// <summary>Material glyph U+E2CB.</summary>
    ToolsLadder = 0xE2CB,
    /// <summary>Material glyph U+E77B.</summary>
    ToolsLevel = 0xE77B,
    /// <summary>Material glyph U+F8CC.</summary>
    ToolsPhillips = 0xF8CC,
    /// <summary>Material glyph U+E2AA.</summary>
    ToolsPliersWireStripper = 0xE2AA,
    /// <summary>Material glyph U+E1E9.</summary>
    ToolsPowerDrill = 0xE1E9,
    /// <summary>Material glyph U+E9F8.</summary>
    Tooltip = 0xE9F8,
    /// <summary>Material glyph U+F3ED.</summary>
    Tooltip2 = 0xF3ED,
    /// <summary>Material glyph U+F733.</summary>
    TopPanelClose = 0xF733,
    /// <summary>Material glyph U+F732.</summary>
    TopPanelOpen = 0xF732,
    /// <summary>Material glyph U+E199.</summary>
    Tornado = 0xE199,
    /// <summary>Material glyph U+F877.</summary>
    TotalDissolvedSolids = 0xF877,
    /// <summary>Material glyph U+E913.</summary>
    TouchApp = 0xE913,
    /// <summary>Material glyph U+F38B.</summary>
    TouchDouble = 0xF38B,
    /// <summary>Material glyph U+FFF35.</summary>
    TouchDouble2 = 0xFFF35,
    /// <summary>Material glyph U+F38A.</summary>
    TouchLong = 0xF38A,
    /// <summary>Material glyph U+F389.</summary>
    TouchTriple = 0xF389,
    /// <summary>Material glyph U+F687.</summary>
    TouchpadMouse = 0xF687,
    /// <summary>Material glyph U+F4E6.</summary>
    TouchpadMouseOff = 0xF4E6,
    /// <summary>Material glyph U+EF75.</summary>
    Tour = 0xEF75,
    /// <summary>Material glyph U+E332.</summary>
    Toys = 0xE332,
    /// <summary>Material glyph U+EFC2.</summary>
    ToysAndGames = 0xEFC2,
    /// <summary>Material glyph U+F887.</summary>
    ToysFan = 0xF887,
    /// <summary>Material glyph U+E8E1.</summary>
    TrackChanges = 0xE8E1,
    /// <summary>Material glyph U+F4C7.</summary>
    TrackpadInput = 0xF4C7,
    /// <summary>Material glyph U+F409.</summary>
    TrackpadInput2 = 0xF409,
    /// <summary>Material glyph U+F408.</summary>
    TrackpadInput3 = 0xF408,
    /// <summary>Material glyph U+E565.</summary>
    Traffic = 0xE565,
    /// <summary>Material glyph U+F46F.</summary>
    TrafficJam = 0xF46F,
    /// <summary>Material glyph U+EB5E.</summary>
    TrailLength = 0xEB5E,
    /// <summary>Material glyph U+EB63.</summary>
    TrailLengthMedium = 0xEB63,
    /// <summary>Material glyph U+EB6D.</summary>
    TrailLengthShort = 0xEB6D,
    /// <summary>Material glyph U+E570.</summary>
    Train = 0xE570,
    /// <summary>Material glyph U+E571.</summary>
    Tram = 0xE571,
    /// <summary>Material glyph U+F8EC.</summary>
    Transcribe = 0xF8EC,
    /// <summary>Material glyph U+E572.</summary>
    TransferWithinAStation = 0xE572,
    /// <summary>Material glyph U+E428.</summary>
    Transform = 0xE428,
    /// <summary>Material glyph U+E58D.</summary>
    Transgender = 0xE58D,
    /// <summary>Material glyph U+E579.</summary>
    TransitEnterexit = 0xE579,
    /// <summary>Material glyph U+F3F1.</summary>
    TransitTicket = 0xF3F1,
    /// <summary>Material glyph U+F50E.</summary>
    TransitionChop = 0xF50E,
    /// <summary>Material glyph U+F50D.</summary>
    TransitionDissolve = 0xF50D,
    /// <summary>Material glyph U+F50C.</summary>
    TransitionFade = 0xF50C,
    /// <summary>Material glyph U+F50B.</summary>
    TransitionPush = 0xF50B,
    /// <summary>Material glyph U+F50A.</summary>
    TransitionSlide = 0xF50A,
    /// <summary>Material glyph U+E8E2.</summary>
    Translate = 0xE8E2,
    /// <summary>Material glyph U+F263.</summary>
    TranslateIndic = 0xF263,
    /// <summary>Material glyph U+E21D.</summary>
    Transportation = 0xE21D,
    /// <summary>Material glyph U+E2DB.</summary>
    TravelExplore = 0xE2DB,
    /// <summary>Material glyph U+EFC3.</summary>
    TravelLuggageAndBags = 0xEFC3,
    /// <summary>Material glyph U+E8E3.</summary>
    TrendingDown = 0xE8E3,
    /// <summary>Material glyph U+E8E4.</summary>
    TrendingFlat = 0xE8E4,
    /// <summary>Material glyph U+E8E5.</summary>
    TrendingUp = 0xE8E5,
    /// <summary>Material glyph U+EEC6.</summary>
    TriangleCircle = 0xEEC6,
    /// <summary>Material glyph U+E6FB.</summary>
    Trip = 0xE6FB,
    /// <summary>Material glyph U+E57B.</summary>
    TripOrigin = 0xE57B,
    /// <summary>Material glyph U+F86B.</summary>
    Trolley = 0xF86B,
    /// <summary>Material glyph U+F46E.</summary>
    TrolleyCableCar = 0xF46E,
    /// <summary>Material glyph U+E1D2.</summary>
    Troubleshoot = 0xE1D2,
    /// <summary>Material glyph U+EBD8.</summary>
    Tsunami = 0xEBD8,
    /// <summary>Material glyph U+E6D6.</summary>
    Tsv = 0xE6D6,
    /// <summary>Material glyph U+F1AA.</summary>
    Tty = 0xF1AA,
    /// <summary>Material glyph U+E429.</summary>
    Tune = 0xE429,
    /// <summary>Material glyph U+EBA6.</summary>
    TurnLeft = 0xEBA6,
    /// <summary>Material glyph U+EBAB.</summary>
    TurnRight = 0xEBAB,
    /// <summary>Material glyph U+EBA7.</summary>
    TurnSharpLeft = 0xEBA7,
    /// <summary>Material glyph U+EBAA.</summary>
    TurnSharpRight = 0xEBAA,
    /// <summary>Material glyph U+EBA4.</summary>
    TurnSlightLeft = 0xEBA4,
    /// <summary>Material glyph U+EB9A.</summary>
    TurnSlightRight = 0xEB9A,
    /// <summary>Material glyph U+F3EC.</summary>
    TvDisplays = 0xF3EC,
    /// <summary>Material glyph U+E830.</summary>
    TvGen = 0xE830,
    /// <summary>Material glyph U+E1DC.</summary>
    TvGuide = 0xE1DC,
    /// <summary>Material glyph U+F3EB.</summary>
    TvNext = 0xF3EB,
    /// <summary>Material glyph U+E647.</summary>
    TvOff = 0xE647,
    /// <summary>Material glyph U+E1DD.</summary>
    TvOptionsEditChannels = 0xE1DD,
    /// <summary>Material glyph U+E1DE.</summary>
    TvOptionsInputSettings = 0xE1DE,
    /// <summary>Material glyph U+F5D9.</summary>
    TvRemote = 0xF5D9,
    /// <summary>Material glyph U+E71B.</summary>
    TvSignin = 0xE71B,
    /// <summary>Material glyph U+E785.</summary>
    TvWithAssistant = 0xE785,
    /// <summary>Material glyph U+F51F.</summary>
    TwoPager = 0xF51F,
    /// <summary>Material glyph U+F3C4.</summary>
    TwoPagerStore = 0xF3C4,
    /// <summary>Material glyph U+E9F9.</summary>
    TwoWheeler = 0xE9F9,
    /// <summary>Material glyph U+F8F0.</summary>
    TypeSpecimen = 0xF8F0,
    /// <summary>Material glyph U+EBA1.</summary>
    UTurnLeft = 0xEBA1,
    /// <summary>Material glyph U+EBA2.</summary>
    UTurnRight = 0xEBA2,
    /// <summary>Material glyph U+EF32.</summary>
    Udon = 0xEF32,
    /// <summary>Material glyph U+F89D.</summary>
    UlnaRadius = 0xF89D,
    /// <summary>Material glyph U+F89E.</summary>
    UlnaRadiusAlt = 0xF89E,
    /// <summary>Material glyph U+F1AD.</summary>
    Umbrella = 0xF1AD,
    /// <summary>Material glyph U+E169.</summary>
    Unarchive = 0xE169,
    /// <summary>Material glyph U+EEB1.</summary>
    Undereye = 0xEEB1,
    /// <summary>Material glyph U+E166.</summary>
    Undo = 0xE166,
    /// <summary>Material glyph U+E5D6.</summary>
    UnfoldLess = 0xE5D6,
    /// <summary>Material glyph U+F8CF.</summary>
    UnfoldLessDouble = 0xF8CF,
    /// <summary>Material glyph U+E5D7.</summary>
    UnfoldMore = 0xE5D7,
    /// <summary>Material glyph U+F8D0.</summary>
    UnfoldMoreDouble = 0xF8D0,
    /// <summary>Material glyph U+F731.</summary>
    Ungroup = 0xF731,
    /// <summary>Material glyph U+E9FA.</summary>
    UniversalCurrency = 0xE9FA,
    /// <summary>Material glyph U+E734.</summary>
    UniversalCurrencyAlt = 0xE734,
    /// <summary>Material glyph U+E9FB.</summary>
    UniversalLocal = 0xE9FB,
    /// <summary>Material glyph U+E6A5.</summary>
    Unknown5 = 0xE6A5,
    /// <summary>Material glyph U+F804.</summary>
    UnknownDocument = 0xF804,
    /// <summary>Material glyph U+EABD.</summary>
    UnknownMed = 0xEABD,
    /// <summary>Material glyph U+EB05.</summary>
    Unlicense = 0xEB05,
    /// <summary>Material glyph U+F46D.</summary>
    UnpavedRoad = 0xF46D,
    /// <summary>Material glyph U+F236.</summary>
    Unpublished = 0xF236,
    /// <summary>Material glyph U+E0EB.</summary>
    Unsubscribe = 0xE0EB,
    /// <summary>Material glyph U+F07E.</summary>
    Upcoming = 0xF07E,
    /// <summary>Material glyph U+E923.</summary>
    Update = 0xE923,
    /// <summary>Material glyph U+E075.</summary>
    UpdateDisabled = 0xE075,
    /// <summary>Material glyph U+F0FB.</summary>
    Upgrade = 0xF0FB,
    /// <summary>Material glyph U+F3CF.</summary>
    UpiPay = 0xF3CF,
    /// <summary>Material glyph U+F521.</summary>
    Upload2 = 0xF521,
    /// <summary>Material glyph U+E9FC.</summary>
    UploadFile = 0xE9FC,
    /// <summary>Material glyph U+F488.</summary>
    Uppercase = 0xF488,
    /// <summary>Material glyph U+E137.</summary>
    Urology = 0xE137,
    /// <summary>Material glyph U+E1E0.</summary>
    Usb = 0xE1E0,
    /// <summary>Material glyph U+E4FA.</summary>
    UsbOff = 0xE4FA,
    /// <summary>Material glyph U+E708.</summary>
    UserAttributes = 0xE708,
    /// <summary>Material glyph U+E138.</summary>
    Vaccines = 0xE138,
    /// <summary>Material glyph U+EFC5.</summary>
    Vacuum = 0xEFC5,
    /// <summary>Material glyph U+FFF6D.</summary>
    Vacuum2 = 0xFFF6D,
    /// <summary>Material glyph U+FFF6E.</summary>
    Vacuum2On = 0xFFF6E,
    /// <summary>Material glyph U+E224.</summary>
    Valve = 0xE224,
    /// <summary>Material glyph U+EBC6.</summary>
    VapeFree = 0xEBC6,
    /// <summary>Material glyph U+EBCF.</summary>
    VapingRooms = 0xEBCF,
    /// <summary>Material glyph U+F51E.</summary>
    VariableAdd = 0xF51E,
    /// <summary>Material glyph U+F51D.</summary>
    VariableInsert = 0xF51D,
    /// <summary>Material glyph U+F51C.</summary>
    VariableRemove = 0xF51C,
    /// <summary>Material glyph U+F851.</summary>
    Variables = 0xF851,
    /// <summary>Material glyph U+E139.</summary>
    Ventilator = 0xE139,
    /// <summary>Material glyph U+F30E.</summary>
    VerifiedOff = 0xF30E,
    /// <summary>Material glyph U+E258.</summary>
    VerticalAlignBottom = 0xE258,
    /// <summary>Material glyph U+E259.</summary>
    VerticalAlignCenter = 0xE259,
    /// <summary>Material glyph U+E25A.</summary>
    VerticalAlignTop = 0xE25A,
    /// <summary>Material glyph U+E076.</summary>
    VerticalDistribute = 0xE076,
    /// <summary>Material glyph U+EC0E.</summary>
    VerticalShades = 0xEC0E,
    /// <summary>Material glyph U+EC0D.</summary>
    VerticalShadesClosed = 0xEC0D,
    /// <summary>Material glyph U+E949.</summary>
    VerticalSplit = 0xE949,
    /// <summary>Material glyph U+E070.</summary>
    VideoCall = 0xE070,
    /// <summary>Material glyph U+F07F.</summary>
    VideoCameraBack = 0xF07F,
    /// <summary>Material glyph U+F40C.</summary>
    VideoCameraBackAdd = 0xF40C,
    /// <summary>Material glyph U+F080.</summary>
    VideoCameraFront = 0xF080,
    /// <summary>Material glyph U+F83B.</summary>
    VideoCameraFrontOff = 0xF83B,
    /// <summary>Material glyph U+F8A0.</summary>
    VideoChat = 0xF8A0,
    /// <summary>Material glyph U+EB87.</summary>
    VideoFile = 0xEB87,
    /// <summary>Material glyph U+FFF0D.</summary>
    VideoFrameCopy = 0xFFF0D,
    /// <summary>Material glyph U+FFF0C.</summary>
    VideoFrameSave = 0xFFF0C,
    /// <summary>Material glyph U+E071.</summary>
    VideoLabel = 0xE071,
    /// <summary>Material glyph U+E04A.</summary>
    VideoLibrary = 0xE04A,
    /// <summary>Material glyph U+EFC6.</summary>
    VideoSearch = 0xEFC6,
    /// <summary>Material glyph U+EA75.</summary>
    VideoSettings = 0xEA75,
    /// <summary>Material glyph U+F081.</summary>
    VideoStable = 0xF081,
    /// <summary>Material glyph U+FFFD3.</summary>
    VideoTemplate = 0xFFFD3,
    /// <summary>Material glyph U+E04B.</summary>
    Videocam = 0xE04B,
    /// <summary>Material glyph U+F390.</summary>
    VideocamAlert = 0xF390,
    /// <summary>Material glyph U+E04C.</summary>
    VideocamOff = 0xE04C,
    /// <summary>Material glyph U+E338.</summary>
    VideogameAsset = 0xE338,
    /// <summary>Material glyph U+E500.</summary>
    VideogameAssetOff = 0xE500,
    /// <summary>Material glyph U+E8E9.</summary>
    ViewAgenda = 0xE8E9,
    /// <summary>Material glyph U+F376.</summary>
    ViewApps = 0xF376,
    /// <summary>Material glyph U+E8EA.</summary>
    ViewArray = 0xE8EA,
    /// <summary>Material glyph U+E8EB.</summary>
    ViewCarousel = 0xE8EB,
    /// <summary>Material glyph U+E8EC.</summary>
    ViewColumn = 0xE8EC,
    /// <summary>Material glyph U+F847.</summary>
    ViewColumn2 = 0xF847,
    /// <summary>Material glyph U+E42A.</summary>
    ViewComfy = 0xE42A,
    /// <summary>Material glyph U+EB73.</summary>
    ViewComfyAlt = 0xEB73,
    /// <summary>Material glyph U+E42B.</summary>
    ViewCompact = 0xE42B,
    /// <summary>Material glyph U+EB74.</summary>
    ViewCompactAlt = 0xEB74,
    /// <summary>Material glyph U+EB75.</summary>
    ViewCozy = 0xEB75,
    /// <summary>Material glyph U+E8ED.</summary>
    ViewDay = 0xE8ED,
    /// <summary>Material glyph U+E8EE.</summary>
    ViewHeadline = 0xE8EE,
    /// <summary>Material glyph U+EFC9.</summary>
    ViewInAr = 0xEFC9,
    /// <summary>Material glyph U+F61B.</summary>
    ViewInArOff = 0xF61B,
    /// <summary>Material glyph U+EB7F.</summary>
    ViewKanban = 0xEB7F,
    /// <summary>Material glyph U+E8EF.</summary>
    ViewList = 0xE8EF,
    /// <summary>Material glyph U+E8F0.</summary>
    ViewModule = 0xE8F0,
    /// <summary>Material glyph U+F432.</summary>
    ViewObjectTrack = 0xF432,
    /// <summary>Material glyph U+E8F1.</summary>
    ViewQuilt = 0xE8F1,
    /// <summary>Material glyph U+F4C2.</summary>
    ViewRealSize = 0xF4C2,
    /// <summary>Material glyph U+F114.</summary>
    ViewSidebar = 0xF114,
    /// <summary>Material glyph U+E8F2.</summary>
    ViewStream = 0xE8F2,
    /// <summary>Material glyph U+EB85.</summary>
    ViewTimeline = 0xEB85,
    /// <summary>Material glyph U+E8F3.</summary>
    ViewWeek = 0xE8F3,
    /// <summary>Material glyph U+E435.</summary>
    Vignette = 0xE435,
    /// <summary>Material glyph U+F2B3.</summary>
    Vignette2 = 0xF2B3,
    /// <summary>Material glyph U+E586.</summary>
    Villa = 0xE586,
    /// <summary>Material glyph U+F653.</summary>
    VisibilityLock = 0xF653,
    /// <summary>Material glyph U+E8F5.</summary>
    VisibilityOff = 0xE8F5,
    /// <summary>Material glyph U+E650.</summary>
    VitalSigns = 0xE650,
    /// <summary>Material glyph U+E13B.</summary>
    Vitals = 0xE13B,
    /// <summary>Material glyph U+F4AA.</summary>
    Vo2Max = 0xF4AA,
    /// <summary>Material glyph U+E62E.</summary>
    VoiceChat = 0xE62E,
    /// <summary>Material glyph U+EEBE.</summary>
    VoiceChatOff = 0xEEBE,
    /// <summary>Material glyph U+E94A.</summary>
    VoiceOverOff = 0xE94A,
    /// <summary>Material glyph U+F58A.</summary>
    VoiceSelection = 0xF58A,
    /// <summary>Material glyph U+F42C.</summary>
    VoiceSelectionOff = 0xF42C,
    /// <summary>Material glyph U+E0D9.</summary>
    Voicemail = 0xE0D9,
    /// <summary>Material glyph U+F352.</summary>
    Voicemail2 = 0xF352,
    /// <summary>Material glyph U+EBDA.</summary>
    Volcano = 0xEBDA,
    /// <summary>Material glyph U+E04D.</summary>
    VolumeDown = 0xE04D,
    /// <summary>Material glyph U+E79C.</summary>
    VolumeDownAlt = 0xE79C,
    /// <summary>Material glyph U+E04E.</summary>
    VolumeMute = 0xE04E,
    /// <summary>Material glyph U+E04F.</summary>
    VolumeOff = 0xE04F,
    /// <summary>Material glyph U+E050.</summary>
    VolumeUp = 0xE050,
    /// <summary>Material glyph U+EA70.</summary>
    VolunteerActivism = 0xEA70,
    /// <summary>Material glyph U+F852.</summary>
    VotingChip = 0xF852,
    /// <summary>Material glyph U+E0DA.</summary>
    VpnKey = 0xE0DA,
    /// <summary>Material glyph U+F6CC.</summary>
    VpnKeyAlert = 0xF6CC,
    /// <summary>Material glyph U+EB7A.</summary>
    VpnKeyOff = 0xEB7A,
    /// <summary>Material glyph U+E62F.</summary>
    VpnLock = 0xE62F,
    /// <summary>Material glyph U+F350.</summary>
    VpnLock2 = 0xF350,
    /// <summary>Material glyph U+EFCA.</summary>
    Vr180Create2D = 0xEFCA,
    /// <summary>Material glyph U+F571.</summary>
    Vr180Create2DOff = 0xF571,
    /// <summary>Material glyph U+F082.</summary>
    Vrpano = 0xF082,
    /// <summary>Material glyph U+FFF01.</summary>
    WalkBike = 0xFFF01,
    /// <summary>Material glyph U+EFCB.</summary>
    WallArt = 0xEFCB,
    /// <summary>Material glyph U+E2B4.</summary>
    WallLamp = 0xE2B4,
    /// <summary>Material glyph U+F8FF.</summary>
    Wallet = 0xF8FF,
    /// <summary>Material glyph U+E1BC.</summary>
    Wallpaper = 0xE1BC,
    /// <summary>Material glyph U+F672.</summary>
    WallpaperSlideshow = 0xF672,
    /// <summary>Material glyph U+F31F.</summary>
    WandShine = 0xF31F,
    /// <summary>Material glyph U+F31E.</summary>
    WandStars = 0xF31E,
    /// <summary>Material glyph U+E13C.</summary>
    Ward = 0xE13C,
    /// <summary>Material glyph U+EBB8.</summary>
    Warehouse = 0xEBB8,
    /// <summary>Material glyph U+F7AD.</summary>
    WarningOff = 0xF7AD,
    /// <summary>Material glyph U+F1B1.</summary>
    Wash = 0xF1B1,
    /// <summary>Material glyph U+F280.</summary>
    Washoku = 0xF280,
    /// <summary>Material glyph U+E334.</summary>
    Watch = 0xE334,
    /// <summary>Material glyph U+FFFD1.</summary>
    WatchAlert = 0xFFFD1,
    /// <summary>Material glyph U+F2CA.</summary>
    WatchArrow = 0xF2CA,
    /// <summary>Material glyph U+FFFCF.</summary>
    WatchArrowDown = 0xFFFCF,
    /// <summary>Material glyph U+FFF20.</summary>
    WatchButton = 0xFFF20,
    /// <summary>Material glyph U+F6AA.</summary>
    WatchButtonPress = 0xF6AA,
    /// <summary>Material glyph U+F468.</summary>
    WatchCheck = 0xF468,
    /// <summary>Material glyph U+EEE9.</summary>
    WatchLock = 0xEEE9,
    /// <summary>Material glyph U+EAE3.</summary>
    WatchOff = 0xEAE3,
    /// <summary>Material glyph U+F6AE.</summary>
    WatchScreentime = 0xF6AE,
    /// <summary>Material glyph U+F467.</summary>
    WatchVibration = 0xF467,
    /// <summary>Material glyph U+F6A9.</summary>
    WatchWake = 0xF6A9,
    /// <summary>Material glyph U+F084.</summary>
    Water = 0xF084,
    /// <summary>Material glyph U+F69D.</summary>
    WaterBottle = 0xF69D,
    /// <summary>Material glyph U+F69E.</summary>
    WaterBottleLarge = 0xF69E,
    /// <summary>Material glyph U+F203.</summary>
    WaterDamage = 0xF203,
    /// <summary>Material glyph U+F870.</summary>
    WaterDo = 0xF870,
    /// <summary>Material glyph U+E798.</summary>
    WaterDrop = 0xE798,
    /// <summary>Material glyph U+FFFA5.</summary>
    WaterDrops = 0xFFFA5,
    /// <summary>Material glyph U+F875.</summary>
    WaterEc = 0xF875,
    /// <summary>Material glyph U+F6D6.</summary>
    WaterFull = 0xF6D6,
    /// <summary>Material glyph U+E284.</summary>
    WaterHeater = 0xE284,
    /// <summary>Material glyph U+F6AD.</summary>
    WaterLock = 0xF6AD,
    /// <summary>Material glyph U+F6D5.</summary>
    WaterLoss = 0xF6D5,
    /// <summary>Material glyph U+F874.</summary>
    WaterLux = 0xF874,
    /// <summary>Material glyph U+F6D4.</summary>
    WaterMedium = 0xF6D4,
    /// <summary>Material glyph U+F878.</summary>
    WaterOrp = 0xF878,
    /// <summary>Material glyph U+F87A.</summary>
    WaterPh = 0xF87A,
    /// <summary>Material glyph U+F5D8.</summary>
    WaterPump = 0xF5D8,
    /// <summary>Material glyph U+F87B.</summary>
    WaterVoc = 0xF87B,
    /// <summary>Material glyph U+EA00.</summary>
    WaterfallChart = 0xEA00,
    /// <summary>Material glyph U+E176.</summary>
    Waves = 0xE176,
    /// <summary>Material glyph U+E766.</summary>
    WavingHand = 0xE766,
    /// <summary>Material glyph U+E42C.</summary>
    WbAuto = 0xE42C,
    /// <summary>Material glyph U+E42E.</summary>
    WbIncandescent = 0xE42E,
    /// <summary>Material glyph U+EA01.</summary>
    WbShade = 0xEA01,
    /// <summary>Material glyph U+E430.</summary>
    WbSunny = 0xE430,
    /// <summary>Material glyph U+E1C6.</summary>
    WbTwilight = 0xE1C6,
    /// <summary>Material glyph U+FFF1F.</summary>
    WbTwilight2 = 0xFFF1F,
    /// <summary>Material glyph U+E63D.</summary>
    Wc = 0xE63D,
    /// <summary>Material glyph U+F67F.</summary>
    WeatherHail = 0xF67F,
    /// <summary>Material glyph U+F60B.</summary>
    WeatherMix = 0xF60B,
    /// <summary>Material glyph U+E2CD.</summary>
    WeatherSnowy = 0xE2CD,
    /// <summary>Material glyph U+E66A.</summary>
    Web = 0xE66A,
    /// <summary>Material glyph U+E069.</summary>
    WebAsset = 0xE069,
    /// <summary>Material glyph U+E595.</summary>
    WebStories = 0xE595,
    /// <summary>Material glyph U+EA03.</summary>
    WebTraffic = 0xEA03,
    /// <summary>Material glyph U+EB92.</summary>
    Webhook = 0xEB92,
    /// <summary>Material glyph U+E16B.</summary>
    Weekend = 0xE16B,
    /// <summary>Material glyph U+E13D.</summary>
    Weight = 0xE13D,
    /// <summary>Material glyph U+F1E6.</summary>
    West = 0xF1E6,
    /// <summary>Material glyph U+E80E.</summary>
    Whatshot = 0xE80E,
    /// <summary>Material glyph U+FFFA4.</summary>
    Wheat = 0xFFFA4,
    /// <summary>Material glyph U+F1AB.</summary>
    WheelchairPickup = 0xF1AB,
    /// <summary>Material glyph U+E177.</summary>
    WhereToVote = 0xE177,
    /// <summary>Material glyph U+F3BA.</summary>
    WidgetMedium = 0xF3BA,
    /// <summary>Material glyph U+EEB7.</summary>
    WidgetMenu = 0xEEB7,
    /// <summary>Material glyph U+F3B9.</summary>
    WidgetSmall = 0xF3B9,
    /// <summary>Material glyph U+F3B8.</summary>
    WidgetWidth = 0xF3B8,
    /// <summary>Material glyph U+E1BD.</summary>
    Widgets = 0xE1BD,
    /// <summary>Material glyph U+F730.</summary>
    Width = 0xF730,
    /// <summary>Material glyph U+F8F5.</summary>
    WidthFull = 0xF8F5,
    /// <summary>Material glyph U+F8F6.</summary>
    WidthNormal = 0xF8F6,
    /// <summary>Material glyph U+F8F7.</summary>
    WidthWide = 0xF8F7,
    /// <summary>Material glyph U+E63E.</summary>
    Wifi = 0xE63E,
    /// <summary>Material glyph U+E4CA.</summary>
    Wifi1Bar = 0xE4CA,
    /// <summary>Material glyph U+E4D9.</summary>
    Wifi2Bar = 0xE4D9,
    /// <summary>Material glyph U+F7A8.</summary>
    WifiAdd = 0xF7A8,
    /// <summary>Material glyph U+EF77.</summary>
    WifiCalling = 0xEF77,
    /// <summary>Material glyph U+F0E7.</summary>
    WifiCalling1 = 0xF0E7,
    /// <summary>Material glyph U+F0F6.</summary>
    WifiCalling2 = 0xF0F6,
    /// <summary>Material glyph U+F44C.</summary>
    WifiCallingBar1 = 0xF44C,
    /// <summary>Material glyph U+F44B.</summary>
    WifiCallingBar2 = 0xF44B,
    /// <summary>Material glyph U+F44A.</summary>
    WifiCallingBar3 = 0xF44A,
    /// <summary>Material glyph U+EB6A.</summary>
    WifiChannel = 0xEB6A,
    /// <summary>Material glyph U+FFF34.</summary>
    WifiDevice = 0xFFF34,
    /// <summary>Material glyph U+EB31.</summary>
    WifiFind = 0xEB31,
    /// <summary>Material glyph U+F671.</summary>
    WifiHome = 0xF671,
    /// <summary>Material glyph U+F670.</summary>
    WifiNotification = 0xF670,
    /// <summary>Material glyph U+E648.</summary>
    WifiOff = 0xE648,
    /// <summary>Material glyph U+EB6B.</summary>
    WifiPassword = 0xEB6B,
    /// <summary>Material glyph U+F0FC.</summary>
    WifiProtectedSetup = 0xF0FC,
    /// <summary>Material glyph U+F7A7.</summary>
    WifiProxy = 0xF7A7,
    /// <summary>Material glyph U+E1E2.</summary>
    WifiTethering = 0xE1E2,
    /// <summary>Material glyph U+EAD9.</summary>
    WifiTetheringError = 0xEAD9,
    /// <summary>Material glyph U+EC0C.</summary>
    WindPower = 0xEC0C,
    /// <summary>Material glyph U+F088.</summary>
    Window = 0xF088,
    /// <summary>Material glyph U+E77E.</summary>
    WindowClosed = 0xE77E,
    /// <summary>Material glyph U+E78C.</summary>
    WindowOpen = 0xE78C,
    /// <summary>Material glyph U+E2BB.</summary>
    WindowSensor = 0xE2BB,
    /// <summary>Material glyph U+F248.</summary>
    WindshieldDefrostAuto = 0xF248,
    /// <summary>Material glyph U+F32A.</summary>
    WindshieldDefrostFront = 0xF32A,
    /// <summary>Material glyph U+F329.</summary>
    WindshieldDefrostRear = 0xF329,
    /// <summary>Material glyph U+F328.</summary>
    WindshieldHeatFront = 0xF328,
    /// <summary>Material glyph U+F1E8.</summary>
    WineBar = 0xF1E8,
    /// <summary>Material glyph U+E13E.</summary>
    Woman = 0xE13E,
    /// <summary>Material glyph U+F8E7.</summary>
    Woman2 = 0xF8E7,
    /// <summary>Material glyph U+E943.</summary>
    Work = 0xE943,
    /// <summary>Material glyph U+F5F7.</summary>
    WorkAlert = 0xF5F7,
    /// <summary>Material glyph U+EC09.</summary>
    WorkHistory = 0xEC09,
    /// <summary>Material glyph U+E942.</summary>
    WorkOff = 0xE942,
    /// <summary>Material glyph U+F5F8.</summary>
    WorkUpdate = 0xF5F8,
    /// <summary>Material glyph U+E7AF.</summary>
    WorkspacePremium = 0xE7AF,
    /// <summary>Material glyph U+EA0F.</summary>
    Workspaces = 0xEA0F,
    /// <summary>Material glyph U+E13F.</summary>
    WoundsInjuries = 0xE13F,
    /// <summary>Material glyph U+E25B.</summary>
    WrapText = 0xE25B,
    /// <summary>Material glyph U+F69C.</summary>
    Wrist = 0xF69C,
    /// <summary>Material glyph U+EF78.</summary>
    WrongLocation = 0xEF78,
    /// <summary>Material glyph U+F1C3.</summary>
    Wysiwyg = 0xF1C3,
    /// <summary>Material glyph U+E349.</summary>
    XCircle = 0xE349,
    /// <summary>Material glyph U+EEC5.</summary>
    YCircle = 0xEEC5,
    /// <summary>Material glyph U+EF31.</summary>
    Yakitori = 0xEF31,
    /// <summary>Material glyph U+F089.</summary>
    Yard = 0xF089,
    /// <summary>Material glyph U+F27F.</summary>
    Yoshoku = 0xF27F,
    /// <summary>Material glyph U+EB2B.</summary>
    YourTrips = 0xEB2B,
    /// <summary>Material glyph U+F85A.</summary>
    YoutubeActivity = 0xF85A,
    /// <summary>Material glyph U+E8FA.</summary>
    YoutubeSearchedFor = 0xE8FA,
    /// <summary>Material glyph U+E781.</summary>
    ZonePersonAlert = 0xE781,
    /// <summary>Material glyph U+E77A.</summary>
    ZonePersonIdle = 0xE77A,
    /// <summary>Material glyph U+E788.</summary>
    ZonePersonUrgent = 0xE788,
    /// <summary>Material glyph U+E8FF.</summary>
    ZoomIn = 0xE8FF,
    /// <summary>Material glyph U+EB2D.</summary>
    ZoomInMap = 0xEB2D,
    /// <summary>Material glyph U+E900.</summary>
    ZoomOut = 0xE900,
    /// <summary>Material glyph U+E56B.</summary>
    ZoomOutMap = 0xE56B,
}
/// <summary>Provides ready-to-use glyph descriptors for Material.</summary>
public sealed class MaterialIconFont : IconFont
{
    /// <summary>Initializes the Material font family.</summary>
    public MaterialIconFont() : base(new FontFamily(
        new Uri("pack://application:,,,/"),
        "./Substrate.PresentationFramework;component/Icons/Fonts/#Material Symbols Outlined"))
    {
    }

    /// <summary>Material glyph U+E951.</summary>
    public IconDescriptor _10K => Create(0xE951);
    /// <summary>Material glyph U+E952.</summary>
    public IconDescriptor _10Mp => Create(0xE952);
    /// <summary>Material glyph U+E953.</summary>
    public IconDescriptor _11Mp => Create(0xE953);
    /// <summary>Material glyph U+EB8D.</summary>
    public IconDescriptor _123 => Create(0xEB8D);
    /// <summary>Material glyph U+E954.</summary>
    public IconDescriptor _12Mp => Create(0xE954);
    /// <summary>Material glyph U+E955.</summary>
    public IconDescriptor _13Mp => Create(0xE955);
    /// <summary>Material glyph U+E956.</summary>
    public IconDescriptor _14Mp => Create(0xE956);
    /// <summary>Material glyph U+E957.</summary>
    public IconDescriptor _15Mp => Create(0xE957);
    /// <summary>Material glyph U+E958.</summary>
    public IconDescriptor _16Mp => Create(0xE958);
    /// <summary>Material glyph U+E959.</summary>
    public IconDescriptor _17Mp => Create(0xE959);
    /// <summary>Material glyph U+F8FD.</summary>
    public IconDescriptor _18UpRating => Create(0xF8FD);
    /// <summary>Material glyph U+E95A.</summary>
    public IconDescriptor _18Mp => Create(0xE95A);
    /// <summary>Material glyph U+E95B.</summary>
    public IconDescriptor _19Mp => Create(0xE95B);
    /// <summary>Material glyph U+E95C.</summary>
    public IconDescriptor _1K => Create(0xE95C);
    /// <summary>Material glyph U+E95D.</summary>
    public IconDescriptor _1KPlus => Create(0xE95D);
    /// <summary>Material glyph U+EFCD.</summary>
    public IconDescriptor _1XMobiledata => Create(0xEFCD);
    /// <summary>Material glyph U+F7F1.</summary>
    public IconDescriptor _1XMobiledataBadge => Create(0xF7F1);
    /// <summary>Material glyph U+E95E.</summary>
    public IconDescriptor _20Mp => Create(0xE95E);
    /// <summary>Material glyph U+E95F.</summary>
    public IconDescriptor _21Mp => Create(0xE95F);
    /// <summary>Material glyph U+E960.</summary>
    public IconDescriptor _22Mp => Create(0xE960);
    /// <summary>Material glyph U+E961.</summary>
    public IconDescriptor _23Mp => Create(0xE961);
    /// <summary>Material glyph U+F3F2.</summary>
    public IconDescriptor _24FpsSelect => Create(0xF3F2);
    /// <summary>Material glyph U+E962.</summary>
    public IconDescriptor _24Mp => Create(0xE962);
    /// <summary>Material glyph U+EF37.</summary>
    public IconDescriptor _2D => Create(0xEF37);
    /// <summary>Material glyph U+FFF0E.</summary>
    public IconDescriptor _2D2 => Create(0xFFF0E);
    /// <summary>Material glyph U+E963.</summary>
    public IconDescriptor _2K => Create(0xE963);
    /// <summary>Material glyph U+E964.</summary>
    public IconDescriptor _2KPlus => Create(0xE964);
    /// <summary>Material glyph U+E965.</summary>
    public IconDescriptor _2Mp => Create(0xE965);
    /// <summary>Material glyph U+EFCE.</summary>
    public IconDescriptor _30Fps => Create(0xEFCE);
    /// <summary>Material glyph U+EFCF.</summary>
    public IconDescriptor _30FpsSelect => Create(0xEFCF);
    /// <summary>Material glyph U+E577.</summary>
    public IconDescriptor _360 => Create(0xE577);
    /// <summary>Material glyph U+ED38.</summary>
    public IconDescriptor _3D => Create(0xED38);
    /// <summary>Material glyph U+FFF0F.</summary>
    public IconDescriptor _3D2 => Create(0xFFF0F);
    /// <summary>Material glyph U+E84D.</summary>
    public IconDescriptor _3DRotation => Create(0xE84D);
    /// <summary>Material glyph U+EFD0.</summary>
    public IconDescriptor _3GMobiledata => Create(0xEFD0);
    /// <summary>Material glyph U+F7F0.</summary>
    public IconDescriptor _3GMobiledataBadge => Create(0xF7F0);
    /// <summary>Material glyph U+E966.</summary>
    public IconDescriptor _3K => Create(0xE966);
    /// <summary>Material glyph U+E967.</summary>
    public IconDescriptor _3KPlus => Create(0xE967);
    /// <summary>Material glyph U+E968.</summary>
    public IconDescriptor _3Mp => Create(0xE968);
    /// <summary>Material glyph U+EFD1.</summary>
    public IconDescriptor _3P => Create(0xEFD1);
    /// <summary>Material glyph U+EFD2.</summary>
    public IconDescriptor _4GMobiledata => Create(0xEFD2);
    /// <summary>Material glyph U+F7EF.</summary>
    public IconDescriptor _4GMobiledataBadge => Create(0xF7EF);
    /// <summary>Material glyph U+EFD3.</summary>
    public IconDescriptor _4GPlusMobiledata => Create(0xEFD3);
    /// <summary>Material glyph U+E072.</summary>
    public IconDescriptor _4K => Create(0xE072);
    /// <summary>Material glyph U+E969.</summary>
    public IconDescriptor _4KPlus => Create(0xE969);
    /// <summary>Material glyph U+E96A.</summary>
    public IconDescriptor _4Mp => Create(0xE96A);
    /// <summary>Material glyph U+F6F3.</summary>
    public IconDescriptor _50Mp => Create(0xF6F3);
    /// <summary>Material glyph U+EF38.</summary>
    public IconDescriptor _5G => Create(0xEF38);
    /// <summary>Material glyph U+F7EE.</summary>
    public IconDescriptor _5GMobiledataBadge => Create(0xF7EE);
    /// <summary>Material glyph U+E96B.</summary>
    public IconDescriptor _5K => Create(0xE96B);
    /// <summary>Material glyph U+E96C.</summary>
    public IconDescriptor _5KPlus => Create(0xE96C);
    /// <summary>Material glyph U+E96D.</summary>
    public IconDescriptor _5Mp => Create(0xE96D);
    /// <summary>Material glyph U+EFD4.</summary>
    public IconDescriptor _60Fps => Create(0xEFD4);
    /// <summary>Material glyph U+EFD5.</summary>
    public IconDescriptor _60FpsSelect => Create(0xEFD5);
    /// <summary>Material glyph U+F21E.</summary>
    public IconDescriptor _6FtApart => Create(0xF21E);
    /// <summary>Material glyph U+E96E.</summary>
    public IconDescriptor _6K => Create(0xE96E);
    /// <summary>Material glyph U+E96F.</summary>
    public IconDescriptor _6KPlus => Create(0xE96F);
    /// <summary>Material glyph U+E970.</summary>
    public IconDescriptor _6Mp => Create(0xE970);
    /// <summary>Material glyph U+E971.</summary>
    public IconDescriptor _7K => Create(0xE971);
    /// <summary>Material glyph U+E972.</summary>
    public IconDescriptor _7KPlus => Create(0xE972);
    /// <summary>Material glyph U+E973.</summary>
    public IconDescriptor _7Mp => Create(0xE973);
    /// <summary>Material glyph U+E974.</summary>
    public IconDescriptor _8K => Create(0xE974);
    /// <summary>Material glyph U+E975.</summary>
    public IconDescriptor _8KPlus => Create(0xE975);
    /// <summary>Material glyph U+E976.</summary>
    public IconDescriptor _8Mp => Create(0xE976);
    /// <summary>Material glyph U+E977.</summary>
    public IconDescriptor _9K => Create(0xE977);
    /// <summary>Material glyph U+E978.</summary>
    public IconDescriptor _9KPlus => Create(0xE978);
    /// <summary>Material glyph U+E979.</summary>
    public IconDescriptor _9Mp => Create(0xE979);
    /// <summary>Material glyph U+EB94.</summary>
    public IconDescriptor Abc => Create(0xEB94);
    /// <summary>Material glyph U+EB3B.</summary>
    public IconDescriptor AcUnit => Create(0xEB3B);
    /// <summary>Material glyph U+E855.</summary>
    public IconDescriptor AccessAlarm => Create(0xE855);
    /// <summary>Material glyph U+EFD6.</summary>
    public IconDescriptor AccessTime => Create(0xEFD6);
    /// <summary>Material glyph U+E84E.</summary>
    public IconDescriptor Accessibility => Create(0xE84E);
    /// <summary>Material glyph U+E92C.</summary>
    public IconDescriptor AccessibilityNew => Create(0xE92C);
    /// <summary>Material glyph U+E914.</summary>
    public IconDescriptor Accessible => Create(0xE914);
    /// <summary>Material glyph U+E934.</summary>
    public IconDescriptor AccessibleForward => Create(0xE934);
    /// <summary>Material glyph U+F34E.</summary>
    public IconDescriptor AccessibleMenu => Create(0xF34E);
    /// <summary>Material glyph U+E84F.</summary>
    public IconDescriptor AccountBalance => Create(0xE84F);
    /// <summary>Material glyph U+E850.</summary>
    public IconDescriptor AccountBalanceWallet => Create(0xE850);
    /// <summary>Material glyph U+E851.</summary>
    public IconDescriptor AccountBox => Create(0xE851);
    /// <summary>Material glyph U+E852.</summary>
    public IconDescriptor AccountChild => Create(0xE852);
    /// <summary>Material glyph U+E659.</summary>
    public IconDescriptor AccountChildInvert => Create(0xE659);
    /// <summary>Material glyph U+F20B.</summary>
    public IconDescriptor AccountCircle => Create(0xF20B);
    /// <summary>Material glyph U+F7B3.</summary>
    public IconDescriptor AccountCircleOff => Create(0xF7B3);
    /// <summary>Material glyph U+E97A.</summary>
    public IconDescriptor AccountTree => Create(0xE97A);
    /// <summary>Material glyph U+F502.</summary>
    public IconDescriptor ActionKey => Create(0xF502);
    /// <summary>Material glyph U+E1E6.</summary>
    public IconDescriptor ActivityZone => Create(0xE1E6);
    /// <summary>Material glyph U+F2C4.</summary>
    public IconDescriptor Acupuncture => Create(0xF2C4);
    /// <summary>Material glyph U+E4CB.</summary>
    public IconDescriptor Acute => Create(0xE4CB);
    /// <summary>Material glyph U+E65A.</summary>
    public IconDescriptor Ad => Create(0xE65A);
    /// <summary>Material glyph U+E65B.</summary>
    public IconDescriptor AdGroup => Create(0xE65B);
    /// <summary>Material glyph U+EAE5.</summary>
    public IconDescriptor AdGroupOff => Create(0xEAE5);
    /// <summary>Material glyph U+F7B2.</summary>
    public IconDescriptor AdOff => Create(0xF7B2);
    /// <summary>Material glyph U+F2EB.</summary>
    public IconDescriptor AdUnits => Create(0xF2EB);
    /// <summary>Material glyph U+F4CC.</summary>
    public IconDescriptor AdaptiveAudioMic => Create(0xF4CC);
    /// <summary>Material glyph U+F4CB.</summary>
    public IconDescriptor AdaptiveAudioMicOff => Create(0xF4CB);
    /// <summary>Material glyph U+E60E.</summary>
    public IconDescriptor Adb => Create(0xE60E);
    /// <summary>Material glyph U+E145.</summary>
    public IconDescriptor Add => Create(0xE145);
    /// <summary>Material glyph U+F3DD.</summary>
    public IconDescriptor Add2 => Create(0xF3DD);
    /// <summary>Material glyph U+E439.</summary>
    public IconDescriptor AddAPhoto => Create(0xE439);
    /// <summary>Material glyph U+E72A.</summary>
    public IconDescriptor AddAd => Create(0xE72A);
    /// <summary>Material glyph U+E856.</summary>
    public IconDescriptor AddAlarm => Create(0xE856);
    /// <summary>Material glyph U+E003.</summary>
    public IconDescriptor AddAlert => Create(0xE003);
    /// <summary>Material glyph U+E146.</summary>
    public IconDescriptor AddBox => Create(0xE146);
    /// <summary>Material glyph U+E729.</summary>
    public IconDescriptor AddBusiness => Create(0xE729);
    /// <summary>Material glyph U+F0B7.</summary>
    public IconDescriptor AddCall => Create(0xF0B7);
    /// <summary>Material glyph U+EB86.</summary>
    public IconDescriptor AddCard => Create(0xEB86);
    /// <summary>Material glyph U+EF3C.</summary>
    public IconDescriptor AddChart => Create(0xEF3C);
    /// <summary>Material glyph U+E990.</summary>
    public IconDescriptor AddCircle => Create(0xE990);
    /// <summary>Material glyph U+F425.</summary>
    public IconDescriptor AddColumnLeft => Create(0xF425);
    /// <summary>Material glyph U+F424.</summary>
    public IconDescriptor AddColumnRight => Create(0xF424);
    /// <summary>Material glyph U+E266.</summary>
    public IconDescriptor AddComment => Create(0xE266);
    /// <summary>Material glyph U+F49C.</summary>
    public IconDescriptor AddDiamond => Create(0xF49C);
    /// <summary>Material glyph U+F8EB.</summary>
    public IconDescriptor AddHome => Create(0xF8EB);
    /// <summary>Material glyph U+F8ED.</summary>
    public IconDescriptor AddHomeWork => Create(0xF8ED);
    /// <summary>Material glyph U+E178.</summary>
    public IconDescriptor AddLink => Create(0xE178);
    /// <summary>Material glyph U+E567.</summary>
    public IconDescriptor AddLocation => Create(0xE567);
    /// <summary>Material glyph U+EF3A.</summary>
    public IconDescriptor AddLocationAlt => Create(0xEF3A);
    /// <summary>Material glyph U+E97D.</summary>
    public IconDescriptor AddModerator => Create(0xE97D);
    /// <summary>Material glyph U+E091.</summary>
    public IconDescriptor AddNotes => Create(0xE091);
    /// <summary>Material glyph U+E43E.</summary>
    public IconDescriptor AddPhotoAlternate => Create(0xE43E);
    /// <summary>Material glyph U+E1D3.</summary>
    public IconDescriptor AddReaction => Create(0xE1D3);
    /// <summary>Material glyph U+EF3B.</summary>
    public IconDescriptor AddRoad => Create(0xEF3B);
    /// <summary>Material glyph U+F423.</summary>
    public IconDescriptor AddRowAbove => Create(0xF423);
    /// <summary>Material glyph U+F422.</summary>
    public IconDescriptor AddRowBelow => Create(0xF422);
    /// <summary>Material glyph U+E854.</summary>
    public IconDescriptor AddShoppingCart => Create(0xE854);
    /// <summary>Material glyph U+F23A.</summary>
    public IconDescriptor AddTask => Create(0xF23A);
    /// <summary>Material glyph U+E65C.</summary>
    public IconDescriptor AddToDrive => Create(0xE65C);
    /// <summary>Material glyph U+F2B9.</summary>
    public IconDescriptor AddToHomeScreen => Create(0xF2B9);
    /// <summary>Material glyph U+E39D.</summary>
    public IconDescriptor AddToPhotos => Create(0xE39D);
    /// <summary>Material glyph U+E05C.</summary>
    public IconDescriptor AddToQueue => Create(0xE05C);
    /// <summary>Material glyph U+F48E.</summary>
    public IconDescriptor AddTriangle => Create(0xF48E);
    /// <summary>Material glyph U+EADA.</summary>
    public IconDescriptor AdfScanner => Create(0xEADA);
    /// <summary>Material glyph U+E39E.</summary>
    public IconDescriptor Adjust => Create(0xE39E);
    /// <summary>Material glyph U+E48D.</summary>
    public IconDescriptor AdminMeds => Create(0xE48D);
    /// <summary>Material glyph U+EF3D.</summary>
    public IconDescriptor AdminPanelSettings => Create(0xEF3D);
    /// <summary>Material glyph U+E762.</summary>
    public IconDescriptor AdsClick => Create(0xE762);
    /// <summary>Material glyph U+F888.</summary>
    public IconDescriptor Agender => Create(0xF888);
    /// <summary>Material glyph U+EA79.</summary>
    public IconDescriptor Agriculture => Create(0xEA79);
    /// <summary>Material glyph U+EFD8.</summary>
    public IconDescriptor Air => Create(0xEFD8);
    /// <summary>Material glyph U+E2CA.</summary>
    public IconDescriptor AirFreshener => Create(0xE2CA);
    /// <summary>Material glyph U+E97E.</summary>
    public IconDescriptor AirPurifier => Create(0xE97E);
    /// <summary>Material glyph U+E829.</summary>
    public IconDescriptor AirPurifierGen => Create(0xE829);
    /// <summary>Material glyph U+E630.</summary>
    public IconDescriptor AirlineSeatFlat => Create(0xE630);
    /// <summary>Material glyph U+E631.</summary>
    public IconDescriptor AirlineSeatFlatAngled => Create(0xE631);
    /// <summary>Material glyph U+E632.</summary>
    public IconDescriptor AirlineSeatIndividualSuite => Create(0xE632);
    /// <summary>Material glyph U+E633.</summary>
    public IconDescriptor AirlineSeatLegroomExtra => Create(0xE633);
    /// <summary>Material glyph U+E634.</summary>
    public IconDescriptor AirlineSeatLegroomNormal => Create(0xE634);
    /// <summary>Material glyph U+E635.</summary>
    public IconDescriptor AirlineSeatLegroomReduced => Create(0xE635);
    /// <summary>Material glyph U+E636.</summary>
    public IconDescriptor AirlineSeatReclineExtra => Create(0xE636);
    /// <summary>Material glyph U+E637.</summary>
    public IconDescriptor AirlineSeatReclineNormal => Create(0xE637);
    /// <summary>Material glyph U+E7D0.</summary>
    public IconDescriptor AirlineStops => Create(0xE7D0);
    /// <summary>Material glyph U+E7CA.</summary>
    public IconDescriptor Airlines => Create(0xE7CA);
    /// <summary>Material glyph U+EFD9.</summary>
    public IconDescriptor AirplaneTicket => Create(0xEFD9);
    /// <summary>Material glyph U+E53D.</summary>
    public IconDescriptor AirplanemodeActive => Create(0xE53D);
    /// <summary>Material glyph U+E194.</summary>
    public IconDescriptor AirplanemodeInactive => Create(0xE194);
    /// <summary>Material glyph U+E055.</summary>
    public IconDescriptor Airplay => Create(0xE055);
    /// <summary>Material glyph U+EB3C.</summary>
    public IconDescriptor AirportShuttle => Create(0xEB3C);
    /// <summary>Material glyph U+F154.</summary>
    public IconDescriptor Airware => Create(0xF154);
    /// <summary>Material glyph U+E857.</summary>
    public IconDescriptor AlarmOff => Create(0xE857);
    /// <summary>Material glyph U+E858.</summary>
    public IconDescriptor AlarmOn => Create(0xE858);
    /// <summary>Material glyph U+F35B.</summary>
    public IconDescriptor AlarmPause => Create(0xF35B);
    /// <summary>Material glyph U+F6B0.</summary>
    public IconDescriptor AlarmSmartWake => Create(0xF6B0);
    /// <summary>Material glyph U+E019.</summary>
    public IconDescriptor Album => Create(0xE019);
    /// <summary>Material glyph U+E356.</summary>
    public IconDescriptor AlignCenter => Create(0xE356);
    /// <summary>Material glyph U+F797.</summary>
    public IconDescriptor AlignEnd => Create(0xF797);
    /// <summary>Material glyph U+F796.</summary>
    public IconDescriptor AlignFlexCenter => Create(0xF796);
    /// <summary>Material glyph U+F795.</summary>
    public IconDescriptor AlignFlexEnd => Create(0xF795);
    /// <summary>Material glyph U+F794.</summary>
    public IconDescriptor AlignFlexStart => Create(0xF794);
    /// <summary>Material glyph U+E00F.</summary>
    public IconDescriptor AlignHorizontalCenter => Create(0xE00F);
    /// <summary>Material glyph U+E00D.</summary>
    public IconDescriptor AlignHorizontalLeft => Create(0xE00D);
    /// <summary>Material glyph U+E010.</summary>
    public IconDescriptor AlignHorizontalRight => Create(0xE010);
    /// <summary>Material glyph U+F793.</summary>
    public IconDescriptor AlignItemsStretch => Create(0xF793);
    /// <summary>Material glyph U+F792.</summary>
    public IconDescriptor AlignJustifyCenter => Create(0xF792);
    /// <summary>Material glyph U+F791.</summary>
    public IconDescriptor AlignJustifyFlexEnd => Create(0xF791);
    /// <summary>Material glyph U+F790.</summary>
    public IconDescriptor AlignJustifyFlexStart => Create(0xF790);
    /// <summary>Material glyph U+F78F.</summary>
    public IconDescriptor AlignJustifySpaceAround => Create(0xF78F);
    /// <summary>Material glyph U+F78E.</summary>
    public IconDescriptor AlignJustifySpaceBetween => Create(0xF78E);
    /// <summary>Material glyph U+F78D.</summary>
    public IconDescriptor AlignJustifySpaceEven => Create(0xF78D);
    /// <summary>Material glyph U+F78C.</summary>
    public IconDescriptor AlignJustifyStretch => Create(0xF78C);
    /// <summary>Material glyph U+F78B.</summary>
    public IconDescriptor AlignSelfStretch => Create(0xF78B);
    /// <summary>Material glyph U+F78A.</summary>
    public IconDescriptor AlignSpaceAround => Create(0xF78A);
    /// <summary>Material glyph U+F789.</summary>
    public IconDescriptor AlignSpaceBetween => Create(0xF789);
    /// <summary>Material glyph U+F788.</summary>
    public IconDescriptor AlignSpaceEven => Create(0xF788);
    /// <summary>Material glyph U+F787.</summary>
    public IconDescriptor AlignStart => Create(0xF787);
    /// <summary>Material glyph U+F786.</summary>
    public IconDescriptor AlignStretch => Create(0xF786);
    /// <summary>Material glyph U+E015.</summary>
    public IconDescriptor AlignVerticalBottom => Create(0xE015);
    /// <summary>Material glyph U+E011.</summary>
    public IconDescriptor AlignVerticalCenter => Create(0xE011);
    /// <summary>Material glyph U+E00C.</summary>
    public IconDescriptor AlignVerticalTop => Create(0xE00C);
    /// <summary>Material glyph U+E97F.</summary>
    public IconDescriptor AllInbox => Create(0xE97F);
    /// <summary>Material glyph U+EB3D.</summary>
    public IconDescriptor AllInclusive => Create(0xEB3D);
    /// <summary>Material glyph U+E093.</summary>
    public IconDescriptor AllMatch => Create(0xE093);
    /// <summary>Material glyph U+E90B.</summary>
    public IconDescriptor AllOut => Create(0xE90B);
    /// <summary>Material glyph U+E094.</summary>
    public IconDescriptor Allergies => Create(0xE094);
    /// <summary>Material glyph U+E64E.</summary>
    public IconDescriptor Allergy => Create(0xE64E);
    /// <summary>Material glyph U+F184.</summary>
    public IconDescriptor AltRoute => Create(0xF184);
    /// <summary>Material glyph U+E0E6.</summary>
    public IconDescriptor AlternateEmail => Create(0xE0E6);
    /// <summary>Material glyph U+F873.</summary>
    public IconDescriptor Altitude => Create(0xF873);
    /// <summary>Material glyph U+F6C4.</summary>
    public IconDescriptor AmbientScreen => Create(0xF6C4);
    /// <summary>Material glyph U+F803.</summary>
    public IconDescriptor Ambulance => Create(0xF803);
    /// <summary>Material glyph U+F802.</summary>
    public IconDescriptor Amend => Create(0xF802);
    /// <summary>Material glyph U+EA13.</summary>
    public IconDescriptor AmpStories => Create(0xEA13);
    /// <summary>Material glyph U+EF3E.</summary>
    public IconDescriptor Analytics => Create(0xEF3E);
    /// <summary>Material glyph U+F1CD.</summary>
    public IconDescriptor Anchor => Create(0xF1CD);
    /// <summary>Material glyph U+E859.</summary>
    public IconDescriptor Android => Create(0xE859);
    /// <summary>Material glyph U+EF06.</summary>
    public IconDescriptor AndroidCell4Bar => Create(0xEF06);
    /// <summary>Material glyph U+EF09.</summary>
    public IconDescriptor AndroidCell4BarAlert => Create(0xEF09);
    /// <summary>Material glyph U+EF08.</summary>
    public IconDescriptor AndroidCell4BarOff => Create(0xEF08);
    /// <summary>Material glyph U+EF07.</summary>
    public IconDescriptor AndroidCell4BarPlus => Create(0xEF07);
    /// <summary>Material glyph U+EF02.</summary>
    public IconDescriptor AndroidCell5Bar => Create(0xEF02);
    /// <summary>Material glyph U+EF05.</summary>
    public IconDescriptor AndroidCell5BarAlert => Create(0xEF05);
    /// <summary>Material glyph U+EF04.</summary>
    public IconDescriptor AndroidCell5BarOff => Create(0xEF04);
    /// <summary>Material glyph U+EF03.</summary>
    public IconDescriptor AndroidCell5BarPlus => Create(0xEF03);
    /// <summary>Material glyph U+EF0D.</summary>
    public IconDescriptor AndroidCellDual4Bar => Create(0xEF0D);
    /// <summary>Material glyph U+EF0F.</summary>
    public IconDescriptor AndroidCellDual4BarAlert => Create(0xEF0F);
    /// <summary>Material glyph U+EF0E.</summary>
    public IconDescriptor AndroidCellDual4BarPlus => Create(0xEF0E);
    /// <summary>Material glyph U+EF0A.</summary>
    public IconDescriptor AndroidCellDual5Bar => Create(0xEF0A);
    /// <summary>Material glyph U+EF0C.</summary>
    public IconDescriptor AndroidCellDual5BarAlert => Create(0xEF0C);
    /// <summary>Material glyph U+EF0B.</summary>
    public IconDescriptor AndroidCellDual5BarPlus => Create(0xEF0B);
    /// <summary>Material glyph U+EF16.</summary>
    public IconDescriptor AndroidWifi3Bar => Create(0xEF16);
    /// <summary>Material glyph U+EF1B.</summary>
    public IconDescriptor AndroidWifi3BarAlert => Create(0xEF1B);
    /// <summary>Material glyph U+EF1A.</summary>
    public IconDescriptor AndroidWifi3BarLock => Create(0xEF1A);
    /// <summary>Material glyph U+EF19.</summary>
    public IconDescriptor AndroidWifi3BarOff => Create(0xEF19);
    /// <summary>Material glyph U+EF18.</summary>
    public IconDescriptor AndroidWifi3BarPlus => Create(0xEF18);
    /// <summary>Material glyph U+EF17.</summary>
    public IconDescriptor AndroidWifi3BarQuestion => Create(0xEF17);
    /// <summary>Material glyph U+EF10.</summary>
    public IconDescriptor AndroidWifi4Bar => Create(0xEF10);
    /// <summary>Material glyph U+EF15.</summary>
    public IconDescriptor AndroidWifi4BarAlert => Create(0xEF15);
    /// <summary>Material glyph U+EF14.</summary>
    public IconDescriptor AndroidWifi4BarLock => Create(0xEF14);
    /// <summary>Material glyph U+EF13.</summary>
    public IconDescriptor AndroidWifi4BarOff => Create(0xEF13);
    /// <summary>Material glyph U+EF12.</summary>
    public IconDescriptor AndroidWifi4BarPlus => Create(0xEF12);
    /// <summary>Material glyph U+EF11.</summary>
    public IconDescriptor AndroidWifi4BarQuestion => Create(0xEF11);
    /// <summary>Material glyph U+F49A.</summary>
    public IconDescriptor AnimatedImages => Create(0xF49A);
    /// <summary>Material glyph U+E71C.</summary>
    public IconDescriptor Animation => Create(0xE71C);
    /// <summary>Material glyph U+E87F.</summary>
    public IconDescriptor Announcement => Create(0xE87F);
    /// <summary>Material glyph U+FFFD2.</summary>
    public IconDescriptor Antigravity => Create(0xFFFD2);
    /// <summary>Material glyph U+F2E6.</summary>
    public IconDescriptor Aod => Create(0xF2E6);
    /// <summary>Material glyph U+F89F.</summary>
    public IconDescriptor AodTablet => Create(0xF89F);
    /// <summary>Material glyph U+F6AC.</summary>
    public IconDescriptor AodWatch => Create(0xF6AC);
    /// <summary>Material glyph U+EA40.</summary>
    public IconDescriptor Apartment => Create(0xEA40);
    /// <summary>Material glyph U+F1B7.</summary>
    public IconDescriptor Api => Create(0xF1B7);
    /// <summary>Material glyph U+F88E.</summary>
    public IconDescriptor ApkDocument => Create(0xF88E);
    /// <summary>Material glyph U+F88F.</summary>
    public IconDescriptor ApkInstall => Create(0xF88F);
    /// <summary>Material glyph U+F72F.</summary>
    public IconDescriptor AppBadging => Create(0xF72F);
    /// <summary>Material glyph U+F2E5.</summary>
    public IconDescriptor AppBlocking => Create(0xF2E5);
    /// <summary>Material glyph U+F2CD.</summary>
    public IconDescriptor AppPromo => Create(0xF2CD);
    /// <summary>Material glyph U+EF40.</summary>
    public IconDescriptor AppRegistration => Create(0xEF40);
    /// <summary>Material glyph U+F2D9.</summary>
    public IconDescriptor AppSettingsAlt => Create(0xF2D9);
    /// <summary>Material glyph U+F2DF.</summary>
    public IconDescriptor AppShortcut => Create(0xF2DF);
    /// <summary>Material glyph U+EF7B.</summary>
    public IconDescriptor Apparel => Create(0xEF7B);
    /// <summary>Material glyph U+E982.</summary>
    public IconDescriptor Approval => Create(0xE982);
    /// <summary>Material glyph U+F84A.</summary>
    public IconDescriptor ApprovalDelegation => Create(0xF84A);
    /// <summary>Material glyph U+F2C5.</summary>
    public IconDescriptor ApprovalDelegationOff => Create(0xF2C5);
    /// <summary>Material glyph U+E5C3.</summary>
    public IconDescriptor Apps => Create(0xE5C3);
    /// <summary>Material glyph U+E7CC.</summary>
    public IconDescriptor AppsOutage => Create(0xE7CC);
    /// <summary>Material glyph U+FFEA7.</summary>
    public IconDescriptor AppsPlus => Create(0xFFEA7);
    /// <summary>Material glyph U+F55A.</summary>
    public IconDescriptor Aq => Create(0xF55A);
    /// <summary>Material glyph U+F55B.</summary>
    public IconDescriptor AqIndoor => Create(0xF55B);
    /// <summary>Material glyph U+EF7C.</summary>
    public IconDescriptor ArOnYou => Create(0xEF7C);
    /// <summary>Material glyph U+E983.</summary>
    public IconDescriptor ArStickers => Create(0xE983);
    /// <summary>Material glyph U+EA3B.</summary>
    public IconDescriptor Architecture => Create(0xEA3B);
    /// <summary>Material glyph U+E149.</summary>
    public IconDescriptor Archive => Create(0xE149);
    /// <summary>Material glyph U+E770.</summary>
    public IconDescriptor AreaChart => Create(0xE770);
    /// <summary>Material glyph U+E78A.</summary>
    public IconDescriptor ArmingCountdown => Create(0xE78A);
    /// <summary>Material glyph U+F5D7.</summary>
    public IconDescriptor ArrowAndEdge => Create(0xF5D7);
    /// <summary>Material glyph U+E5C4.</summary>
    public IconDescriptor ArrowBack => Create(0xE5C4);
    /// <summary>Material glyph U+F43A.</summary>
    public IconDescriptor ArrowBack2 => Create(0xF43A);
    /// <summary>Material glyph U+E5E0.</summary>
    public IconDescriptor ArrowBackIos => Create(0xE5E0);
    /// <summary>Material glyph U+E2EA.</summary>
    public IconDescriptor ArrowBackIosNew => Create(0xE2EA);
    /// <summary>Material glyph U+F181.</summary>
    public IconDescriptor ArrowCircleDown => Create(0xF181);
    /// <summary>Material glyph U+EAA7.</summary>
    public IconDescriptor ArrowCircleLeft => Create(0xEAA7);
    /// <summary>Material glyph U+EAAA.</summary>
    public IconDescriptor ArrowCircleRight => Create(0xEAAA);
    /// <summary>Material glyph U+F182.</summary>
    public IconDescriptor ArrowCircleUp => Create(0xF182);
    /// <summary>Material glyph U+F4B6.</summary>
    public IconDescriptor ArrowCoolDown => Create(0xF4B6);
    /// <summary>Material glyph U+E5DB.</summary>
    public IconDescriptor ArrowDownward => Create(0xE5DB);
    /// <summary>Material glyph U+E984.</summary>
    public IconDescriptor ArrowDownwardAlt => Create(0xE984);
    /// <summary>Material glyph U+E5C5.</summary>
    public IconDescriptor ArrowDropDown => Create(0xE5C5);
    /// <summary>Material glyph U+E5C6.</summary>
    public IconDescriptor ArrowDropDownCircle => Create(0xE5C6);
    /// <summary>Material glyph U+E5C7.</summary>
    public IconDescriptor ArrowDropUp => Create(0xE5C7);
    /// <summary>Material glyph U+E5C8.</summary>
    public IconDescriptor ArrowForward => Create(0xE5C8);
    /// <summary>Material glyph U+E5E1.</summary>
    public IconDescriptor ArrowForwardIos => Create(0xE5E1);
    /// <summary>Material glyph U+F837.</summary>
    public IconDescriptor ArrowInsert => Create(0xF837);
    /// <summary>Material glyph U+E5DE.</summary>
    public IconDescriptor ArrowLeft => Create(0xE5DE);
    /// <summary>Material glyph U+EF7D.</summary>
    public IconDescriptor ArrowLeftAlt => Create(0xEF7D);
    /// <summary>Material glyph U+F3D3.</summary>
    public IconDescriptor ArrowMenuClose => Create(0xF3D3);
    /// <summary>Material glyph U+F3D2.</summary>
    public IconDescriptor ArrowMenuOpen => Create(0xF3D2);
    /// <summary>Material glyph U+F5D6.</summary>
    public IconDescriptor ArrowOrEdge => Create(0xF5D6);
    /// <summary>Material glyph U+F8CE.</summary>
    public IconDescriptor ArrowOutward => Create(0xF8CE);
    /// <summary>Material glyph U+F69B.</summary>
    public IconDescriptor ArrowRange => Create(0xF69B);
    /// <summary>Material glyph U+E5DF.</summary>
    public IconDescriptor ArrowRight => Create(0xE5DF);
    /// <summary>Material glyph U+E941.</summary>
    public IconDescriptor ArrowRightAlt => Create(0xE941);
    /// <summary>Material glyph U+F82F.</summary>
    public IconDescriptor ArrowSelectorTool => Create(0xF82F);
    /// <summary>Material glyph U+EEF6.</summary>
    public IconDescriptor ArrowShapeUp => Create(0xEEF6);
    /// <summary>Material glyph U+EEF7.</summary>
    public IconDescriptor ArrowShapeUpStack => Create(0xEEF7);
    /// <summary>Material glyph U+EEF8.</summary>
    public IconDescriptor ArrowShapeUpStack2 => Create(0xEEF8);
    /// <summary>Material glyph U+EA04.</summary>
    public IconDescriptor ArrowSplit => Create(0xEA04);
    /// <summary>Material glyph U+F72E.</summary>
    public IconDescriptor ArrowTopLeft => Create(0xF72E);
    /// <summary>Material glyph U+F72D.</summary>
    public IconDescriptor ArrowTopRight => Create(0xF72D);
    /// <summary>Material glyph U+F3F4.</summary>
    public IconDescriptor ArrowUploadProgress => Create(0xF3F4);
    /// <summary>Material glyph U+F3F5.</summary>
    public IconDescriptor ArrowUploadReady => Create(0xF3F5);
    /// <summary>Material glyph U+E5D8.</summary>
    public IconDescriptor ArrowUpward => Create(0xE5D8);
    /// <summary>Material glyph U+E986.</summary>
    public IconDescriptor ArrowUpwardAlt => Create(0xE986);
    /// <summary>Material glyph U+F4B5.</summary>
    public IconDescriptor ArrowWarmUp => Create(0xF4B5);
    /// <summary>Material glyph U+F394.</summary>
    public IconDescriptor ArrowsInput => Create(0xF394);
    /// <summary>Material glyph U+EEE4.</summary>
    public IconDescriptor ArrowsLeftRightCircle => Create(0xEEE4);
    /// <summary>Material glyph U+F8AB.</summary>
    public IconDescriptor ArrowsMoreDown => Create(0xF8AB);
    /// <summary>Material glyph U+F8AC.</summary>
    public IconDescriptor ArrowsMoreUp => Create(0xF8AC);
    /// <summary>Material glyph U+F393.</summary>
    public IconDescriptor ArrowsOutput => Create(0xF393);
    /// <summary>Material glyph U+F72C.</summary>
    public IconDescriptor ArrowsOutward => Create(0xF72C);
    /// <summary>Material glyph U+EEE3.</summary>
    public IconDescriptor ArrowsUpDownCircle => Create(0xEEE3);
    /// <summary>Material glyph U+E060.</summary>
    public IconDescriptor ArtTrack => Create(0xE060);
    /// <summary>Material glyph U+EF42.</summary>
    public IconDescriptor Article => Create(0xEF42);
    /// <summary>Material glyph U+F368.</summary>
    public IconDescriptor ArticlePerson => Create(0xF368);
    /// <summary>Material glyph U+F587.</summary>
    public IconDescriptor ArticleShortcut => Create(0xF587);
    /// <summary>Material glyph U+E01A.</summary>
    public IconDescriptor Artist => Create(0xE01A);
    /// <summary>Material glyph U+E85B.</summary>
    public IconDescriptor AspectRatio => Create(0xE85B);
    /// <summary>Material glyph U+F0CC.</summary>
    public IconDescriptor Assessment => Create(0xF0CC);
    /// <summary>Material glyph U+E85D.</summary>
    public IconDescriptor Assignment => Create(0xE85D);
    /// <summary>Material glyph U+F848.</summary>
    public IconDescriptor AssignmentAdd => Create(0xF848);
    /// <summary>Material glyph U+EEEC.</summary>
    public IconDescriptor AssignmentGlobe => Create(0xEEEC);
    /// <summary>Material glyph U+E85E.</summary>
    public IconDescriptor AssignmentInd => Create(0xE85E);
    /// <summary>Material glyph U+E85F.</summary>
    public IconDescriptor AssignmentLate => Create(0xE85F);
    /// <summary>Material glyph U+E860.</summary>
    public IconDescriptor AssignmentReturn => Create(0xE860);
    /// <summary>Material glyph U+E861.</summary>
    public IconDescriptor AssignmentReturned => Create(0xE861);
    /// <summary>Material glyph U+E862.</summary>
    public IconDescriptor AssignmentTurnedIn => Create(0xE862);
    /// <summary>Material glyph U+F8D5.</summary>
    public IconDescriptor AssistWalker => Create(0xF8D5);
    /// <summary>Material glyph U+E39F.</summary>
    public IconDescriptor Assistant => Create(0xE39F);
    /// <summary>Material glyph U+E987.</summary>
    public IconDescriptor AssistantDevice => Create(0xE987);
    /// <summary>Material glyph U+E988.</summary>
    public IconDescriptor AssistantDirection => Create(0xE988);
    /// <summary>Material glyph U+E989.</summary>
    public IconDescriptor AssistantNavigation => Create(0xE989);
    /// <summary>Material glyph U+F6C1.</summary>
    public IconDescriptor AssistantOnHub => Create(0xF6C1);
    /// <summary>Material glyph U+F0C6.</summary>
    public IconDescriptor AssistantPhoto => Create(0xF0C6);
    /// <summary>Material glyph U+EB6F.</summary>
    public IconDescriptor AssuredWorkload => Create(0xEB6F);
    /// <summary>Material glyph U+F525.</summary>
    public IconDescriptor Asterisk => Create(0xF525);
    /// <summary>Material glyph U+F1D9.</summary>
    public IconDescriptor AstrophotographyAuto => Create(0xF1D9);
    /// <summary>Material glyph U+F1DA.</summary>
    public IconDescriptor AstrophotographyOff => Create(0xF1DA);
    /// <summary>Material glyph U+E573.</summary>
    public IconDescriptor Atm => Create(0xE573);
    /// <summary>Material glyph U+EBC7.</summary>
    public IconDescriptor Atr => Create(0xEBC7);
    /// <summary>Material glyph U+EA5E.</summary>
    public IconDescriptor AttachEmail => Create(0xEA5E);
    /// <summary>Material glyph U+E226.</summary>
    public IconDescriptor AttachFile => Create(0xE226);
    /// <summary>Material glyph U+F841.</summary>
    public IconDescriptor AttachFileAdd => Create(0xF841);
    /// <summary>Material glyph U+F4D9.</summary>
    public IconDescriptor AttachFileOff => Create(0xF4D9);
    /// <summary>Material glyph U+E227.</summary>
    public IconDescriptor AttachMoney => Create(0xE227);
    /// <summary>Material glyph U+E2BC.</summary>
    public IconDescriptor Attachment => Create(0xE2BC);
    /// <summary>Material glyph U+EA52.</summary>
    public IconDescriptor Attractions => Create(0xEA52);
    /// <summary>Material glyph U+EFDB.</summary>
    public IconDescriptor Attribution => Create(0xEFDB);
    /// <summary>Material glyph U+FFF03.</summary>
    public IconDescriptor AudioCapture => Create(0xFFF03);
    /// <summary>Material glyph U+F58C.</summary>
    public IconDescriptor AudioDescription => Create(0xF58C);
    /// <summary>Material glyph U+EB82.</summary>
    public IconDescriptor AudioFile => Create(0xEB82);
    /// <summary>Material glyph U+F5D3.</summary>
    public IconDescriptor AudioVideoReceiver => Create(0xF5D3);
    /// <summary>Material glyph U+E405.</summary>
    public IconDescriptor Audiotrack => Create(0xE405);
    /// <summary>Material glyph U+F8AD.</summary>
    public IconDescriptor AutoActivityZone => Create(0xF8AD);
    /// <summary>Material glyph U+E65F.</summary>
    public IconDescriptor AutoAwesome => Create(0xE65F);
    /// <summary>Material glyph U+E660.</summary>
    public IconDescriptor AutoAwesomeMosaic => Create(0xE660);
    /// <summary>Material glyph U+E661.</summary>
    public IconDescriptor AutoAwesomeMotion => Create(0xE661);
    /// <summary>Material glyph U+EA4C.</summary>
    public IconDescriptor AutoDelete => Create(0xEA4C);
    /// <summary>Material glyph U+F83E.</summary>
    public IconDescriptor AutoDetectVoice => Create(0xF83E);
    /// <summary>Material glyph U+E98A.</summary>
    public IconDescriptor AutoDrawSolid => Create(0xE98A);
    /// <summary>Material glyph U+E663.</summary>
    public IconDescriptor AutoFix => Create(0xE663);
    /// <summary>Material glyph U+E664.</summary>
    public IconDescriptor AutoFixNormal => Create(0xE664);
    /// <summary>Material glyph U+E665.</summary>
    public IconDescriptor AutoFixOff => Create(0xE665);
    /// <summary>Material glyph U+E4FB.</summary>
    public IconDescriptor AutoGraph => Create(0xE4FB);
    /// <summary>Material glyph U+F6BE.</summary>
    public IconDescriptor AutoLabel => Create(0xF6BE);
    /// <summary>Material glyph U+F6BF.</summary>
    public IconDescriptor AutoMeetingRoom => Create(0xF6BF);
    /// <summary>Material glyph U+EC20.</summary>
    public IconDescriptor AutoMode => Create(0xEC20);
    /// <summary>Material glyph U+F219.</summary>
    public IconDescriptor AutoReadPause => Create(0xF219);
    /// <summary>Material glyph U+F216.</summary>
    public IconDescriptor AutoReadPlay => Create(0xF216);
    /// <summary>Material glyph U+E214.</summary>
    public IconDescriptor AutoSchedule => Create(0xE214);
    /// <summary>Material glyph U+E666.</summary>
    public IconDescriptor AutoStories => Create(0xE666);
    /// <summary>Material glyph U+F267.</summary>
    public IconDescriptor AutoStoriesOff => Create(0xF267);
    /// <summary>Material glyph U+EF7F.</summary>
    public IconDescriptor AutoTimer => Create(0xEF7F);
    /// <summary>Material glyph U+E71E.</summary>
    public IconDescriptor AutoTowing => Create(0xE71E);
    /// <summary>Material glyph U+F53F.</summary>
    public IconDescriptor AutoTransmission => Create(0xF53F);
    /// <summary>Material glyph U+F6C0.</summary>
    public IconDescriptor AutoVideocam => Create(0xF6C0);
    /// <summary>Material glyph U+EFDC.</summary>
    public IconDescriptor AutofpsSelect => Create(0xEFDC);
    /// <summary>Material glyph U+F421.</summary>
    public IconDescriptor Automation => Create(0xF421);
    /// <summary>Material glyph U+F6B6.</summary>
    public IconDescriptor Autopause => Create(0xF6B6);
    /// <summary>Material glyph U+F84B.</summary>
    public IconDescriptor Autopay => Create(0xF84B);
    /// <summary>Material glyph U+F6B5.</summary>
    public IconDescriptor Autoplay => Create(0xF6B5);
    /// <summary>Material glyph U+E863.</summary>
    public IconDescriptor Autorenew => Create(0xE863);
    /// <summary>Material glyph U+F682.</summary>
    public IconDescriptor Autostop => Create(0xF682);
    /// <summary>Material glyph U+F4B0.</summary>
    public IconDescriptor Av1 => Create(0xF4B0);
    /// <summary>Material glyph U+E01B.</summary>
    public IconDescriptor AvTimer => Create(0xE01B);
    /// <summary>Material glyph U+F4AF.</summary>
    public IconDescriptor Avc => Create(0xF4AF);
    /// <summary>Material glyph U+F6BB.</summary>
    public IconDescriptor AvgPace => Create(0xF6BB);
    /// <summary>Material glyph U+F813.</summary>
    public IconDescriptor AvgTime => Create(0xF813);
    /// <summary>Material glyph U+FFFA7.</summary>
    public IconDescriptor AvocadoBean => Create(0xFFFA7);
    /// <summary>Material glyph U+F241.</summary>
    public IconDescriptor AwardMeal => Create(0xF241);
    /// <summary>Material glyph U+F612.</summary>
    public IconDescriptor AwardStar => Create(0xF612);
    /// <summary>Material glyph U+F6EC.</summary>
    public IconDescriptor Azm => Create(0xF6EC);
    /// <summary>Material glyph U+EEE2.</summary>
    public IconDescriptor BCircle => Create(0xEEE2);
    /// <summary>Material glyph U+F19B.</summary>
    public IconDescriptor BabyChangingStation => Create(0xF19B);
    /// <summary>Material glyph U+E764.</summary>
    public IconDescriptor BackHand => Create(0xE764);
    /// <summary>Material glyph U+F72B.</summary>
    public IconDescriptor BackToTab => Create(0xF72B);
    /// <summary>Material glyph U+F79E.</summary>
    public IconDescriptor BackgroundDotLarge => Create(0xF79E);
    /// <summary>Material glyph U+F514.</summary>
    public IconDescriptor BackgroundDotSmall => Create(0xF514);
    /// <summary>Material glyph U+F79D.</summary>
    public IconDescriptor BackgroundGridSmall => Create(0xF79D);
    /// <summary>Material glyph U+F20A.</summary>
    public IconDescriptor BackgroundReplace => Create(0xF20A);
    /// <summary>Material glyph U+F7ED.</summary>
    public IconDescriptor BacklightHigh => Create(0xF7ED);
    /// <summary>Material glyph U+F4EF.</summary>
    public IconDescriptor BacklightHighOff => Create(0xF4EF);
    /// <summary>Material glyph U+F7EC.</summary>
    public IconDescriptor BacklightLow => Create(0xF7EC);
    /// <summary>Material glyph U+F19C.</summary>
    public IconDescriptor Backpack => Create(0xF19C);
    /// <summary>Material glyph U+E14A.</summary>
    public IconDescriptor Backspace => Create(0xE14A);
    /// <summary>Material glyph U+E864.</summary>
    public IconDescriptor Backup => Create(0xE864);
    /// <summary>Material glyph U+EF43.</summary>
    public IconDescriptor BackupTable => Create(0xEF43);
    /// <summary>Material glyph U+EA67.</summary>
    public IconDescriptor Badge => Create(0xEA67);
    /// <summary>Material glyph U+F156.</summary>
    public IconDescriptor BadgeCriticalBattery => Create(0xF156);
    /// <summary>Material glyph U+F2A8.</summary>
    public IconDescriptor Badminton => Create(0xF2A8);
    /// <summary>Material glyph U+EA53.</summary>
    public IconDescriptor BakeryDining => Create(0xEA53);
    /// <summary>Material glyph U+EAF6.</summary>
    public IconDescriptor Balance => Create(0xEAF6);
    /// <summary>Material glyph U+E58F.</summary>
    public IconDescriptor Balcony => Create(0xE58F);
    /// <summary>Material glyph U+E172.</summary>
    public IconDescriptor Ballot => Create(0xE172);
    /// <summary>Material glyph U+E26B.</summary>
    public IconDescriptor BarChart => Create(0xE26B);
    /// <summary>Material glyph U+F681.</summary>
    public IconDescriptor BarChart4Bars => Create(0xF681);
    /// <summary>Material glyph U+F411.</summary>
    public IconDescriptor BarChartOff => Create(0xF411);
    /// <summary>Material glyph U+E70B.</summary>
    public IconDescriptor Barcode => Create(0xE70B);
    /// <summary>Material glyph U+F85C.</summary>
    public IconDescriptor BarcodeReader => Create(0xF85C);
    /// <summary>Material glyph U+E70C.</summary>
    public IconDescriptor BarcodeScanner => Create(0xE70C);
    /// <summary>Material glyph U+F871.</summary>
    public IconDescriptor Barefoot => Create(0xF871);
    /// <summary>Material glyph U+F0F5.</summary>
    public IconDescriptor BatchPrediction => Create(0xF0F5);
    /// <summary>Material glyph U+F286.</summary>
    public IconDescriptor BathBedrock => Create(0xF286);
    /// <summary>Material glyph U+F6FB.</summary>
    public IconDescriptor BathOutdoor => Create(0xF6FB);
    /// <summary>Material glyph U+F6FA.</summary>
    public IconDescriptor BathPrivate => Create(0xF6FA);
    /// <summary>Material glyph U+F6F9.</summary>
    public IconDescriptor BathPublicLarge => Create(0xF6F9);
    /// <summary>Material glyph U+F2A0.</summary>
    public IconDescriptor BathSoak => Create(0xF2A0);
    /// <summary>Material glyph U+EFDD.</summary>
    public IconDescriptor Bathroom => Create(0xEFDD);
    /// <summary>Material glyph U+EA41.</summary>
    public IconDescriptor Bathtub => Create(0xEA41);
    /// <summary>Material glyph U+EBDC.</summary>
    public IconDescriptor Battery0Bar => Create(0xEBDC);
    /// <summary>Material glyph U+F09C.</summary>
    public IconDescriptor Battery1Bar => Create(0xF09C);
    /// <summary>Material glyph U+F09D.</summary>
    public IconDescriptor Battery2Bar => Create(0xF09D);
    /// <summary>Material glyph U+F09E.</summary>
    public IconDescriptor Battery3Bar => Create(0xF09E);
    /// <summary>Material glyph U+F09F.</summary>
    public IconDescriptor Battery4Bar => Create(0xF09F);
    /// <summary>Material glyph U+F0A0.</summary>
    public IconDescriptor Battery5Bar => Create(0xF0A0);
    /// <summary>Material glyph U+F0A1.</summary>
    public IconDescriptor Battery6Bar => Create(0xF0A1);
    /// <summary>Material glyph U+E19C.</summary>
    public IconDescriptor BatteryAlert => Create(0xE19C);
    /// <summary>Material glyph U+F30D.</summary>
    public IconDescriptor BatteryAndroid0 => Create(0xF30D);
    /// <summary>Material glyph U+F30C.</summary>
    public IconDescriptor BatteryAndroid1 => Create(0xF30C);
    /// <summary>Material glyph U+F30B.</summary>
    public IconDescriptor BatteryAndroid2 => Create(0xF30B);
    /// <summary>Material glyph U+F30A.</summary>
    public IconDescriptor BatteryAndroid3 => Create(0xF30A);
    /// <summary>Material glyph U+F309.</summary>
    public IconDescriptor BatteryAndroid4 => Create(0xF309);
    /// <summary>Material glyph U+F308.</summary>
    public IconDescriptor BatteryAndroid5 => Create(0xF308);
    /// <summary>Material glyph U+F307.</summary>
    public IconDescriptor BatteryAndroid6 => Create(0xF307);
    /// <summary>Material glyph U+F306.</summary>
    public IconDescriptor BatteryAndroidAlert => Create(0xF306);
    /// <summary>Material glyph U+F305.</summary>
    public IconDescriptor BatteryAndroidBolt => Create(0xF305);
    /// <summary>Material glyph U+F257.</summary>
    public IconDescriptor BatteryAndroidFrame1 => Create(0xF257);
    /// <summary>Material glyph U+F256.</summary>
    public IconDescriptor BatteryAndroidFrame2 => Create(0xF256);
    /// <summary>Material glyph U+F255.</summary>
    public IconDescriptor BatteryAndroidFrame3 => Create(0xF255);
    /// <summary>Material glyph U+F254.</summary>
    public IconDescriptor BatteryAndroidFrame4 => Create(0xF254);
    /// <summary>Material glyph U+F253.</summary>
    public IconDescriptor BatteryAndroidFrame5 => Create(0xF253);
    /// <summary>Material glyph U+F252.</summary>
    public IconDescriptor BatteryAndroidFrame6 => Create(0xF252);
    /// <summary>Material glyph U+F251.</summary>
    public IconDescriptor BatteryAndroidFrameAlert => Create(0xF251);
    /// <summary>Material glyph U+F250.</summary>
    public IconDescriptor BatteryAndroidFrameBolt => Create(0xF250);
    /// <summary>Material glyph U+F24F.</summary>
    public IconDescriptor BatteryAndroidFrameFull => Create(0xF24F);
    /// <summary>Material glyph U+F24E.</summary>
    public IconDescriptor BatteryAndroidFramePlus => Create(0xF24E);
    /// <summary>Material glyph U+F24D.</summary>
    public IconDescriptor BatteryAndroidFrameQuestion => Create(0xF24D);
    /// <summary>Material glyph U+F24C.</summary>
    public IconDescriptor BatteryAndroidFrameShare => Create(0xF24C);
    /// <summary>Material glyph U+F24B.</summary>
    public IconDescriptor BatteryAndroidFrameShield => Create(0xF24B);
    /// <summary>Material glyph U+F304.</summary>
    public IconDescriptor BatteryAndroidFull => Create(0xF304);
    /// <summary>Material glyph U+F303.</summary>
    public IconDescriptor BatteryAndroidPlus => Create(0xF303);
    /// <summary>Material glyph U+F302.</summary>
    public IconDescriptor BatteryAndroidQuestion => Create(0xF302);
    /// <summary>Material glyph U+F301.</summary>
    public IconDescriptor BatteryAndroidShare => Create(0xF301);
    /// <summary>Material glyph U+F300.</summary>
    public IconDescriptor BatteryAndroidShield => Create(0xF300);
    /// <summary>Material glyph U+F7EB.</summary>
    public IconDescriptor BatteryChange => Create(0xF7EB);
    /// <summary>Material glyph U+F0A2.</summary>
    public IconDescriptor BatteryCharging20 => Create(0xF0A2);
    /// <summary>Material glyph U+FFF3E.</summary>
    public IconDescriptor BatteryCharging202 => Create(0xFFF3E);
    /// <summary>Material glyph U+F0A3.</summary>
    public IconDescriptor BatteryCharging30 => Create(0xF0A3);
    /// <summary>Material glyph U+FFF3D.</summary>
    public IconDescriptor BatteryCharging302 => Create(0xFFF3D);
    /// <summary>Material glyph U+F0A4.</summary>
    public IconDescriptor BatteryCharging50 => Create(0xF0A4);
    /// <summary>Material glyph U+FFF3C.</summary>
    public IconDescriptor BatteryCharging502 => Create(0xFFF3C);
    /// <summary>Material glyph U+F0A5.</summary>
    public IconDescriptor BatteryCharging60 => Create(0xF0A5);
    /// <summary>Material glyph U+FFF3B.</summary>
    public IconDescriptor BatteryCharging602 => Create(0xFFF3B);
    /// <summary>Material glyph U+F0A6.</summary>
    public IconDescriptor BatteryCharging80 => Create(0xF0A6);
    /// <summary>Material glyph U+FFF3A.</summary>
    public IconDescriptor BatteryCharging802 => Create(0xFFF3A);
    /// <summary>Material glyph U+F0A7.</summary>
    public IconDescriptor BatteryCharging90 => Create(0xF0A7);
    /// <summary>Material glyph U+E1A3.</summary>
    public IconDescriptor BatteryChargingFull => Create(0xE1A3);
    /// <summary>Material glyph U+FFF39.</summary>
    public IconDescriptor BatteryChargingFull2 => Create(0xFFF39);
    /// <summary>Material glyph U+F7EA.</summary>
    public IconDescriptor BatteryError => Create(0xF7EA);
    /// <summary>Material glyph U+E1A5.</summary>
    public IconDescriptor BatteryFull => Create(0xE1A5);
    /// <summary>Material glyph U+F13B.</summary>
    public IconDescriptor BatteryFullAlt => Create(0xF13B);
    /// <summary>Material glyph U+F8AE.</summary>
    public IconDescriptor BatteryHoriz000 => Create(0xF8AE);
    /// <summary>Material glyph U+F8AF.</summary>
    public IconDescriptor BatteryHoriz050 => Create(0xF8AF);
    /// <summary>Material glyph U+F8B0.</summary>
    public IconDescriptor BatteryHoriz075 => Create(0xF8B0);
    /// <summary>Material glyph U+F155.</summary>
    public IconDescriptor BatteryLow => Create(0xF155);
    /// <summary>Material glyph U+F7E9.</summary>
    public IconDescriptor BatteryPlus => Create(0xF7E9);
    /// <summary>Material glyph U+E206.</summary>
    public IconDescriptor BatteryProfile => Create(0xE206);
    /// <summary>Material glyph U+EFDE.</summary>
    public IconDescriptor BatterySaver => Create(0xEFDE);
    /// <summary>Material glyph U+F67E.</summary>
    public IconDescriptor BatteryShare => Create(0xF67E);
    /// <summary>Material glyph U+F67D.</summary>
    public IconDescriptor BatteryStatusGood => Create(0xF67D);
    /// <summary>Material glyph U+E1A6.</summary>
    public IconDescriptor BatteryUnknown => Create(0xE1A6);
    /// <summary>Material glyph U+F8B1.</summary>
    public IconDescriptor BatteryVert005 => Create(0xF8B1);
    /// <summary>Material glyph U+F8B2.</summary>
    public IconDescriptor BatteryVert020 => Create(0xF8B2);
    /// <summary>Material glyph U+F8B3.</summary>
    public IconDescriptor BatteryVert050 => Create(0xF8B3);
    /// <summary>Material glyph U+EB3E.</summary>
    public IconDescriptor BeachAccess => Create(0xEB3E);
    /// <summary>Material glyph U+EFDF.</summary>
    public IconDescriptor Bed => Create(0xEFDF);
    /// <summary>Material glyph U+EFE0.</summary>
    public IconDescriptor BedroomBaby => Create(0xEFE0);
    /// <summary>Material glyph U+EFE1.</summary>
    public IconDescriptor BedroomChild => Create(0xEFE1);
    /// <summary>Material glyph U+EFE2.</summary>
    public IconDescriptor BedroomParent => Create(0xEFE2);
    /// <summary>Material glyph U+F159.</summary>
    public IconDescriptor Bedtime => Create(0xF159);
    /// <summary>Material glyph U+EB76.</summary>
    public IconDescriptor BedtimeOff => Create(0xEB76);
    /// <summary>Material glyph U+E52D.</summary>
    public IconDescriptor Beenhere => Create(0xE52D);
    /// <summary>Material glyph U+F285.</summary>
    public IconDescriptor BeerMeal => Create(0xF285);
    /// <summary>Material glyph U+F1F4.</summary>
    public IconDescriptor Bento => Create(0xF1F4);
    /// <summary>Material glyph U+F6EB.</summary>
    public IconDescriptor Bia => Create(0xF6EB);
    /// <summary>Material glyph U+E667.</summary>
    public IconDescriptor BidLandscape => Create(0xE667);
    /// <summary>Material glyph U+EF81.</summary>
    public IconDescriptor BidLandscapeDisabled => Create(0xEF81);
    /// <summary>Material glyph U+E669.</summary>
    public IconDescriptor BigtopUpdates => Create(0xE669);
    /// <summary>Material glyph U+F47B.</summary>
    public IconDescriptor BikeDock => Create(0xF47B);
    /// <summary>Material glyph U+F47A.</summary>
    public IconDescriptor BikeLane => Create(0xF47A);
    /// <summary>Material glyph U+EF45.</summary>
    public IconDescriptor BikeScooter => Create(0xEF45);
    /// <summary>Material glyph U+EA3A.</summary>
    public IconDescriptor Biotech => Create(0xEA3A);
    /// <summary>Material glyph U+E828.</summary>
    public IconDescriptor Blanket => Create(0xE828);
    /// <summary>Material glyph U+EFE3.</summary>
    public IconDescriptor Blender => Create(0xEFE3);
    /// <summary>Material glyph U+F8D6.</summary>
    public IconDescriptor Blind => Create(0xF8D6);
    /// <summary>Material glyph U+E286.</summary>
    public IconDescriptor Blinds => Create(0xE286);
    /// <summary>Material glyph U+FFF78.</summary>
    public IconDescriptor Blinds2 => Create(0xFFF78);
    /// <summary>Material glyph U+FFF79.</summary>
    public IconDescriptor Blinds2Closed => Create(0xFFF79);
    /// <summary>Material glyph U+EC1F.</summary>
    public IconDescriptor BlindsClosed => Create(0xEC1F);
    /// <summary>Material glyph U+F08C.</summary>
    public IconDescriptor Block => Create(0xF08C);
    /// <summary>Material glyph U+E097.</summary>
    public IconDescriptor BloodPressure => Create(0xE097);
    /// <summary>Material glyph U+EFE4.</summary>
    public IconDescriptor Bloodtype => Create(0xEFE4);
    /// <summary>Material glyph U+E1A7.</summary>
    public IconDescriptor Bluetooth => Create(0xE1A7);
    /// <summary>Material glyph U+E60F.</summary>
    public IconDescriptor BluetoothAudio => Create(0xE60F);
    /// <summary>Material glyph U+E1A8.</summary>
    public IconDescriptor BluetoothConnected => Create(0xE1A8);
    /// <summary>Material glyph U+E1A9.</summary>
    public IconDescriptor BluetoothDisabled => Create(0xE1A9);
    /// <summary>Material glyph U+EFE5.</summary>
    public IconDescriptor BluetoothDrive => Create(0xEFE5);
    /// <summary>Material glyph U+E3A2.</summary>
    public IconDescriptor BlurCircular => Create(0xE3A2);
    /// <summary>Material glyph U+E3A3.</summary>
    public IconDescriptor BlurLinear => Create(0xE3A3);
    /// <summary>Material glyph U+E84C.</summary>
    public IconDescriptor BlurMedium => Create(0xE84C);
    /// <summary>Material glyph U+E3A4.</summary>
    public IconDescriptor BlurOff => Create(0xE3A4);
    /// <summary>Material glyph U+E3A5.</summary>
    public IconDescriptor BlurOn => Create(0xE3A5);
    /// <summary>Material glyph U+E8CF.</summary>
    public IconDescriptor BlurShort => Create(0xE8CF);
    /// <summary>Material glyph U+F36D.</summary>
    public IconDescriptor BoatBus => Create(0xF36D);
    /// <summary>Material glyph U+F36C.</summary>
    public IconDescriptor BoatRailway => Create(0xF36C);
    /// <summary>Material glyph U+E098.</summary>
    public IconDescriptor BodyFat => Create(0xE098);
    /// <summary>Material glyph U+E099.</summary>
    public IconDescriptor BodySystem => Create(0xE099);
    /// <summary>Material glyph U+EA0B.</summary>
    public IconDescriptor Bolt => Create(0xEA0B);
    /// <summary>Material glyph U+FFF6A.</summary>
    public IconDescriptor BoltBoost => Create(0xFFF6A);
    /// <summary>Material glyph U+F568.</summary>
    public IconDescriptor Bomb => Create(0xF568);
    /// <summary>Material glyph U+E86E.</summary>
    public IconDescriptor Book => Create(0xE86E);
    /// <summary>Material glyph U+F53E.</summary>
    public IconDescriptor Book2 => Create(0xF53E);
    /// <summary>Material glyph U+F53D.</summary>
    public IconDescriptor Book3 => Create(0xF53D);
    /// <summary>Material glyph U+F53C.</summary>
    public IconDescriptor Book4 => Create(0xF53C);
    /// <summary>Material glyph U+F53B.</summary>
    public IconDescriptor Book5 => Create(0xF53B);
    /// <summary>Material glyph U+F3DF.</summary>
    public IconDescriptor Book6 => Create(0xF3DF);
    /// <summary>Material glyph U+F2E4.</summary>
    public IconDescriptor BookOnline => Create(0xF2E4);
    /// <summary>Material glyph U+F3E7.</summary>
    public IconDescriptor BookRibbon => Create(0xF3E7);
    /// <summary>Material glyph U+E8E7.</summary>
    public IconDescriptor Bookmark => Create(0xE8E7);
    /// <summary>Material glyph U+E598.</summary>
    public IconDescriptor BookmarkAdd => Create(0xE598);
    /// <summary>Material glyph U+E599.</summary>
    public IconDescriptor BookmarkAdded => Create(0xE599);
    /// <summary>Material glyph U+F410.</summary>
    public IconDescriptor BookmarkBag => Create(0xF410);
    /// <summary>Material glyph U+F457.</summary>
    public IconDescriptor BookmarkCheck => Create(0xF457);
    /// <summary>Material glyph U+F456.</summary>
    public IconDescriptor BookmarkFlag => Create(0xF456);
    /// <summary>Material glyph U+F455.</summary>
    public IconDescriptor BookmarkHeart => Create(0xF455);
    /// <summary>Material glyph U+F7B1.</summary>
    public IconDescriptor BookmarkManager => Create(0xF7B1);
    /// <summary>Material glyph U+E59A.</summary>
    public IconDescriptor BookmarkRemove => Create(0xE59A);
    /// <summary>Material glyph U+EEE8.</summary>
    public IconDescriptor BookmarkStacks => Create(0xEEE8);
    /// <summary>Material glyph U+F454.</summary>
    public IconDescriptor BookmarkStar => Create(0xF454);
    /// <summary>Material glyph U+E98B.</summary>
    public IconDescriptor Bookmarks => Create(0xE98B);
    /// <summary>Material glyph U+EF82.</summary>
    public IconDescriptor BooksMoviesAndMusic => Create(0xEF82);
    /// <summary>Material glyph U+E228.</summary>
    public IconDescriptor BorderAll => Create(0xE228);
    /// <summary>Material glyph U+E229.</summary>
    public IconDescriptor BorderBottom => Create(0xE229);
    /// <summary>Material glyph U+E22A.</summary>
    public IconDescriptor BorderClear => Create(0xE22A);
    /// <summary>Material glyph U+E22B.</summary>
    public IconDescriptor BorderColor => Create(0xE22B);
    /// <summary>Material glyph U+E22C.</summary>
    public IconDescriptor BorderHorizontal => Create(0xE22C);
    /// <summary>Material glyph U+E22D.</summary>
    public IconDescriptor BorderInner => Create(0xE22D);
    /// <summary>Material glyph U+E22E.</summary>
    public IconDescriptor BorderLeft => Create(0xE22E);
    /// <summary>Material glyph U+E22F.</summary>
    public IconDescriptor BorderOuter => Create(0xE22F);
    /// <summary>Material glyph U+E230.</summary>
    public IconDescriptor BorderRight => Create(0xE230);
    /// <summary>Material glyph U+E231.</summary>
    public IconDescriptor BorderStyle => Create(0xE231);
    /// <summary>Material glyph U+E232.</summary>
    public IconDescriptor BorderTop => Create(0xE232);
    /// <summary>Material glyph U+E233.</summary>
    public IconDescriptor BorderVertical => Create(0xE233);
    /// <summary>Material glyph U+F40D.</summary>
    public IconDescriptor Borg => Create(0xF40D);
    /// <summary>Material glyph U+E730.</summary>
    public IconDescriptor BottomAppBar => Create(0xE730);
    /// <summary>Material glyph U+E72D.</summary>
    public IconDescriptor BottomDrawer => Create(0xE72D);
    /// <summary>Material glyph U+E98C.</summary>
    public IconDescriptor BottomNavigation => Create(0xE98C);
    /// <summary>Material glyph U+F72A.</summary>
    public IconDescriptor BottomPanelClose => Create(0xF72A);
    /// <summary>Material glyph U+F729.</summary>
    public IconDescriptor BottomPanelOpen => Create(0xF729);
    /// <summary>Material glyph U+F684.</summary>
    public IconDescriptor BottomRightClick => Create(0xF684);
    /// <summary>Material glyph U+E98D.</summary>
    public IconDescriptor BottomSheets => Create(0xE98D);
    /// <summary>Material glyph U+F5A4.</summary>
    public IconDescriptor Box => Create(0xF5A4);
    /// <summary>Material glyph U+F5A5.</summary>
    public IconDescriptor BoxAdd => Create(0xF5A5);
    /// <summary>Material glyph U+F5A6.</summary>
    public IconDescriptor BoxEdit => Create(0xF5A6);
    /// <summary>Material glyph U+EB67.</summary>
    public IconDescriptor Boy => Create(0xEB67);
    /// <summary>Material glyph U+E98E.</summary>
    public IconDescriptor BrandAwareness => Create(0xE98E);
    /// <summary>Material glyph U+F4F1.</summary>
    public IconDescriptor BrandFamily => Create(0xF4F1);
    /// <summary>Material glyph U+E06B.</summary>
    public IconDescriptor BrandingWatermark => Create(0xE06B);
    /// <summary>Material glyph U+EA54.</summary>
    public IconDescriptor BreakfastDining => Create(0xEA54);
    /// <summary>Material glyph U+EA08.</summary>
    public IconDescriptor BreakingNews => Create(0xEA08);
    /// <summary>Material glyph U+F0BA.</summary>
    public IconDescriptor BreakingNewsAlt1 => Create(0xF0BA);
    /// <summary>Material glyph U+F856.</summary>
    public IconDescriptor Breastfeeding => Create(0xF856);
    /// <summary>Material glyph U+F388.</summary>
    public IconDescriptor Brick => Create(0xF388);
    /// <summary>Material glyph U+F246.</summary>
    public IconDescriptor BriefcaseMeal => Create(0xF246);
    /// <summary>Material glyph U+E3FA.</summary>
    public IconDescriptor Brightness1 => Create(0xE3FA);
    /// <summary>Material glyph U+F036.</summary>
    public IconDescriptor Brightness2 => Create(0xF036);
    /// <summary>Material glyph U+E3A8.</summary>
    public IconDescriptor Brightness3 => Create(0xE3A8);
    /// <summary>Material glyph U+E3A9.</summary>
    public IconDescriptor Brightness4 => Create(0xE3A9);
    /// <summary>Material glyph U+E3AA.</summary>
    public IconDescriptor Brightness5 => Create(0xE3AA);
    /// <summary>Material glyph U+E3AB.</summary>
    public IconDescriptor Brightness6 => Create(0xE3AB);
    /// <summary>Material glyph U+E3AC.</summary>
    public IconDescriptor Brightness7 => Create(0xE3AC);
    /// <summary>Material glyph U+F5CF.</summary>
    public IconDescriptor BrightnessAlert => Create(0xF5CF);
    /// <summary>Material glyph U+E1AB.</summary>
    public IconDescriptor BrightnessAuto => Create(0xE1AB);
    /// <summary>Material glyph U+F7E8.</summary>
    public IconDescriptor BrightnessEmpty => Create(0xF7E8);
    /// <summary>Material glyph U+E1AC.</summary>
    public IconDescriptor BrightnessHigh => Create(0xE1AC);
    /// <summary>Material glyph U+E1AD.</summary>
    public IconDescriptor BrightnessLow => Create(0xE1AD);
    /// <summary>Material glyph U+E1AE.</summary>
    public IconDescriptor BrightnessMedium => Create(0xE1AE);
    /// <summary>Material glyph U+E016.</summary>
    public IconDescriptor BringYourOwnIp => Create(0xE016);
    /// <summary>Material glyph U+F8F8.</summary>
    public IconDescriptor BroadcastOnHome => Create(0xF8F8);
    /// <summary>Material glyph U+F8F9.</summary>
    public IconDescriptor BroadcastOnPersonal => Create(0xF8F9);
    /// <summary>Material glyph U+E3AD.</summary>
    public IconDescriptor BrokenImage => Create(0xE3AD);
    /// <summary>Material glyph U+EB13.</summary>
    public IconDescriptor Browse => Create(0xEB13);
    /// <summary>Material glyph U+F8A5.</summary>
    public IconDescriptor BrowseActivity => Create(0xF8A5);
    /// <summary>Material glyph U+EBD1.</summary>
    public IconDescriptor BrowseGallery => Create(0xEBD1);
    /// <summary>Material glyph U+EF47.</summary>
    public IconDescriptor BrowserNotSupported => Create(0xEF47);
    /// <summary>Material glyph U+E7CF.</summary>
    public IconDescriptor BrowserUpdated => Create(0xE7CF);
    /// <summary>Material glyph U+EA73.</summary>
    public IconDescriptor BrunchDining => Create(0xEA73);
    /// <summary>Material glyph U+E3AE.</summary>
    public IconDescriptor Brush => Create(0xE3AE);
    /// <summary>Material glyph U+EF83.</summary>
    public IconDescriptor Bubble => Create(0xEF83);
    /// <summary>Material glyph U+E6DD.</summary>
    public IconDescriptor BubbleChart => Create(0xE6DD);
    /// <summary>Material glyph U+F64E.</summary>
    public IconDescriptor Bubbles => Create(0xF64E);
    /// <summary>Material glyph U+EF2A.</summary>
    public IconDescriptor BucketCheck => Create(0xEF2A);
    /// <summary>Material glyph U+E868.</summary>
    public IconDescriptor BugReport => Create(0xE868);
    /// <summary>Material glyph U+F8CD.</summary>
    public IconDescriptor Build => Create(0xF8CD);
    /// <summary>Material glyph U+EF48.</summary>
    public IconDescriptor BuildCircle => Create(0xEF48);
    /// <summary>Material glyph U+FFEC7.</summary>
    public IconDescriptor BulletChart => Create(0xFFEC7);
    /// <summary>Material glyph U+E591.</summary>
    public IconDescriptor Bungalow => Create(0xE591);
    /// <summary>Material glyph U+E43C.</summary>
    public IconDescriptor BurstMode => Create(0xE43C);
    /// <summary>Material glyph U+E98F.</summary>
    public IconDescriptor BusAlert => Create(0xE98F);
    /// <summary>Material glyph U+FFFA2.</summary>
    public IconDescriptor BusMapPin => Create(0xFFFA2);
    /// <summary>Material glyph U+F36B.</summary>
    public IconDescriptor BusRailway => Create(0xF36B);
    /// <summary>Material glyph U+E7EE.</summary>
    public IconDescriptor Business => Create(0xE7EE);
    /// <summary>Material glyph U+EB3F.</summary>
    public IconDescriptor BusinessCenter => Create(0xEB3F);
    /// <summary>Material glyph U+F84C.</summary>
    public IconDescriptor BusinessChip => Create(0xF84C);
    /// <summary>Material glyph U+EF84.</summary>
    public IconDescriptor BusinessMessages => Create(0xEF84);
    /// <summary>Material glyph U+E72F.</summary>
    public IconDescriptor ButtonsAlt => Create(0xE72F);
    /// <summary>Material glyph U+E589.</summary>
    public IconDescriptor Cabin => Create(0xE589);
    /// <summary>Material glyph U+EFE6.</summary>
    public IconDescriptor Cable => Create(0xEFE6);
    /// <summary>Material glyph U+F479.</summary>
    public IconDescriptor CableCar => Create(0xF479);
    /// <summary>Material glyph U+E86A.</summary>
    public IconDescriptor Cached => Create(0xE86A);
    /// <summary>Material glyph U+F4B4.</summary>
    public IconDescriptor Cadence => Create(0xF4B4);
    /// <summary>Material glyph U+E7E9.</summary>
    public IconDescriptor Cake => Create(0xE7E9);
    /// <summary>Material glyph U+F85B.</summary>
    public IconDescriptor CakeAdd => Create(0xF85B);
    /// <summary>Material glyph U+EA5F.</summary>
    public IconDescriptor Calculate => Create(0xEA5F);
    /// <summary>Material glyph U+EF85.</summary>
    public IconDescriptor CalendarAddOn => Create(0xEF85);
    /// <summary>Material glyph U+F0BB.</summary>
    public IconDescriptor CalendarAppsScript => Create(0xF0BB);
    /// <summary>Material glyph U+F243.</summary>
    public IconDescriptor CalendarCheck => Create(0xF243);
    /// <summary>Material glyph U+F540.</summary>
    public IconDescriptor CalendarClock => Create(0xF540);
    /// <summary>Material glyph U+F242.</summary>
    public IconDescriptor CalendarLock => Create(0xF242);
    /// <summary>Material glyph U+F296.</summary>
    public IconDescriptor CalendarMeal => Create(0xF296);
    /// <summary>Material glyph U+F240.</summary>
    public IconDescriptor CalendarMeal2 => Create(0xF240);
    /// <summary>Material glyph U+EBCC.</summary>
    public IconDescriptor CalendarMonth => Create(0xEBCC);
    /// <summary>Material glyph U+E935.</summary>
    public IconDescriptor CalendarToday => Create(0xE935);
    /// <summary>Material glyph U+E936.</summary>
    public IconDescriptor CalendarViewDay => Create(0xE936);
    /// <summary>Material glyph U+EFE7.</summary>
    public IconDescriptor CalendarViewMonth => Create(0xEFE7);
    /// <summary>Material glyph U+EFE8.</summary>
    public IconDescriptor CalendarViewWeek => Create(0xEFE8);
    /// <summary>Material glyph U+F0D4.</summary>
    public IconDescriptor Call => Create(0xF0D4);
    /// <summary>Material glyph U+F0BC.</summary>
    public IconDescriptor CallEnd => Create(0xF0BC);
    /// <summary>Material glyph U+E08E.</summary>
    public IconDescriptor CallLog => Create(0xE08E);
    /// <summary>Material glyph U+E0B2.</summary>
    public IconDescriptor CallMade => Create(0xE0B2);
    /// <summary>Material glyph U+E0B3.</summary>
    public IconDescriptor CallMerge => Create(0xE0B3);
    /// <summary>Material glyph U+E0B4.</summary>
    public IconDescriptor CallMissed => Create(0xE0B4);
    /// <summary>Material glyph U+E0E4.</summary>
    public IconDescriptor CallMissedOutgoing => Create(0xE0E4);
    /// <summary>Material glyph U+F652.</summary>
    public IconDescriptor CallQuality => Create(0xF652);
    /// <summary>Material glyph U+E0B5.</summary>
    public IconDescriptor CallReceived => Create(0xE0B5);
    /// <summary>Material glyph U+E0B6.</summary>
    public IconDescriptor CallSplit => Create(0xE0B6);
    /// <summary>Material glyph U+E06C.</summary>
    public IconDescriptor CallToAction => Create(0xE06C);
    /// <summary>Material glyph U+E3AF.</summary>
    public IconDescriptor Camera => Create(0xE3AF);
    /// <summary>Material glyph U+E412.</summary>
    public IconDescriptor CameraAlt => Create(0xE412);
    /// <summary>Material glyph U+E8FC.</summary>
    public IconDescriptor CameraEnhance => Create(0xE8FC);
    /// <summary>Material glyph U+F2C9.</summary>
    public IconDescriptor CameraFront => Create(0xF2C9);
    /// <summary>Material glyph U+EFE9.</summary>
    public IconDescriptor CameraIndoor => Create(0xEFE9);
    /// <summary>Material glyph U+EFEA.</summary>
    public IconDescriptor CameraOutdoor => Create(0xEFEA);
    /// <summary>Material glyph U+F2C8.</summary>
    public IconDescriptor CameraRear => Create(0xF2C8);
    /// <summary>Material glyph U+E3B3.</summary>
    public IconDescriptor CameraRoll => Create(0xE3B3);
    /// <summary>Material glyph U+F7A6.</summary>
    public IconDescriptor CameraVideo => Create(0xF7A6);
    /// <summary>Material glyph U+EFEB.</summary>
    public IconDescriptor Cameraswitch => Create(0xEFEB);
    /// <summary>Material glyph U+EF49.</summary>
    public IconDescriptor Campaign => Create(0xEF49);
    /// <summary>Material glyph U+F8A2.</summary>
    public IconDescriptor Camping => Create(0xF8A2);
    /// <summary>Material glyph U+E888.</summary>
    public IconDescriptor Cancel => Create(0xE888);
    /// <summary>Material glyph U+E0E9.</summary>
    public IconDescriptor CancelPresentation => Create(0xE0E9);
    /// <summary>Material glyph U+EA39.</summary>
    public IconDescriptor CancelScheduleSend => Create(0xEA39);
    /// <summary>Material glyph U+F588.</summary>
    public IconDescriptor Candle => Create(0xF588);
    /// <summary>Material glyph U+EAD4.</summary>
    public IconDescriptor CandlestickChart => Create(0xEAD4);
    /// <summary>Material glyph U+F2F3.</summary>
    public IconDescriptor Cannabis => Create(0xF2F3);
    /// <summary>Material glyph U+F728.</summary>
    public IconDescriptor CaptivePortal => Create(0xF728);
    /// <summary>Material glyph U+F727.</summary>
    public IconDescriptor Capture => Create(0xF727);
    /// <summary>Material glyph U+EBF2.</summary>
    public IconDescriptor CarCrash => Create(0xEBF2);
    /// <summary>Material glyph U+F344.</summary>
    public IconDescriptor CarDefrostLeft => Create(0xF344);
    /// <summary>Material glyph U+F343.</summary>
    public IconDescriptor CarDefrostLowLeft => Create(0xF343);
    /// <summary>Material glyph U+F342.</summary>
    public IconDescriptor CarDefrostLowRight => Create(0xF342);
    /// <summary>Material glyph U+F278.</summary>
    public IconDescriptor CarDefrostMidLeft => Create(0xF278);
    /// <summary>Material glyph U+F341.</summary>
    public IconDescriptor CarDefrostMidLowLeft => Create(0xF341);
    /// <summary>Material glyph U+F277.</summary>
    public IconDescriptor CarDefrostMidLowRight => Create(0xF277);
    /// <summary>Material glyph U+F340.</summary>
    public IconDescriptor CarDefrostMidRight => Create(0xF340);
    /// <summary>Material glyph U+F33F.</summary>
    public IconDescriptor CarDefrostRight => Create(0xF33F);
    /// <summary>Material glyph U+F33E.</summary>
    public IconDescriptor CarFanLowLeft => Create(0xF33E);
    /// <summary>Material glyph U+F33D.</summary>
    public IconDescriptor CarFanLowMidLeft => Create(0xF33D);
    /// <summary>Material glyph U+F33C.</summary>
    public IconDescriptor CarFanLowRight => Create(0xF33C);
    /// <summary>Material glyph U+F33B.</summary>
    public IconDescriptor CarFanMidLeft => Create(0xF33B);
    /// <summary>Material glyph U+F33A.</summary>
    public IconDescriptor CarFanMidLowRight => Create(0xF33A);
    /// <summary>Material glyph U+F339.</summary>
    public IconDescriptor CarFanMidRight => Create(0xF339);
    /// <summary>Material glyph U+F338.</summary>
    public IconDescriptor CarFanRecirculate => Create(0xF338);
    /// <summary>Material glyph U+FFF40.</summary>
    public IconDescriptor CarFanRecirculate2 => Create(0xFFF40);
    /// <summary>Material glyph U+F337.</summary>
    public IconDescriptor CarGear => Create(0xF337);
    /// <summary>Material glyph U+F336.</summary>
    public IconDescriptor CarLock => Create(0xF336);
    /// <summary>Material glyph U+F335.</summary>
    public IconDescriptor CarMirrorHeat => Create(0xF335);
    /// <summary>Material glyph U+EA55.</summary>
    public IconDescriptor CarRental => Create(0xEA55);
    /// <summary>Material glyph U+EA56.</summary>
    public IconDescriptor CarRepair => Create(0xEA56);
    /// <summary>Material glyph U+FFEBE.</summary>
    public IconDescriptor CarSeatOff => Create(0xFFEBE);
    /// <summary>Material glyph U+F4E3.</summary>
    public IconDescriptor CarTag => Create(0xF4E3);
    /// <summary>Material glyph U+E8F6.</summary>
    public IconDescriptor CardGiftcard => Create(0xE8F6);
    /// <summary>Material glyph U+E8F7.</summary>
    public IconDescriptor CardMembership => Create(0xE8F7);
    /// <summary>Material glyph U+E8F8.</summary>
    public IconDescriptor CardTravel => Create(0xE8F8);
    /// <summary>Material glyph U+F4B9.</summary>
    public IconDescriptor CardioLoad => Create(0xF4B9);
    /// <summary>Material glyph U+E09C.</summary>
    public IconDescriptor Cardiology => Create(0xE09C);
    /// <summary>Material glyph U+E991.</summary>
    public IconDescriptor Cards => Create(0xE991);
    /// <summary>Material glyph U+F38F.</summary>
    public IconDescriptor CardsStack => Create(0xF38F);
    /// <summary>Material glyph U+F375.</summary>
    public IconDescriptor CardsStar => Create(0xF375);
    /// <summary>Material glyph U+F1F8.</summary>
    public IconDescriptor Carpenter => Create(0xF1F8);
    /// <summary>Material glyph U+EB08.</summary>
    public IconDescriptor CarryOnBag => Create(0xEB08);
    /// <summary>Material glyph U+EB0B.</summary>
    public IconDescriptor CarryOnBagChecked => Create(0xEB0B);
    /// <summary>Material glyph U+EB0A.</summary>
    public IconDescriptor CarryOnBagInactive => Create(0xEB0A);
    /// <summary>Material glyph U+EB09.</summary>
    public IconDescriptor CarryOnBagQuestion => Create(0xEB09);
    /// <summary>Material glyph U+E992.</summary>
    public IconDescriptor Cases => Create(0xE992);
    /// <summary>Material glyph U+EB40.</summary>
    public IconDescriptor Casino => Create(0xEB40);
    /// <summary>Material glyph U+E307.</summary>
    public IconDescriptor Cast => Create(0xE307);
    /// <summary>Material glyph U+E308.</summary>
    public IconDescriptor CastConnected => Create(0xE308);
    /// <summary>Material glyph U+EFEC.</summary>
    public IconDescriptor CastForEducation => Create(0xEFEC);
    /// <summary>Material glyph U+F5F0.</summary>
    public IconDescriptor CastPause => Create(0xF5F0);
    /// <summary>Material glyph U+F5EF.</summary>
    public IconDescriptor CastWarning => Create(0xF5EF);
    /// <summary>Material glyph U+EAB1.</summary>
    public IconDescriptor Castle => Create(0xEAB1);
    /// <summary>Material glyph U+E72C.</summary>
    public IconDescriptor Category => Create(0xE72C);
    /// <summary>Material glyph U+F437.</summary>
    public IconDescriptor CategorySearch => Create(0xF437);
    /// <summary>Material glyph U+EA65.</summary>
    public IconDescriptor Celebration => Create(0xEA65);
    /// <summary>Material glyph U+F82E.</summary>
    public IconDescriptor CellMerge => Create(0xF82E);
    /// <summary>Material glyph U+EBBA.</summary>
    public IconDescriptor CellTower => Create(0xEBBA);
    /// <summary>Material glyph U+E0EC.</summary>
    public IconDescriptor CellWifi => Create(0xE0EC);
    /// <summary>Material glyph U+E3B4.</summary>
    public IconDescriptor CenterFocusStrong => Create(0xE3B4);
    /// <summary>Material glyph U+E3B5.</summary>
    public IconDescriptor CenterFocusWeak => Create(0xE3B5);
    /// <summary>Material glyph U+EFED.</summary>
    public IconDescriptor Chair => Create(0xEFED);
    /// <summary>Material glyph U+EFEE.</summary>
    public IconDescriptor ChairAlt => Create(0xEFEE);
    /// <summary>Material glyph U+F29F.</summary>
    public IconDescriptor ChairCounter => Create(0xF29F);
    /// <summary>Material glyph U+F29E.</summary>
    public IconDescriptor ChairFireplace => Create(0xF29E);
    /// <summary>Material glyph U+F29D.</summary>
    public IconDescriptor ChairUmbrella => Create(0xF29D);
    /// <summary>Material glyph U+E585.</summary>
    public IconDescriptor Chalet => Create(0xE585);
    /// <summary>Material glyph U+E2E7.</summary>
    public IconDescriptor ChangeCircle => Create(0xE2E7);
    /// <summary>Material glyph U+E86B.</summary>
    public IconDescriptor ChangeHistory => Create(0xE86B);
    /// <summary>Material glyph U+E2AE.</summary>
    public IconDescriptor Charger => Create(0xE2AE);
    /// <summary>Material glyph U+F2E3.</summary>
    public IconDescriptor ChargingStation => Create(0xF2E3);
    /// <summary>Material glyph U+E473.</summary>
    public IconDescriptor ChartData => Create(0xE473);
    /// <summary>Material glyph U+E0C9.</summary>
    public IconDescriptor Chat => Create(0xE0C9);
    /// <summary>Material glyph U+F0F3.</summary>
    public IconDescriptor ChatAddOn => Create(0xF0F3);
    /// <summary>Material glyph U+F0BD.</summary>
    public IconDescriptor ChatAppsScript => Create(0xF0BD);
    /// <summary>Material glyph U+E0CB.</summary>
    public IconDescriptor ChatBubble => Create(0xE0CB);
    /// <summary>Material glyph U+FFFBB.</summary>
    public IconDescriptor ChatBubbleOff => Create(0xFFFBB);
    /// <summary>Material glyph U+EEED.</summary>
    public IconDescriptor ChatDashed => Create(0xEEED);
    /// <summary>Material glyph U+FFEAC.</summary>
    public IconDescriptor ChatDisplay => Create(0xFFEAC);
    /// <summary>Material glyph U+F7AC.</summary>
    public IconDescriptor ChatError => Create(0xF7AC);
    /// <summary>Material glyph U+F52B.</summary>
    public IconDescriptor ChatInfo => Create(0xF52B);
    /// <summary>Material glyph U+F6BD.</summary>
    public IconDescriptor ChatPasteGo => Create(0xF6BD);
    /// <summary>Material glyph U+F3CB.</summary>
    public IconDescriptor ChatPasteGo2 => Create(0xF3CB);
    /// <summary>Material glyph U+E668.</summary>
    public IconDescriptor Check => Create(0xE668);
    /// <summary>Material glyph U+FFF85.</summary>
    public IconDescriptor CheckAlert => Create(0xFFF85);
    /// <summary>Material glyph U+E9DE.</summary>
    public IconDescriptor CheckBox => Create(0xE9DE);
    /// <summary>Material glyph U+E835.</summary>
    public IconDescriptor CheckBoxOutlineBlank => Create(0xE835);
    /// <summary>Material glyph U+F0BE.</summary>
    public IconDescriptor CheckCircle => Create(0xF0BE);
    /// <summary>Material glyph U+F27E.</summary>
    public IconDescriptor CheckCircleUnread => Create(0xF27E);
    /// <summary>Material glyph U+F6F6.</summary>
    public IconDescriptor CheckInOut => Create(0xF6F6);
    /// <summary>Material glyph U+F88A.</summary>
    public IconDescriptor CheckIndeterminateSmall => Create(0xF88A);
    /// <summary>Material glyph U+F88B.</summary>
    public IconDescriptor CheckSmall => Create(0xF88B);
    /// <summary>Material glyph U+E70D.</summary>
    public IconDescriptor Checkbook => Create(0xE70D);
    /// <summary>Material glyph U+EB0C.</summary>
    public IconDescriptor CheckedBag => Create(0xEB0C);
    /// <summary>Material glyph U+EB0D.</summary>
    public IconDescriptor CheckedBagQuestion => Create(0xEB0D);
    /// <summary>Material glyph U+E6B1.</summary>
    public IconDescriptor Checklist => Create(0xE6B1);
    /// <summary>Material glyph U+E6B3.</summary>
    public IconDescriptor ChecklistRtl => Create(0xE6B3);
    /// <summary>Material glyph U+F19E.</summary>
    public IconDescriptor Checkroom => Create(0xF19E);
    /// <summary>Material glyph U+F6A8.</summary>
    public IconDescriptor Cheer => Create(0xF6A8);
    /// <summary>Material glyph U+F357.</summary>
    public IconDescriptor ChefHat => Create(0xF357);
    /// <summary>Material glyph U+F5E7.</summary>
    public IconDescriptor Chess => Create(0xF5E7);
    /// <summary>Material glyph U+F261.</summary>
    public IconDescriptor ChessBishop => Create(0xF261);
    /// <summary>Material glyph U+F262.</summary>
    public IconDescriptor ChessBishop2 => Create(0xF262);
    /// <summary>Material glyph U+F25F.</summary>
    public IconDescriptor ChessKing => Create(0xF25F);
    /// <summary>Material glyph U+F260.</summary>
    public IconDescriptor ChessKing2 => Create(0xF260);
    /// <summary>Material glyph U+F25E.</summary>
    public IconDescriptor ChessKnight => Create(0xF25E);
    /// <summary>Material glyph U+F3B6.</summary>
    public IconDescriptor ChessPawn => Create(0xF3B6);
    /// <summary>Material glyph U+F25D.</summary>
    public IconDescriptor ChessPawn2 => Create(0xF25D);
    /// <summary>Material glyph U+F25C.</summary>
    public IconDescriptor ChessQueen => Create(0xF25C);
    /// <summary>Material glyph U+F25B.</summary>
    public IconDescriptor ChessRook => Create(0xF25B);
    /// <summary>Material glyph U+F46B.</summary>
    public IconDescriptor ChevronBackward => Create(0xF46B);
    /// <summary>Material glyph U+F46A.</summary>
    public IconDescriptor ChevronForward => Create(0xF46A);
    /// <summary>Material glyph U+E5CB.</summary>
    public IconDescriptor ChevronLeft => Create(0xE5CB);
    /// <summary>Material glyph U+EEC3.</summary>
    public IconDescriptor ChevronLineUp => Create(0xEEC3);
    /// <summary>Material glyph U+E5CC.</summary>
    public IconDescriptor ChevronRight => Create(0xE5CC);
    /// <summary>Material glyph U+EB41.</summary>
    public IconDescriptor ChildCare => Create(0xEB41);
    /// <summary>Material glyph U+EF80.</summary>
    public IconDescriptor ChildFriendly => Create(0xEF80);
    /// <summary>Material glyph U+EF30.</summary>
    public IconDescriptor ChildHat => Create(0xEF30);
    /// <summary>Material glyph U+F821.</summary>
    public IconDescriptor ChipExtraction => Create(0xF821);
    /// <summary>Material glyph U+E993.</summary>
    public IconDescriptor Chips => Create(0xE993);
    /// <summary>Material glyph U+E86D.</summary>
    public IconDescriptor ChromeReaderMode => Create(0xE86D);
    /// <summary>Material glyph U+F17B.</summary>
    public IconDescriptor Chromecast2 => Create(0xF17B);
    /// <summary>Material glyph U+E83C.</summary>
    public IconDescriptor ChromecastDevice => Create(0xE83C);
    /// <summary>Material glyph U+EBB2.</summary>
    public IconDescriptor Chronic => Create(0xEBB2);
    /// <summary>Material glyph U+EAAE.</summary>
    public IconDescriptor Church => Create(0xEAAE);
    /// <summary>Material glyph U+F853.</summary>
    public IconDescriptor CinematicBlur => Create(0xF853);
    /// <summary>Material glyph U+EF4A.</summary>
    public IconDescriptor Circle => Create(0xEF4A);
    /// <summary>Material glyph U+EEE1.</summary>
    public IconDescriptor CircleCircle => Create(0xEEE1);
    /// <summary>Material glyph U+E994.</summary>
    public IconDescriptor CircleNotifications => Create(0xE994);
    /// <summary>Material glyph U+E7EA.</summary>
    public IconDescriptor Circles => Create(0xE7EA);
    /// <summary>Material glyph U+E7EC.</summary>
    public IconDescriptor CirclesExt => Create(0xE7EC);
    /// <summary>Material glyph U+F0BF.</summary>
    public IconDescriptor Clarify => Create(0xF0BF);
    /// <summary>Material glyph U+F21F.</summary>
    public IconDescriptor CleanHands => Create(0xF21F);
    /// <summary>Material glyph U+E995.</summary>
    public IconDescriptor Cleaning => Create(0xE995);
    /// <summary>Material glyph U+F8B4.</summary>
    public IconDescriptor CleaningBucket => Create(0xF8B4);
    /// <summary>Material glyph U+F0FF.</summary>
    public IconDescriptor CleaningServices => Create(0xF0FF);
    /// <summary>Material glyph U+E5CD.</summary>
    public IconDescriptor Clear => Create(0xE5CD);
    /// <summary>Material glyph U+E0B8.</summary>
    public IconDescriptor ClearAll => Create(0xE0B8);
    /// <summary>Material glyph U+F157.</summary>
    public IconDescriptor ClearDay => Create(0xF157);
    /// <summary>Material glyph U+F8B5.</summary>
    public IconDescriptor ClimateMiniSplit => Create(0xF8B5);
    /// <summary>Material glyph U+E09E.</summary>
    public IconDescriptor ClinicalNotes => Create(0xE09E);
    /// <summary>Material glyph U+F382.</summary>
    public IconDescriptor ClockArrowDown => Create(0xF382);
    /// <summary>Material glyph U+F381.</summary>
    public IconDescriptor ClockArrowUp => Create(0xF381);
    /// <summary>Material glyph U+F726.</summary>
    public IconDescriptor ClockLoader10 => Create(0xF726);
    /// <summary>Material glyph U+F725.</summary>
    public IconDescriptor ClockLoader20 => Create(0xF725);
    /// <summary>Material glyph U+F724.</summary>
    public IconDescriptor ClockLoader40 => Create(0xF724);
    /// <summary>Material glyph U+F723.</summary>
    public IconDescriptor ClockLoader60 => Create(0xF723);
    /// <summary>Material glyph U+F722.</summary>
    public IconDescriptor ClockLoader80 => Create(0xF722);
    /// <summary>Material glyph U+F721.</summary>
    public IconDescriptor ClockLoader90 => Create(0xF721);
    /// <summary>Material glyph U+F1CF.</summary>
    public IconDescriptor CloseFullscreen => Create(0xF1CF);
    /// <summary>Material glyph U+F508.</summary>
    public IconDescriptor CloseSmall => Create(0xF508);
    /// <summary>Material glyph U+E996.</summary>
    public IconDescriptor ClosedCaption => Create(0xE996);
    /// <summary>Material glyph U+F4AE.</summary>
    public IconDescriptor ClosedCaptionAdd => Create(0xF4AE);
    /// <summary>Material glyph U+F1DC.</summary>
    public IconDescriptor ClosedCaptionDisabled => Create(0xF1DC);
    /// <summary>Material glyph U+FFEAB.</summary>
    public IconDescriptor ClosedCaptionDisplay => Create(0xFFEAB);
    /// <summary>Material glyph U+F15C.</summary>
    public IconDescriptor Cloud => Create(0xF15C);
    /// <summary>Material glyph U+F3CC.</summary>
    public IconDescriptor CloudAlert => Create(0xF3CC);
    /// <summary>Material glyph U+E2BE.</summary>
    public IconDescriptor CloudCircle => Create(0xE2BE);
    /// <summary>Material glyph U+E2BF.</summary>
    public IconDescriptor CloudDone => Create(0xE2BF);
    /// <summary>Material glyph U+E2C0.</summary>
    public IconDescriptor CloudDownload => Create(0xE2C0);
    /// <summary>Material glyph U+F386.</summary>
    public IconDescriptor CloudLock => Create(0xF386);
    /// <summary>Material glyph U+E2C1.</summary>
    public IconDescriptor CloudOff => Create(0xE2C1);
    /// <summary>Material glyph U+EB5A.</summary>
    public IconDescriptor CloudSync => Create(0xEB5A);
    /// <summary>Material glyph U+E2C3.</summary>
    public IconDescriptor CloudUpload => Create(0xE2C3);
    /// <summary>Material glyph U+E810.</summary>
    public IconDescriptor CloudySnowing => Create(0xE810);
    /// <summary>Material glyph U+E7B0.</summary>
    public IconDescriptor Co2 => Create(0xE7B0);
    /// <summary>Material glyph U+EAF0.</summary>
    public IconDescriptor CoPresent => Create(0xEAF0);
    /// <summary>Material glyph U+E86F.</summary>
    public IconDescriptor Code => Create(0xE86F);
    /// <summary>Material glyph U+F84D.</summary>
    public IconDescriptor CodeBlocks => Create(0xF84D);
    /// <summary>Material glyph U+E4F3.</summary>
    public IconDescriptor CodeOff => Create(0xE4F3);
    /// <summary>Material glyph U+FFF8B.</summary>
    public IconDescriptor CodeXml => Create(0xFFF8B);
    /// <summary>Material glyph U+EFEF.</summary>
    public IconDescriptor Coffee => Create(0xEFEF);
    /// <summary>Material glyph U+EFF0.</summary>
    public IconDescriptor CoffeeMaker => Create(0xEFF0);
    /// <summary>Material glyph U+E09F.</summary>
    public IconDescriptor Cognition => Create(0xE09F);
    /// <summary>Material glyph U+F3B5.</summary>
    public IconDescriptor Cognition2 => Create(0xF3B5);
    /// <summary>Material glyph U+E944.</summary>
    public IconDescriptor CollapseAll => Create(0xE944);
    /// <summary>Material glyph U+F507.</summary>
    public IconDescriptor CollapseContent => Create(0xF507);
    /// <summary>Material glyph U+E3D3.</summary>
    public IconDescriptor Collections => Create(0xE3D3);
    /// <summary>Material glyph U+E431.</summary>
    public IconDescriptor CollectionsBookmark => Create(0xE431);
    /// <summary>Material glyph U+E40A.</summary>
    public IconDescriptor ColorLens => Create(0xE40A);
    /// <summary>Material glyph U+E3B8.</summary>
    public IconDescriptor Colorize => Create(0xE3B8);
    /// <summary>Material glyph U+E997.</summary>
    public IconDescriptor Colors => Create(0xE997);
    /// <summary>Material glyph U+F420.</summary>
    public IconDescriptor CombineColumns => Create(0xF420);
    /// <summary>Material glyph U+F4D6.</summary>
    public IconDescriptor ComedyMask => Create(0xF4D6);
    /// <summary>Material glyph U+F5DD.</summary>
    public IconDescriptor ComicBubble => Create(0xF5DD);
    /// <summary>Material glyph U+E24C.</summary>
    public IconDescriptor Comment => Create(0xE24C);
    /// <summary>Material glyph U+EA4E.</summary>
    public IconDescriptor CommentBank => Create(0xEA4E);
    /// <summary>Material glyph U+E7A2.</summary>
    public IconDescriptor CommentsDisabled => Create(0xE7A2);
    /// <summary>Material glyph U+EAF5.</summary>
    public IconDescriptor Commit => Create(0xEAF5);
    /// <summary>Material glyph U+E27C.</summary>
    public IconDescriptor Communication => Create(0xE27C);
    /// <summary>Material glyph U+EB16.</summary>
    public IconDescriptor Communities => Create(0xEB16);
    /// <summary>Material glyph U+E940.</summary>
    public IconDescriptor Commute => Create(0xE940);
    /// <summary>Material glyph U+E3B9.</summary>
    public IconDescriptor Compare => Create(0xE3B9);
    /// <summary>Material glyph U+E915.</summary>
    public IconDescriptor CompareArrows => Create(0xE915);
    /// <summary>Material glyph U+E57C.</summary>
    public IconDescriptor CompassCalibration => Create(0xE57C);
    /// <summary>Material glyph U+F1E7.</summary>
    public IconDescriptor ComponentExchange => Create(0xF1E7);
    /// <summary>Material glyph U+E761.</summary>
    public IconDescriptor Compost => Create(0xE761);
    /// <summary>Material glyph U+E94D.</summary>
    public IconDescriptor Compress => Create(0xE94D);
    /// <summary>Material glyph U+E31E.</summary>
    public IconDescriptor Computer => Create(0xE31E);
    /// <summary>Material glyph U+F2F7.</summary>
    public IconDescriptor ComputerArrowUp => Create(0xF2F7);
    /// <summary>Material glyph U+F2F6.</summary>
    public IconDescriptor ComputerCancel => Create(0xF2F6);
    /// <summary>Material glyph U+EEB4.</summary>
    public IconDescriptor ComputerSound => Create(0xEEB4);
    /// <summary>Material glyph U+F561.</summary>
    public IconDescriptor Concierge => Create(0xF561);
    /// <summary>Material glyph U+E0A0.</summary>
    public IconDescriptor Conditions => Create(0xE0A0);
    /// <summary>Material glyph U+E638.</summary>
    public IconDescriptor ConfirmationNumber => Create(0xE638);
    /// <summary>Material glyph U+E0A1.</summary>
    public IconDescriptor Congenital => Create(0xE0A1);
    /// <summary>Material glyph U+F223.</summary>
    public IconDescriptor ConnectWithoutContact => Create(0xF223);
    /// <summary>Material glyph U+E998.</summary>
    public IconDescriptor ConnectedTv => Create(0xE998);
    /// <summary>Material glyph U+E7C9.</summary>
    public IconDescriptor ConnectingAirports => Create(0xE7C9);
    /// <summary>Material glyph U+EA3C.</summary>
    public IconDescriptor Construction => Create(0xEA3C);
    /// <summary>Material glyph U+F8D1.</summary>
    public IconDescriptor ContactEmergency => Create(0xF8D1);
    /// <summary>Material glyph U+E0D0.</summary>
    public IconDescriptor ContactMail => Create(0xE0D0);
    /// <summary>Material glyph U+F22E.</summary>
    public IconDescriptor ContactPage => Create(0xF22E);
    /// <summary>Material glyph U+F0C0.</summary>
    public IconDescriptor ContactPhone => Create(0xF0C0);
    /// <summary>Material glyph U+E94C.</summary>
    public IconDescriptor ContactSupport => Create(0xE94C);
    /// <summary>Material glyph U+EA71.</summary>
    public IconDescriptor Contactless => Create(0xEA71);
    /// <summary>Material glyph U+F858.</summary>
    public IconDescriptor ContactlessOff => Create(0xF858);
    /// <summary>Material glyph U+E0BA.</summary>
    public IconDescriptor Contacts => Create(0xE0BA);
    /// <summary>Material glyph U+E999.</summary>
    public IconDescriptor ContactsProduct => Create(0xE999);
    /// <summary>Material glyph U+E14D.</summary>
    public IconDescriptor ContentCopy => Create(0xE14D);
    /// <summary>Material glyph U+E14E.</summary>
    public IconDescriptor ContentCut => Create(0xE14E);
    /// <summary>Material glyph U+E14F.</summary>
    public IconDescriptor ContentPaste => Create(0xE14F);
    /// <summary>Material glyph U+EA8E.</summary>
    public IconDescriptor ContentPasteGo => Create(0xEA8E);
    /// <summary>Material glyph U+E4F8.</summary>
    public IconDescriptor ContentPasteOff => Create(0xE4F8);
    /// <summary>Material glyph U+EA9B.</summary>
    public IconDescriptor ContentPasteSearch => Create(0xEA9B);
    /// <summary>Material glyph U+F486.</summary>
    public IconDescriptor ContextualToken => Create(0xF486);
    /// <summary>Material glyph U+F485.</summary>
    public IconDescriptor ContextualTokenAdd => Create(0xF485);
    /// <summary>Material glyph U+F5A0.</summary>
    public IconDescriptor Contract => Create(0xF5A0);
    /// <summary>Material glyph U+F5A2.</summary>
    public IconDescriptor ContractDelete => Create(0xF5A2);
    /// <summary>Material glyph U+F5A1.</summary>
    public IconDescriptor ContractEdit => Create(0xF5A1);
    /// <summary>Material glyph U+EB37.</summary>
    public IconDescriptor Contrast => Create(0xEB37);
    /// <summary>Material glyph U+F49F.</summary>
    public IconDescriptor ContrastCircle => Create(0xF49F);
    /// <summary>Material glyph U+EC72.</summary>
    public IconDescriptor ContrastRtlOff => Create(0xEC72);
    /// <summary>Material glyph U+F4A0.</summary>
    public IconDescriptor ContrastSquare => Create(0xF4A0);
    /// <summary>Material glyph U+E074.</summary>
    public IconDescriptor ControlCamera => Create(0xE074);
    /// <summary>Material glyph U+E3BB.</summary>
    public IconDescriptor ControlPointDuplicate => Create(0xE3BB);
    /// <summary>Material glyph U+E83D.</summary>
    public IconDescriptor ControllerGen => Create(0xE83D);
    /// <summary>Material glyph U+EF2F.</summary>
    public IconDescriptor Conversation => Create(0xEF2F);
    /// <summary>Material glyph U+F0C1.</summary>
    public IconDescriptor ConversionPath => Create(0xF0C1);
    /// <summary>Material glyph U+F7B4.</summary>
    public IconDescriptor ConversionPathOff => Create(0xF7B4);
    /// <summary>Material glyph U+F41F.</summary>
    public IconDescriptor ConvertToText => Create(0xF41F);
    /// <summary>Material glyph U+F867.</summary>
    public IconDescriptor ConveyorBelt => Create(0xF867);
    /// <summary>Material glyph U+EAAC.</summary>
    public IconDescriptor Cookie => Create(0xEAAC);
    /// <summary>Material glyph U+F79A.</summary>
    public IconDescriptor CookieOff => Create(0xF79A);
    /// <summary>Material glyph U+E2B6.</summary>
    public IconDescriptor Cooking => Create(0xE2B6);
    /// <summary>Material glyph U+E276.</summary>
    public IconDescriptor CoolToDry => Create(0xE276);
    /// <summary>Material glyph U+E2EC.</summary>
    public IconDescriptor CopyAll => Create(0xE2EC);
    /// <summary>Material glyph U+E90C.</summary>
    public IconDescriptor Copyright => Create(0xE90C);
    /// <summary>Material glyph U+F221.</summary>
    public IconDescriptor Coronavirus => Create(0xF221);
    /// <summary>Material glyph U+F1D0.</summary>
    public IconDescriptor CorporateFare => Create(0xF1D0);
    /// <summary>Material glyph U+E587.</summary>
    public IconDescriptor Cottage => Create(0xE587);
    /// <summary>Material glyph U+F785.</summary>
    public IconDescriptor Counter0 => Create(0xF785);
    /// <summary>Material glyph U+F784.</summary>
    public IconDescriptor Counter1 => Create(0xF784);
    /// <summary>Material glyph U+F783.</summary>
    public IconDescriptor Counter2 => Create(0xF783);
    /// <summary>Material glyph U+F782.</summary>
    public IconDescriptor Counter3 => Create(0xF782);
    /// <summary>Material glyph U+F781.</summary>
    public IconDescriptor Counter4 => Create(0xF781);
    /// <summary>Material glyph U+F780.</summary>
    public IconDescriptor Counter5 => Create(0xF780);
    /// <summary>Material glyph U+F77F.</summary>
    public IconDescriptor Counter6 => Create(0xF77F);
    /// <summary>Material glyph U+F77E.</summary>
    public IconDescriptor Counter7 => Create(0xF77E);
    /// <summary>Material glyph U+F77D.</summary>
    public IconDescriptor Counter8 => Create(0xF77D);
    /// <summary>Material glyph U+F77C.</summary>
    public IconDescriptor Counter9 => Create(0xF77C);
    /// <summary>Material glyph U+F1F7.</summary>
    public IconDescriptor Countertops => Create(0xF1F7);
    /// <summary>Material glyph U+F097.</summary>
    public IconDescriptor _Create => Create(0xF097);
    /// <summary>Material glyph U+E2CC.</summary>
    public IconDescriptor CreateNewFolder => Create(0xE2CC);
    /// <summary>Material glyph U+E8A1.</summary>
    public IconDescriptor CreditCard => Create(0xE8A1);
    /// <summary>Material glyph U+F438.</summary>
    public IconDescriptor CreditCardClock => Create(0xF438);
    /// <summary>Material glyph U+F52D.</summary>
    public IconDescriptor CreditCardGear => Create(0xF52D);
    /// <summary>Material glyph U+F52C.</summary>
    public IconDescriptor CreditCardHeart => Create(0xF52C);
    /// <summary>Material glyph U+E4F4.</summary>
    public IconDescriptor CreditCardOff => Create(0xE4F4);
    /// <summary>Material glyph U+EFF1.</summary>
    public IconDescriptor CreditScore => Create(0xEFF1);
    /// <summary>Material glyph U+E588.</summary>
    public IconDescriptor Crib => Create(0xE588);
    /// <summary>Material glyph U+EBE9.</summary>
    public IconDescriptor CrisisAlert => Create(0xEBE9);
    /// <summary>Material glyph U+E3BE.</summary>
    public IconDescriptor Crop => Create(0xE3BE);
    /// <summary>Material glyph U+E3BC.</summary>
    public IconDescriptor Crop169 => Create(0xE3BC);
    /// <summary>Material glyph U+FFF0A.</summary>
    public IconDescriptor Crop219 => Create(0xFFF0A);
    /// <summary>Material glyph U+FFF0B.</summary>
    public IconDescriptor Crop23 => Create(0xFFF0B);
    /// <summary>Material glyph U+E3BD.</summary>
    public IconDescriptor Crop32 => Create(0xE3BD);
    /// <summary>Material glyph U+E3BF.</summary>
    public IconDescriptor Crop54 => Create(0xE3BF);
    /// <summary>Material glyph U+E3C0.</summary>
    public IconDescriptor Crop75 => Create(0xE3C0);
    /// <summary>Material glyph U+F549.</summary>
    public IconDescriptor Crop916 => Create(0xF549);
    /// <summary>Material glyph U+E3C6.</summary>
    public IconDescriptor CropDin => Create(0xE3C6);
    /// <summary>Material glyph U+E3C2.</summary>
    public IconDescriptor CropFree => Create(0xE3C2);
    /// <summary>Material glyph U+E3C3.</summary>
    public IconDescriptor CropLandscape => Create(0xE3C3);
    /// <summary>Material glyph U+E3F4.</summary>
    public IconDescriptor CropOriginal => Create(0xE3F4);
    /// <summary>Material glyph U+E3C5.</summary>
    public IconDescriptor CropPortrait => Create(0xE3C5);
    /// <summary>Material glyph U+E437.</summary>
    public IconDescriptor CropRotate => Create(0xE437);
    /// <summary>Material glyph U+F5E5.</summary>
    public IconDescriptor Crossword => Create(0xF5E5);
    /// <summary>Material glyph U+EB18.</summary>
    public IconDescriptor Crowdsource => Create(0xEB18);
    /// <summary>Material glyph U+ECB3.</summary>
    public IconDescriptor Crown => Create(0xECB3);
    /// <summary>Material glyph U+E799.</summary>
    public IconDescriptor CrueltyFree => Create(0xE799);
    /// <summary>Material glyph U+EB93.</summary>
    public IconDescriptor Css => Create(0xEB93);
    /// <summary>Material glyph U+E6CF.</summary>
    public IconDescriptor Csv => Create(0xE6CF);
    /// <summary>Material glyph U+EBC5.</summary>
    public IconDescriptor CurrencyBitcoin => Create(0xEBC5);
    /// <summary>Material glyph U+EB70.</summary>
    public IconDescriptor CurrencyExchange => Create(0xEB70);
    /// <summary>Material glyph U+EAFA.</summary>
    public IconDescriptor CurrencyFranc => Create(0xEAFA);
    /// <summary>Material glyph U+EAEF.</summary>
    public IconDescriptor CurrencyLira => Create(0xEAEF);
    /// <summary>Material glyph U+EAF1.</summary>
    public IconDescriptor CurrencyPound => Create(0xEAF1);
    /// <summary>Material glyph U+EAEC.</summary>
    public IconDescriptor CurrencyRuble => Create(0xEAEC);
    /// <summary>Material glyph U+EAF7.</summary>
    public IconDescriptor CurrencyRupee => Create(0xEAF7);
    /// <summary>Material glyph U+F460.</summary>
    public IconDescriptor CurrencyRupeeCircle => Create(0xF460);
    /// <summary>Material glyph U+EAFB.</summary>
    public IconDescriptor CurrencyYen => Create(0xEAFB);
    /// <summary>Material glyph U+EAF9.</summary>
    public IconDescriptor CurrencyYuan => Create(0xEAF9);
    /// <summary>Material glyph U+EC1E.</summary>
    public IconDescriptor Curtains => Create(0xEC1E);
    /// <summary>Material glyph U+EC1D.</summary>
    public IconDescriptor CurtainsClosed => Create(0xEC1D);
    /// <summary>Material glyph U+E732.</summary>
    public IconDescriptor CustomTypography => Create(0xE732);
    /// <summary>Material glyph U+F08B.</summary>
    public IconDescriptor Cut => Create(0xF08B);
    /// <summary>Material glyph U+F854.</summary>
    public IconDescriptor Cycle => Create(0xF854);
    /// <summary>Material glyph U+EBD5.</summary>
    public IconDescriptor Cyclone => Create(0xEBD5);
    /// <summary>Material glyph U+E99A.</summary>
    public IconDescriptor Dangerous => Create(0xE99A);
    /// <summary>Material glyph U+E51C.</summary>
    public IconDescriptor DarkMode => Create(0xE51C);
    /// <summary>Material glyph U+E871.</summary>
    public IconDescriptor Dashboard => Create(0xE871);
    /// <summary>Material glyph U+F3EA.</summary>
    public IconDescriptor Dashboard2 => Create(0xF3EA);
    /// <summary>Material glyph U+FFEE9.</summary>
    public IconDescriptor Dashboard2Add => Create(0xFFEE9);
    /// <summary>Material glyph U+FFFD7.</summary>
    public IconDescriptor Dashboard2Edit => Create(0xFFFD7);
    /// <summary>Material glyph U+FFFD6.</summary>
    public IconDescriptor Dashboard2Gear => Create(0xFFFD6);
    /// <summary>Material glyph U+E99B.</summary>
    public IconDescriptor DashboardCustomize => Create(0xE99B);
    /// <summary>Material glyph U+F7F6.</summary>
    public IconDescriptor DataAlert => Create(0xF7F6);
    /// <summary>Material glyph U+EAD1.</summary>
    public IconDescriptor DataArray => Create(0xEAD1);
    /// <summary>Material glyph U+F7F2.</summary>
    public IconDescriptor DataCheck => Create(0xF7F2);
    /// <summary>Material glyph U+E76F.</summary>
    public IconDescriptor DataExploration => Create(0xE76F);
    /// <summary>Material glyph U+F7F5.</summary>
    public IconDescriptor DataInfoAlert => Create(0xF7F5);
    /// <summary>Material glyph U+E2DC.</summary>
    public IconDescriptor DataLossPrevention => Create(0xE2DC);
    /// <summary>Material glyph U+EAD3.</summary>
    public IconDescriptor DataObject => Create(0xEAD3);
    /// <summary>Material glyph U+EFF2.</summary>
    public IconDescriptor DataSaverOff => Create(0xEFF2);
    /// <summary>Material glyph U+EFF3.</summary>
    public IconDescriptor DataSaverOn => Create(0xEFF3);
    /// <summary>Material glyph U+E99C.</summary>
    public IconDescriptor DataTable => Create(0xE99C);
    /// <summary>Material glyph U+EB9F.</summary>
    public IconDescriptor DataThresholding => Create(0xEB9F);
    /// <summary>Material glyph U+F20E.</summary>
    public IconDescriptor Database => Create(0xF20E);
    /// <summary>Material glyph U+F414.</summary>
    public IconDescriptor DatabaseOff => Create(0xF414);
    /// <summary>Material glyph U+F38E.</summary>
    public IconDescriptor DatabaseSearch => Create(0xF38E);
    /// <summary>Material glyph U+F3DC.</summary>
    public IconDescriptor DatabaseUpload => Create(0xF3DC);
    /// <summary>Material glyph U+F8EE.</summary>
    public IconDescriptor Dataset => Create(0xF8EE);
    /// <summary>Material glyph U+F8EF.</summary>
    public IconDescriptor DatasetLinked => Create(0xF8EF);
    /// <summary>Material glyph U+E916.</summary>
    public IconDescriptor DateRange => Create(0xE916);
    /// <summary>Material glyph U+EB77.</summary>
    public IconDescriptor Deblur => Create(0xEB77);
    /// <summary>Material glyph U+E0A5.</summary>
    public IconDescriptor Deceased => Create(0xE0A5);
    /// <summary>Material glyph U+F82D.</summary>
    public IconDescriptor DecimalDecrease => Create(0xF82D);
    /// <summary>Material glyph U+F82C.</summary>
    public IconDescriptor DecimalIncrease => Create(0xF82C);
    /// <summary>Material glyph U+EA42.</summary>
    public IconDescriptor Deck => Create(0xEA42);
    /// <summary>Material glyph U+E3C7.</summary>
    public IconDescriptor Dehaze => Create(0xE3C7);
    /// <summary>Material glyph U+E92E.</summary>
    public IconDescriptor Delete => Create(0xE92E);
    /// <summary>Material glyph U+E92B.</summary>
    public IconDescriptor DeleteForever => Create(0xE92B);
    /// <summary>Material glyph U+F518.</summary>
    public IconDescriptor DeleteHistory => Create(0xF518);
    /// <summary>Material glyph U+E16C.</summary>
    public IconDescriptor DeleteSweep => Create(0xE16C);
    /// <summary>Material glyph U+EB28.</summary>
    public IconDescriptor DeliveryDining => Create(0xEB28);
    /// <summary>Material glyph U+F3A2.</summary>
    public IconDescriptor DeliveryTruckBolt => Create(0xF3A2);
    /// <summary>Material glyph U+F3A1.</summary>
    public IconDescriptor DeliveryTruckSpeed => Create(0xF3A1);
    /// <summary>Material glyph U+E489.</summary>
    public IconDescriptor Demography => Create(0xE489);
    /// <summary>Material glyph U+EBA9.</summary>
    public IconDescriptor DensityLarge => Create(0xEBA9);
    /// <summary>Material glyph U+EB9E.</summary>
    public IconDescriptor DensityMedium => Create(0xEB9E);
    /// <summary>Material glyph U+EBA8.</summary>
    public IconDescriptor DensitySmall => Create(0xEBA8);
    /// <summary>Material glyph U+E0A6.</summary>
    public IconDescriptor Dentistry => Create(0xE0A6);
    /// <summary>Material glyph U+E576.</summary>
    public IconDescriptor DepartureBoard => Create(0xE576);
    /// <summary>Material glyph U+F720.</summary>
    public IconDescriptor DeployedCode => Create(0xF720);
    /// <summary>Material glyph U+F51B.</summary>
    public IconDescriptor DeployedCodeAccount => Create(0xF51B);
    /// <summary>Material glyph U+F5F2.</summary>
    public IconDescriptor DeployedCodeAlert => Create(0xF5F2);
    /// <summary>Material glyph U+F5F3.</summary>
    public IconDescriptor DeployedCodeHistory => Create(0xF5F3);
    /// <summary>Material glyph U+F5F4.</summary>
    public IconDescriptor DeployedCodeUpdate => Create(0xF5F4);
    /// <summary>Material glyph U+E0A7.</summary>
    public IconDescriptor Dermatology => Create(0xE0A7);
    /// <summary>Material glyph U+E873.</summary>
    public IconDescriptor Description => Create(0xE873);
    /// <summary>Material glyph U+EBB6.</summary>
    public IconDescriptor Deselect => Create(0xEBB6);
    /// <summary>Material glyph U+F10A.</summary>
    public IconDescriptor DesignServices => Create(0xF10A);
    /// <summary>Material glyph U+F8F4.</summary>
    public IconDescriptor Desk => Create(0xF8F4);
    /// <summary>Material glyph U+F7FA.</summary>
    public IconDescriptor Deskphone => Create(0xF7FA);
    /// <summary>Material glyph U+E99D.</summary>
    public IconDescriptor DesktopAccessDisabled => Create(0xE99D);
    /// <summary>Material glyph U+F3DB.</summary>
    public IconDescriptor DesktopCloud => Create(0xF3DB);
    /// <summary>Material glyph U+F3BE.</summary>
    public IconDescriptor DesktopCloudStack => Create(0xF3BE);
    /// <summary>Material glyph U+F45E.</summary>
    public IconDescriptor DesktopLandscape => Create(0xF45E);
    /// <summary>Material glyph U+F439.</summary>
    public IconDescriptor DesktopLandscapeAdd => Create(0xF439);
    /// <summary>Material glyph U+E30B.</summary>
    public IconDescriptor DesktopMac => Create(0xE30B);
    /// <summary>Material glyph U+F45D.</summary>
    public IconDescriptor DesktopPortrait => Create(0xF45D);
    /// <summary>Material glyph U+E30C.</summary>
    public IconDescriptor DesktopWindows => Create(0xE30C);
    /// <summary>Material glyph U+F585.</summary>
    public IconDescriptor Destruction => Create(0xF585);
    /// <summary>Material glyph U+E3C8.</summary>
    public IconDescriptor Details => Create(0xE3C8);
    /// <summary>Material glyph U+E29F.</summary>
    public IconDescriptor DetectionAndZone => Create(0xE29F);
    /// <summary>Material glyph U+EEBF.</summary>
    public IconDescriptor DetectionAndZoneOff => Create(0xEEBF);
    /// <summary>Material glyph U+E282.</summary>
    public IconDescriptor Detector => Create(0xE282);
    /// <summary>Material glyph U+E1F7.</summary>
    public IconDescriptor DetectorAlarm => Create(0xE1F7);
    /// <summary>Material glyph U+E204.</summary>
    public IconDescriptor DetectorBattery => Create(0xE204);
    /// <summary>Material glyph U+E2AF.</summary>
    public IconDescriptor DetectorCo => Create(0xE2AF);
    /// <summary>Material glyph U+E223.</summary>
    public IconDescriptor DetectorOffline => Create(0xE223);
    /// <summary>Material glyph U+E285.</summary>
    public IconDescriptor DetectorSmoke => Create(0xE285);
    /// <summary>Material glyph U+E1E8.</summary>
    public IconDescriptor DetectorStatus => Create(0xE1E8);
    /// <summary>Material glyph U+E30D.</summary>
    public IconDescriptor DeveloperBoard => Create(0xE30D);
    /// <summary>Material glyph U+E4FF.</summary>
    public IconDescriptor DeveloperBoardOff => Create(0xE4FF);
    /// <summary>Material glyph U+E99E.</summary>
    public IconDescriptor DeveloperGuide => Create(0xE99E);
    /// <summary>Material glyph U+F2E2.</summary>
    public IconDescriptor DeveloperMode => Create(0xF2E2);
    /// <summary>Material glyph U+E874.</summary>
    public IconDescriptor DeveloperModeTv => Create(0xE874);
    /// <summary>Material glyph U+F2F5.</summary>
    public IconDescriptor DeviceBand => Create(0xF2F5);
    /// <summary>Material glyph U+E335.</summary>
    public IconDescriptor DeviceHub => Create(0xE335);
    /// <summary>Material glyph U+E8B3.</summary>
    public IconDescriptor DeviceReset => Create(0xE8B3);
    /// <summary>Material glyph U+FFEB8.</summary>
    public IconDescriptor DeviceSwooshStar => Create(0xFFEB8);
    /// <summary>Material glyph U+E1FF.</summary>
    public IconDescriptor DeviceThermostat => Create(0xE1FF);
    /// <summary>Material glyph U+F2E1.</summary>
    public IconDescriptor DeviceUnknown => Create(0xF2E1);
    /// <summary>Material glyph U+E326.</summary>
    public IconDescriptor Devices => Create(0xE326);
    /// <summary>Material glyph U+EBDE.</summary>
    public IconDescriptor DevicesFold => Create(0xEBDE);
    /// <summary>Material glyph U+F406.</summary>
    public IconDescriptor DevicesFold2 => Create(0xF406);
    /// <summary>Material glyph U+F7A5.</summary>
    public IconDescriptor DevicesOff => Create(0xF7A5);
    /// <summary>Material glyph U+E337.</summary>
    public IconDescriptor DevicesOther => Create(0xE337);
    /// <summary>Material glyph U+F6AB.</summary>
    public IconDescriptor DevicesWearables => Create(0xF6AB);
    /// <summary>Material glyph U+F879.</summary>
    public IconDescriptor DewPoint => Create(0xF879);
    /// <summary>Material glyph U+E0A8.</summary>
    public IconDescriptor Diagnosis => Create(0xE0A8);
    /// <summary>Material glyph U+F41E.</summary>
    public IconDescriptor DiagonalLine => Create(0xF41E);
    /// <summary>Material glyph U+E0BB.</summary>
    public IconDescriptor DialerSip => Create(0xE0BB);
    /// <summary>Material glyph U+E99F.</summary>
    public IconDescriptor Dialogs => Create(0xE99F);
    /// <summary>Material glyph U+E0BC.</summary>
    public IconDescriptor Dialpad => Create(0xE0BC);
    /// <summary>Material glyph U+EAD5.</summary>
    public IconDescriptor Diamond => Create(0xEAD5);
    /// <summary>Material glyph U+F2B2.</summary>
    public IconDescriptor DiamondShine => Create(0xF2B2);
    /// <summary>Material glyph U+F539.</summary>
    public IconDescriptor Dictionary => Create(0xF539);
    /// <summary>Material glyph U+EB7D.</summary>
    public IconDescriptor Difference => Create(0xEB7D);
    /// <summary>Material glyph U+F1DE.</summary>
    public IconDescriptor DigitalOutOfHome => Create(0xF1DE);
    /// <summary>Material glyph U+EF86.</summary>
    public IconDescriptor DigitalWellbeing => Create(0xEF86);
    /// <summary>Material glyph U+F29C.</summary>
    public IconDescriptor DineHeart => Create(0xF29C);
    /// <summary>Material glyph U+F295.</summary>
    public IconDescriptor DineIn => Create(0xF295);
    /// <summary>Material glyph U+F29B.</summary>
    public IconDescriptor DineLamp => Create(0xF29B);
    /// <summary>Material glyph U+EFF4.</summary>
    public IconDescriptor Dining => Create(0xEFF4);
    /// <summary>Material glyph U+EA57.</summary>
    public IconDescriptor DinnerDining => Create(0xEA57);
    /// <summary>Material glyph U+E52E.</summary>
    public IconDescriptor Directions => Create(0xE52E);
    /// <summary>Material glyph U+F880.</summary>
    public IconDescriptor DirectionsAlt => Create(0xF880);
    /// <summary>Material glyph U+F881.</summary>
    public IconDescriptor DirectionsAltOff => Create(0xF881);
    /// <summary>Material glyph U+E52F.</summary>
    public IconDescriptor DirectionsBike => Create(0xE52F);
    /// <summary>Material glyph U+EFF5.</summary>
    public IconDescriptor DirectionsBoat => Create(0xEFF5);
    /// <summary>Material glyph U+EFF6.</summary>
    public IconDescriptor DirectionsBus => Create(0xEFF6);
    /// <summary>Material glyph U+EFF7.</summary>
    public IconDescriptor DirectionsCar => Create(0xEFF7);
    /// <summary>Material glyph U+F10F.</summary>
    public IconDescriptor DirectionsOff => Create(0xF10F);
    /// <summary>Material glyph U+EFF8.</summary>
    public IconDescriptor DirectionsRailway => Create(0xEFF8);
    /// <summary>Material glyph U+F462.</summary>
    public IconDescriptor DirectionsRailway2 => Create(0xF462);
    /// <summary>Material glyph U+E566.</summary>
    public IconDescriptor DirectionsRun => Create(0xE566);
    /// <summary>Material glyph U+EFFA.</summary>
    public IconDescriptor DirectionsSubway => Create(0xEFFA);
    /// <summary>Material glyph U+E536.</summary>
    public IconDescriptor DirectionsWalk => Create(0xE536);
    /// <summary>Material glyph U+E394.</summary>
    public IconDescriptor DirectorySync => Create(0xE394);
    /// <summary>Material glyph U+EF4B.</summary>
    public IconDescriptor DirtyLens => Create(0xEF4B);
    /// <summary>Material glyph U+F230.</summary>
    public IconDescriptor DisabledByDefault => Create(0xF230);
    /// <summary>Material glyph U+E76E.</summary>
    public IconDescriptor DisabledVisible => Create(0xE76E);
    /// <summary>Material glyph U+E610.</summary>
    public IconDescriptor DiscFull => Create(0xE610);
    /// <summary>Material glyph U+E018.</summary>
    public IconDescriptor DiscoverTune => Create(0xE018);
    /// <summary>Material glyph U+E9A0.</summary>
    public IconDescriptor Dishwasher => Create(0xE9A0);
    /// <summary>Material glyph U+E832.</summary>
    public IconDescriptor DishwasherGen => Create(0xE832);
    /// <summary>Material glyph U+FFED2.</summary>
    public IconDescriptor DisplayAdd => Create(0xFFED2);
    /// <summary>Material glyph U+F7E7.</summary>
    public IconDescriptor DisplayExternalInput => Create(0xF7E7);
    /// <summary>Material glyph U+FFEAA.</summary>
    public IconDescriptor DisplayGroup => Create(0xFFEAA);
    /// <summary>Material glyph U+EB97.</summary>
    public IconDescriptor DisplaySettings => Create(0xEB97);
    /// <summary>Material glyph U+F6EA.</summary>
    public IconDescriptor Distance => Create(0xF6EA);
    /// <summary>Material glyph U+F8D7.</summary>
    public IconDescriptor Diversity1 => Create(0xF8D7);
    /// <summary>Material glyph U+F8D8.</summary>
    public IconDescriptor Diversity2 => Create(0xF8D8);
    /// <summary>Material glyph U+F8D9.</summary>
    public IconDescriptor Diversity3 => Create(0xF8D9);
    /// <summary>Material glyph U+F857.</summary>
    public IconDescriptor Diversity4 => Create(0xF857);
    /// <summary>Material glyph U+E875.</summary>
    public IconDescriptor Dns => Create(0xE875);
    /// <summary>Material glyph U+F08D.</summary>
    public IconDescriptor DoDisturbAlt => Create(0xF08D);
    /// <summary>Material glyph U+F08E.</summary>
    public IconDescriptor DoDisturbOff => Create(0xF08E);
    /// <summary>Material glyph U+F08F.</summary>
    public IconDescriptor DoDisturbOn => Create(0xF08F);
    /// <summary>Material glyph U+EFFB.</summary>
    public IconDescriptor DoNotDisturbOnTotalSilence => Create(0xEFFB);
    /// <summary>Material glyph U+F19F.</summary>
    public IconDescriptor DoNotStep => Create(0xF19F);
    /// <summary>Material glyph U+F1B0.</summary>
    public IconDescriptor DoNotTouch => Create(0xF1B0);
    /// <summary>Material glyph U+F2E0.</summary>
    public IconDescriptor Dock => Create(0xF2E0);
    /// <summary>Material glyph U+F7E6.</summary>
    public IconDescriptor DockToBottom => Create(0xF7E6);
    /// <summary>Material glyph U+F7E5.</summary>
    public IconDescriptor DockToLeft => Create(0xF7E5);
    /// <summary>Material glyph U+F7E4.</summary>
    public IconDescriptor DockToRight => Create(0xF7E4);
    /// <summary>Material glyph U+EA7D.</summary>
    public IconDescriptor Docs => Create(0xEA7D);
    /// <summary>Material glyph U+F0C2.</summary>
    public IconDescriptor DocsAddOn => Create(0xF0C2);
    /// <summary>Material glyph U+F0C3.</summary>
    public IconDescriptor DocsAppsScript => Create(0xF0C3);
    /// <summary>Material glyph U+E5FA.</summary>
    public IconDescriptor DocumentScanner => Create(0xE5FA);
    /// <summary>Material glyph U+F385.</summary>
    public IconDescriptor DocumentSearch => Create(0xF385);
    /// <summary>Material glyph U+FFEA6.</summary>
    public IconDescriptor DocumentShare => Create(0xFFEA6);
    /// <summary>Material glyph U+FFE93.</summary>
    public IconDescriptor DocumentShareStack => Create(0xFFE93);
    /// <summary>Material glyph U+EB62.</summary>
    public IconDescriptor DomainAdd => Create(0xEB62);
    /// <summary>Material glyph U+E0EF.</summary>
    public IconDescriptor DomainDisabled => Create(0xE0EF);
    /// <summary>Material glyph U+FFEC6.</summary>
    public IconDescriptor DomainDisabledCheck => Create(0xFFEC6);
    /// <summary>Material glyph U+EF4C.</summary>
    public IconDescriptor DomainVerification => Create(0xEF4C);
    /// <summary>Material glyph U+F7B0.</summary>
    public IconDescriptor DomainVerificationOff => Create(0xF7B0);
    /// <summary>Material glyph U+F5E4.</summary>
    public IconDescriptor DominoMask => Create(0xF5E4);
    /// <summary>Material glyph U+E876.</summary>
    public IconDescriptor Done => Create(0xE876);
    /// <summary>Material glyph U+E877.</summary>
    public IconDescriptor DoneAll => Create(0xE877);
    /// <summary>Material glyph U+E92F.</summary>
    public IconDescriptor DoneOutline => Create(0xE92F);
    /// <summary>Material glyph U+E917.</summary>
    public IconDescriptor DonutLarge => Create(0xE917);
    /// <summary>Material glyph U+E918.</summary>
    public IconDescriptor DonutSmall => Create(0xE918);
    /// <summary>Material glyph U+EFFC.</summary>
    public IconDescriptor DoorBack => Create(0xEFFC);
    /// <summary>Material glyph U+EFFD.</summary>
    public IconDescriptor DoorFront => Create(0xEFFD);
    /// <summary>Material glyph U+E77C.</summary>
    public IconDescriptor DoorOpen => Create(0xE77C);
    /// <summary>Material glyph U+E28A.</summary>
    public IconDescriptor DoorSensor => Create(0xE28A);
    /// <summary>Material glyph U+EFFE.</summary>
    public IconDescriptor DoorSliding => Create(0xEFFE);
    /// <summary>Material glyph U+EFFF.</summary>
    public IconDescriptor Doorbell => Create(0xEFFF);
    /// <summary>Material glyph U+E1E7.</summary>
    public IconDescriptor Doorbell3P => Create(0xE1E7);
    /// <summary>Material glyph U+E1F3.</summary>
    public IconDescriptor DoorbellChime => Create(0xE1F3);
    /// <summary>Material glyph U+EA50.</summary>
    public IconDescriptor DoubleArrow => Create(0xEA50);
    /// <summary>Material glyph U+E509.</summary>
    public IconDescriptor DownhillSkiing => Create(0xE509);
    /// <summary>Material glyph U+F090.</summary>
    public IconDescriptor Download => Create(0xF090);
    /// <summary>Material glyph U+F523.</summary>
    public IconDescriptor Download2 => Create(0xF523);
    /// <summary>Material glyph U+F091.</summary>
    public IconDescriptor DownloadDone => Create(0xF091);
    /// <summary>Material glyph U+F000.</summary>
    public IconDescriptor DownloadForOffline => Create(0xF000);
    /// <summary>Material glyph U+F001.</summary>
    public IconDescriptor Downloading => Create(0xF001);
    /// <summary>Material glyph U+E66D.</summary>
    public IconDescriptor Draft => Create(0xE66D);
    /// <summary>Material glyph U+E7B3.</summary>
    public IconDescriptor DraftOrders => Create(0xE7B3);
    /// <summary>Material glyph U+E151.</summary>
    public IconDescriptor Drafts => Create(0xE151);
    /// <summary>Material glyph U+F71F.</summary>
    public IconDescriptor DragClick => Create(0xF71F);
    /// <summary>Material glyph U+E25D.</summary>
    public IconDescriptor DragHandle => Create(0xE25D);
    /// <summary>Material glyph U+E945.</summary>
    public IconDescriptor DragIndicator => Create(0xE945);
    /// <summary>Material glyph U+F71E.</summary>
    public IconDescriptor DragPan => Create(0xF71E);
    /// <summary>Material glyph U+E746.</summary>
    public IconDescriptor Draw => Create(0xE746);
    /// <summary>Material glyph U+F7F8.</summary>
    public IconDescriptor DrawAbstract => Create(0xF7F8);
    /// <summary>Material glyph U+F7F7.</summary>
    public IconDescriptor DrawCollage => Create(0xF7F7);
    /// <summary>Material glyph U+EB00.</summary>
    public IconDescriptor DrawingRecognition => Create(0xEB00);
    /// <summary>Material glyph U+E210.</summary>
    public IconDescriptor Dresser => Create(0xE210);
    /// <summary>Material glyph U+F41D.</summary>
    public IconDescriptor DriveExport => Create(0xF41D);
    /// <summary>Material glyph U+E9A1.</summary>
    public IconDescriptor DriveFileMove => Create(0xE9A1);
    /// <summary>Material glyph U+E676.</summary>
    public IconDescriptor DriveFileRename => Create(0xE676);
    /// <summary>Material glyph U+E9A2.</summary>
    public IconDescriptor DriveFileRenameOutline => Create(0xE9A2);
    /// <summary>Material glyph U+E9A3.</summary>
    public IconDescriptor DriveFolderUpload => Create(0xE9A3);
    /// <summary>Material glyph U+F25A.</summary>
    public IconDescriptor Drone => Create(0xF25A);
    /// <summary>Material glyph U+F259.</summary>
    public IconDescriptor Drone2 => Create(0xF259);
    /// <summary>Material glyph U+E9A4.</summary>
    public IconDescriptor Dropdown => Create(0xE9A4);
    /// <summary>Material glyph U+FFEF0.</summary>
    public IconDescriptor DropdownMenu => Create(0xFFEF0);
    /// <summary>Material glyph U+F351.</summary>
    public IconDescriptor DropperEye => Create(0xF351);
    /// <summary>Material glyph U+F1B3.</summary>
    public IconDescriptor Dry => Create(0xF1B3);
    /// <summary>Material glyph U+EA58.</summary>
    public IconDescriptor DryCleaning => Create(0xEA58);
    /// <summary>Material glyph U+F6CF.</summary>
    public IconDescriptor DualScreen => Create(0xF6CF);
    /// <summary>Material glyph U+E9A5.</summary>
    public IconDescriptor Duo => Create(0xE9A5);
    /// <summary>Material glyph U+E1B2.</summary>
    public IconDescriptor Dvr => Create(0xE1B2);
    /// <summary>Material glyph U+EA14.</summary>
    public IconDescriptor DynamicFeed => Create(0xEA14);
    /// <summary>Material glyph U+F1BF.</summary>
    public IconDescriptor DynamicForm => Create(0xF1BF);
    /// <summary>Material glyph U+F11A.</summary>
    public IconDescriptor E911Avatar => Create(0xF11A);
    /// <summary>Material glyph U+F119.</summary>
    public IconDescriptor E911Emergency => Create(0xF119);
    /// <summary>Material glyph U+F002.</summary>
    public IconDescriptor EMobiledata => Create(0xF002);
    /// <summary>Material glyph U+F7E3.</summary>
    public IconDescriptor EMobiledataBadge => Create(0xF7E3);
    /// <summary>Material glyph U+F356.</summary>
    public IconDescriptor EarSound => Create(0xF356);
    /// <summary>Material glyph U+F327.</summary>
    public IconDescriptor EarbudCase => Create(0xF327);
    /// <summary>Material glyph U+F326.</summary>
    public IconDescriptor EarbudLeft => Create(0xF326);
    /// <summary>Material glyph U+F325.</summary>
    public IconDescriptor EarbudRight => Create(0xF325);
    /// <summary>Material glyph U+F003.</summary>
    public IconDescriptor Earbuds => Create(0xF003);
    /// <summary>Material glyph U+F324.</summary>
    public IconDescriptor Earbuds2 => Create(0xF324);
    /// <summary>Material glyph U+F004.</summary>
    public IconDescriptor EarbudsBattery => Create(0xF004);
    /// <summary>Material glyph U+E2BA.</summary>
    public IconDescriptor EarlyOn => Create(0xE2BA);
    /// <summary>Material glyph U+F64F.</summary>
    public IconDescriptor Earthquake => Create(0xF64F);
    /// <summary>Material glyph U+F1DF.</summary>
    public IconDescriptor East => Create(0xF1DF);
    /// <summary>Material glyph U+F80F.</summary>
    public IconDescriptor Ecg => Create(0xF80F);
    /// <summary>Material glyph U+F6E9.</summary>
    public IconDescriptor EcgHeart => Create(0xF6E9);
    /// <summary>Material glyph U+EA35.</summary>
    public IconDescriptor Eco => Create(0xEA35);
    /// <summary>Material glyph U+F6E8.</summary>
    public IconDescriptor Eda => Create(0xF6E8);
    /// <summary>Material glyph U+F2EF.</summary>
    public IconDescriptor EdgesensorHigh => Create(0xF2EF);
    /// <summary>Material glyph U+F2EE.</summary>
    public IconDescriptor EdgesensorLow => Create(0xF2EE);
    /// <summary>Material glyph U+F380.</summary>
    public IconDescriptor EditArrowDown => Create(0xF380);
    /// <summary>Material glyph U+F37F.</summary>
    public IconDescriptor EditArrowUp => Create(0xF37F);
    /// <summary>Material glyph U+E578.</summary>
    public IconDescriptor EditAttributes => Create(0xE578);
    /// <summary>Material glyph U+F42D.</summary>
    public IconDescriptor EditAudio => Create(0xF42D);
    /// <summary>Material glyph U+E742.</summary>
    public IconDescriptor EditCalendar => Create(0xE742);
    /// <summary>Material glyph U+F88C.</summary>
    public IconDescriptor EditDocument => Create(0xF88C);
    /// <summary>Material glyph U+FFEA5.</summary>
    public IconDescriptor EditLine => Create(0xFFEA5);
    /// <summary>Material glyph U+E568.</summary>
    public IconDescriptor EditLocation => Create(0xE568);
    /// <summary>Material glyph U+E1C5.</summary>
    public IconDescriptor EditLocationAlt => Create(0xE1C5);
    /// <summary>Material glyph U+E745.</summary>
    public IconDescriptor EditNote => Create(0xE745);
    /// <summary>Material glyph U+E525.</summary>
    public IconDescriptor EditNotifications => Create(0xE525);
    /// <summary>Material glyph U+E950.</summary>
    public IconDescriptor EditOff => Create(0xE950);
    /// <summary>Material glyph U+EF4D.</summary>
    public IconDescriptor EditRoad => Create(0xEF4D);
    /// <summary>Material glyph U+F88D.</summary>
    public IconDescriptor EditSquare => Create(0xF88D);
    /// <summary>Material glyph U+F528.</summary>
    public IconDescriptor EditorChoice => Create(0xF528);
    /// <summary>Material glyph U+EACC.</summary>
    public IconDescriptor Egg => Create(0xEACC);
    /// <summary>Material glyph U+EAC8.</summary>
    public IconDescriptor EggAlt => Create(0xEAC8);
    /// <summary>Material glyph U+E8FB.</summary>
    public IconDescriptor Eject => Create(0xE8FB);
    /// <summary>Material glyph U+F21A.</summary>
    public IconDescriptor Elderly => Create(0xF21A);
    /// <summary>Material glyph U+EB69.</summary>
    public IconDescriptor ElderlyWoman => Create(0xEB69);
    /// <summary>Material glyph U+EB1B.</summary>
    public IconDescriptor ElectricBike => Create(0xEB1B);
    /// <summary>Material glyph U+EC1C.</summary>
    public IconDescriptor ElectricBolt => Create(0xEC1C);
    /// <summary>Material glyph U+EB1C.</summary>
    public IconDescriptor ElectricCar => Create(0xEB1C);
    /// <summary>Material glyph U+EC1B.</summary>
    public IconDescriptor ElectricMeter => Create(0xEC1B);
    /// <summary>Material glyph U+EB1D.</summary>
    public IconDescriptor ElectricMoped => Create(0xEB1D);
    /// <summary>Material glyph U+EB1E.</summary>
    public IconDescriptor ElectricRickshaw => Create(0xEB1E);
    /// <summary>Material glyph U+EB1F.</summary>
    public IconDescriptor ElectricScooter => Create(0xEB1F);
    /// <summary>Material glyph U+F102.</summary>
    public IconDescriptor ElectricalServices => Create(0xF102);
    /// <summary>Material glyph U+F6E7.</summary>
    public IconDescriptor Elevation => Create(0xF6E7);
    /// <summary>Material glyph U+F1A0.</summary>
    public IconDescriptor Elevator => Create(0xF1A0);
    /// <summary>Material glyph U+E159.</summary>
    public IconDescriptor Email => Create(0xE159);
    /// <summary>Material glyph U+E1EB.</summary>
    public IconDescriptor Emergency => Create(0xE1EB);
    /// <summary>Material glyph U+F15D.</summary>
    public IconDescriptor EmergencyHeat => Create(0xF15D);
    /// <summary>Material glyph U+F4E5.</summary>
    public IconDescriptor EmergencyHeat2 => Create(0xF4E5);
    /// <summary>Material glyph U+E82A.</summary>
    public IconDescriptor EmergencyHome => Create(0xE82A);
    /// <summary>Material glyph U+EBF4.</summary>
    public IconDescriptor EmergencyRecording => Create(0xEBF4);
    /// <summary>Material glyph U+EBF6.</summary>
    public IconDescriptor EmergencyShare => Create(0xEBF6);
    /// <summary>Material glyph U+F59E.</summary>
    public IconDescriptor EmergencyShareOff => Create(0xF59E);
    /// <summary>Material glyph U+EA22.</summary>
    public IconDescriptor EmojiEmotions => Create(0xEA22);
    /// <summary>Material glyph U+EA23.</summary>
    public IconDescriptor EmojiEvents => Create(0xEA23);
    /// <summary>Material glyph U+EA1B.</summary>
    public IconDescriptor EmojiFoodBeverage => Create(0xEA1B);
    /// <summary>Material glyph U+F4CD.</summary>
    public IconDescriptor EmojiLanguage => Create(0xF4CD);
    /// <summary>Material glyph U+EA1C.</summary>
    public IconDescriptor EmojiNature => Create(0xEA1C);
    /// <summary>Material glyph U+EA24.</summary>
    public IconDescriptor EmojiObjects => Create(0xEA24);
    /// <summary>Material glyph U+EA1D.</summary>
    public IconDescriptor EmojiPeople => Create(0xEA1D);
    /// <summary>Material glyph U+EA1E.</summary>
    public IconDescriptor EmojiSymbols => Create(0xEA1E);
    /// <summary>Material glyph U+EA1F.</summary>
    public IconDescriptor EmojiTransportation => Create(0xEA1F);
    /// <summary>Material glyph U+E5F3.</summary>
    public IconDescriptor Emoticon => Create(0xE5F3);
    /// <summary>Material glyph U+F844.</summary>
    public IconDescriptor EmptyDashboard => Create(0xF844);
    /// <summary>Material glyph U+F188.</summary>
    public IconDescriptor Enable => Create(0xF188);
    /// <summary>Material glyph U+E593.</summary>
    public IconDescriptor Encrypted => Create(0xE593);
    /// <summary>Material glyph U+F429.</summary>
    public IconDescriptor EncryptedAdd => Create(0xF429);
    /// <summary>Material glyph U+F42A.</summary>
    public IconDescriptor EncryptedAddCircle => Create(0xF42A);
    /// <summary>Material glyph U+F428.</summary>
    public IconDescriptor EncryptedMinusCircle => Create(0xF428);
    /// <summary>Material glyph U+F427.</summary>
    public IconDescriptor EncryptedOff => Create(0xF427);
    /// <summary>Material glyph U+E0A9.</summary>
    public IconDescriptor Endocrinology => Create(0xE0A9);
    /// <summary>Material glyph U+E9A6.</summary>
    public IconDescriptor Energy => Create(0xE9A6);
    /// <summary>Material glyph U+F15F.</summary>
    public IconDescriptor EnergyProgramSaving => Create(0xF15F);
    /// <summary>Material glyph U+F161.</summary>
    public IconDescriptor EnergyProgramTimeUsed => Create(0xF161);
    /// <summary>Material glyph U+EC1A.</summary>
    public IconDescriptor EnergySavingsLeaf => Create(0xEC1A);
    /// <summary>Material glyph U+EA3D.</summary>
    public IconDescriptor Engineering => Create(0xEA3D);
    /// <summary>Material glyph U+E63F.</summary>
    public IconDescriptor EnhancedEncryption => Create(0xE63F);
    /// <summary>Material glyph U+E0AA.</summary>
    public IconDescriptor Ent => Create(0xE0AA);
    /// <summary>Material glyph U+E70E.</summary>
    public IconDescriptor Enterprise => Create(0xE70E);
    /// <summary>Material glyph U+EB4D.</summary>
    public IconDescriptor EnterpriseOff => Create(0xEB4D);
    /// <summary>Material glyph U+F77B.</summary>
    public IconDescriptor Equal => Create(0xF77B);
    /// <summary>Material glyph U+E01D.</summary>
    public IconDescriptor Equalizer => Create(0xE01D);
    /// <summary>Material glyph U+F3FC.</summary>
    public IconDescriptor EraserSize1 => Create(0xF3FC);
    /// <summary>Material glyph U+F3FB.</summary>
    public IconDescriptor EraserSize2 => Create(0xF3FB);
    /// <summary>Material glyph U+F3FA.</summary>
    public IconDescriptor EraserSize3 => Create(0xF3FA);
    /// <summary>Material glyph U+F3F9.</summary>
    public IconDescriptor EraserSize4 => Create(0xF3F9);
    /// <summary>Material glyph U+F3F8.</summary>
    public IconDescriptor EraserSize5 => Create(0xF3F8);
    /// <summary>Material glyph U+F8B6.</summary>
    public IconDescriptor Error => Create(0xF8B6);
    /// <summary>Material glyph U+E49B.</summary>
    public IconDescriptor ErrorMed => Create(0xE49B);
    /// <summary>Material glyph U+F1A1.</summary>
    public IconDescriptor Escalator => Create(0xF1A1);
    /// <summary>Material glyph U+F1AC.</summary>
    public IconDescriptor EscalatorWarning => Create(0xF1AC);
    /// <summary>Material glyph U+EA15.</summary>
    public IconDescriptor Euro => Create(0xEA15);
    /// <summary>Material glyph U+E926.</summary>
    public IconDescriptor EuroSymbol => Create(0xE926);
    /// <summary>Material glyph U+E56D.</summary>
    public IconDescriptor EvCharger => Create(0xE56D);
    /// <summary>Material glyph U+F7E2.</summary>
    public IconDescriptor EvMobiledataBadge => Create(0xF7E2);
    /// <summary>Material glyph U+EF8F.</summary>
    public IconDescriptor EvShadow => Create(0xEF8F);
    /// <summary>Material glyph U+F580.</summary>
    public IconDescriptor EvShadowAdd => Create(0xF580);
    /// <summary>Material glyph U+F57F.</summary>
    public IconDescriptor EvShadowMinus => Create(0xF57F);
    /// <summary>Material glyph U+E878.</summary>
    public IconDescriptor Event => Create(0xE878);
    /// <summary>Material glyph U+E614.</summary>
    public IconDescriptor EventAvailable => Create(0xE614);
    /// <summary>Material glyph U+E615.</summary>
    public IconDescriptor EventBusy => Create(0xE615);
    /// <summary>Material glyph U+F683.</summary>
    public IconDescriptor EventList => Create(0xF683);
    /// <summary>Material glyph U+E616.</summary>
    public IconDescriptor EventNote => Create(0xE616);
    /// <summary>Material glyph U+EB7B.</summary>
    public IconDescriptor EventRepeat => Create(0xEB7B);
    /// <summary>Material glyph U+E903.</summary>
    public IconDescriptor EventSeat => Create(0xE903);
    /// <summary>Material glyph U+F238.</summary>
    public IconDescriptor EventUpcoming => Create(0xF238);
    /// <summary>Material glyph U+F22F.</summary>
    public IconDescriptor Exclamation => Create(0xF22F);
    /// <summary>Material glyph U+F6E6.</summary>
    public IconDescriptor Exercise => Create(0xF6E6);
    /// <summary>Material glyph U+E879.</summary>
    public IconDescriptor ExitToApp => Create(0xE879);
    /// <summary>Material glyph U+E94F.</summary>
    public IconDescriptor Expand => Create(0xE94F);
    /// <summary>Material glyph U+E946.</summary>
    public IconDescriptor ExpandAll => Create(0xE946);
    /// <summary>Material glyph U+E7CD.</summary>
    public IconDescriptor ExpandCircleDown => Create(0xE7CD);
    /// <summary>Material glyph U+F591.</summary>
    public IconDescriptor ExpandCircleRight => Create(0xF591);
    /// <summary>Material glyph U+F5D2.</summary>
    public IconDescriptor ExpandCircleUp => Create(0xF5D2);
    /// <summary>Material glyph U+F830.</summary>
    public IconDescriptor ExpandContent => Create(0xF830);
    /// <summary>Material glyph U+E5CE.</summary>
    public IconDescriptor ExpandLess => Create(0xE5CE);
    /// <summary>Material glyph U+E5CF.</summary>
    public IconDescriptor ExpandMore => Create(0xE5CF);
    /// <summary>Material glyph U+EF90.</summary>
    public IconDescriptor ExpansionPanels => Create(0xEF90);
    /// <summary>Material glyph U+E686.</summary>
    public IconDescriptor Experiment => Create(0xE686);
    /// <summary>Material glyph U+E01E.</summary>
    public IconDescriptor Explicit => Create(0xE01E);
    /// <summary>Material glyph U+E87A.</summary>
    public IconDescriptor Explore => Create(0xE87A);
    /// <summary>Material glyph U+E538.</summary>
    public IconDescriptor ExploreNearby => Create(0xE538);
    /// <summary>Material glyph U+E9A8.</summary>
    public IconDescriptor ExploreOff => Create(0xE9A8);
    /// <summary>Material glyph U+F685.</summary>
    public IconDescriptor Explosion => Create(0xF685);
    /// <summary>Material glyph U+E0AC.</summary>
    public IconDescriptor ExportNotes => Create(0xE0AC);
    /// <summary>Material glyph U+E3F6.</summary>
    public IconDescriptor Exposure => Create(0xE3F6);
    /// <summary>Material glyph U+E3CB.</summary>
    public IconDescriptor ExposureNeg1 => Create(0xE3CB);
    /// <summary>Material glyph U+E3CC.</summary>
    public IconDescriptor ExposureNeg2 => Create(0xE3CC);
    /// <summary>Material glyph U+E800.</summary>
    public IconDescriptor ExposurePlus1 => Create(0xE800);
    /// <summary>Material glyph U+E3CE.</summary>
    public IconDescriptor ExposurePlus2 => Create(0xE3CE);
    /// <summary>Material glyph U+E3CF.</summary>
    public IconDescriptor ExposureZero => Create(0xE3CF);
    /// <summary>Material glyph U+E87B.</summary>
    public IconDescriptor Extension => Create(0xE87B);
    /// <summary>Material glyph U+E4F5.</summary>
    public IconDescriptor ExtensionOff => Create(0xE4F5);
    /// <summary>Material glyph U+F4C9.</summary>
    public IconDescriptor EyeTracking => Create(0xF4C9);
    /// <summary>Material glyph U+EEB3.</summary>
    public IconDescriptor Eyebrow => Create(0xEEB3);
    /// <summary>Material glyph U+F6EE.</summary>
    public IconDescriptor Eyeglasses => Create(0xF6EE);
    /// <summary>Material glyph U+F2C7.</summary>
    public IconDescriptor Eyeglasses2 => Create(0xF2C7);
    /// <summary>Material glyph U+F265.</summary>
    public IconDescriptor Eyeglasses2Sound => Create(0xF265);
    /// <summary>Material glyph U+FFEF1.</summary>
    public IconDescriptor Eyeglasses3 => Create(0xFFEF1);
    /// <summary>Material glyph U+F008.</summary>
    public IconDescriptor Face => Create(0xF008);
    /// <summary>Material glyph U+F8DA.</summary>
    public IconDescriptor Face2 => Create(0xF8DA);
    /// <summary>Material glyph U+F8DB.</summary>
    public IconDescriptor Face3 => Create(0xF8DB);
    /// <summary>Material glyph U+F8DC.</summary>
    public IconDescriptor Face4 => Create(0xF8DC);
    /// <summary>Material glyph U+F8DD.</summary>
    public IconDescriptor Face5 => Create(0xF8DD);
    /// <summary>Material glyph U+F8DE.</summary>
    public IconDescriptor Face6 => Create(0xF8DE);
    /// <summary>Material glyph U+F402.</summary>
    public IconDescriptor FaceDown => Create(0xF402);
    /// <summary>Material glyph U+F401.</summary>
    public IconDescriptor FaceLeft => Create(0xF401);
    /// <summary>Material glyph U+F400.</summary>
    public IconDescriptor FaceNod => Create(0xF400);
    /// <summary>Material glyph U+EF4E.</summary>
    public IconDescriptor FaceRetouchingNatural => Create(0xEF4E);
    /// <summary>Material glyph U+F007.</summary>
    public IconDescriptor FaceRetouchingOff => Create(0xF007);
    /// <summary>Material glyph U+F3FF.</summary>
    public IconDescriptor FaceRight => Create(0xF3FF);
    /// <summary>Material glyph U+F3FE.</summary>
    public IconDescriptor FaceShake => Create(0xF3FE);
    /// <summary>Material glyph U+F3FD.</summary>
    public IconDescriptor FaceUp => Create(0xF3FD);
    /// <summary>Material glyph U+F0C5.</summary>
    public IconDescriptor FactCheck => Create(0xF0C5);
    /// <summary>Material glyph U+EBBC.</summary>
    public IconDescriptor Factory => Create(0xEBBC);
    /// <summary>Material glyph U+F60D.</summary>
    public IconDescriptor Falling => Create(0xF60D);
    /// <summary>Material glyph U+E21C.</summary>
    public IconDescriptor FamiliarFaceAndZone => Create(0xE21C);
    /// <summary>Material glyph U+EEF2.</summary>
    public IconDescriptor FamilyGroup => Create(0xEEF2);
    /// <summary>Material glyph U+E0AD.</summary>
    public IconDescriptor FamilyHistory => Create(0xE0AD);
    /// <summary>Material glyph U+EB26.</summary>
    public IconDescriptor FamilyHome => Create(0xEB26);
    /// <summary>Material glyph U+EB19.</summary>
    public IconDescriptor FamilyLink => Create(0xEB19);
    /// <summary>Material glyph U+F1A2.</summary>
    public IconDescriptor FamilyRestroom => Create(0xF1A2);
    /// <summary>Material glyph U+F527.</summary>
    public IconDescriptor FamilyStar => Create(0xF527);
    /// <summary>Material glyph U+F334.</summary>
    public IconDescriptor FanFocus => Create(0xF334);
    /// <summary>Material glyph U+F333.</summary>
    public IconDescriptor FanIndirect => Create(0xF333);
    /// <summary>Material glyph U+F559.</summary>
    public IconDescriptor FarsightDigital => Create(0xF559);
    /// <summary>Material glyph U+E01F.</summary>
    public IconDescriptor FastForward => Create(0xE01F);
    /// <summary>Material glyph U+E020.</summary>
    public IconDescriptor FastRewind => Create(0xE020);
    /// <summary>Material glyph U+E57A.</summary>
    public IconDescriptor Fastfood => Create(0xE57A);
    /// <summary>Material glyph U+E278.</summary>
    public IconDescriptor Faucet => Create(0xE278);
    /// <summary>Material glyph U+E87E.</summary>
    public IconDescriptor Favorite => Create(0xE87E);
    /// <summary>Material glyph U+EAD8.</summary>
    public IconDescriptor Fax => Create(0xEAD8);
    /// <summary>Material glyph U+E9A9.</summary>
    public IconDescriptor FeatureSearch => Create(0xE9A9);
    /// <summary>Material glyph U+E06D.</summary>
    public IconDescriptor FeaturedPlayList => Create(0xE06D);
    /// <summary>Material glyph U+EF91.</summary>
    public IconDescriptor FeaturedSeasonalAndGifts => Create(0xEF91);
    /// <summary>Material glyph U+E06E.</summary>
    public IconDescriptor FeaturedVideo => Create(0xE06E);
    /// <summary>Material glyph U+F009.</summary>
    public IconDescriptor Feed => Create(0xF009);
    /// <summary>Material glyph U+E590.</summary>
    public IconDescriptor Female => Create(0xE590);
    /// <summary>Material glyph U+F891.</summary>
    public IconDescriptor Femur => Create(0xF891);
    /// <summary>Material glyph U+F892.</summary>
    public IconDescriptor FemurAlt => Create(0xF892);
    /// <summary>Material glyph U+F1F6.</summary>
    public IconDescriptor Fence => Create(0xF1F6);
    /// <summary>Material glyph U+F6E5.</summary>
    public IconDescriptor Fertile => Create(0xF6E5);
    /// <summary>Material glyph U+EA68.</summary>
    public IconDescriptor Festival => Create(0xEA68);
    /// <summary>Material glyph U+E05D.</summary>
    public IconDescriptor FiberDvr => Create(0xE05D);
    /// <summary>Material glyph U+E061.</summary>
    public IconDescriptor FiberManualRecord => Create(0xE061);
    /// <summary>Material glyph U+E05E.</summary>
    public IconDescriptor FiberNew => Create(0xE05E);
    /// <summary>Material glyph U+E06A.</summary>
    public IconDescriptor FiberPin => Create(0xE06A);
    /// <summary>Material glyph U+E062.</summary>
    public IconDescriptor FiberSmartRecord => Create(0xE062);
    /// <summary>Material glyph U+E173.</summary>
    public IconDescriptor FileCopy => Create(0xE173);
    /// <summary>Material glyph U+F4D8.</summary>
    public IconDescriptor FileCopyOff => Create(0xF4D8);
    /// <summary>Material glyph U+E4FE.</summary>
    public IconDescriptor FileDownloadOff => Create(0xE4FE);
    /// <summary>Material glyph U+F3B2.</summary>
    public IconDescriptor FileExport => Create(0xF3B2);
    /// <summary>Material glyph U+F3BB.</summary>
    public IconDescriptor FileJson => Create(0xF3BB);
    /// <summary>Material glyph U+E2C5.</summary>
    public IconDescriptor FileMap => Create(0xE2C5);
    /// <summary>Material glyph U+F3E2.</summary>
    public IconDescriptor FileMapStack => Create(0xF3E2);
    /// <summary>Material glyph U+EAF3.</summary>
    public IconDescriptor FileOpen => Create(0xEAF3);
    /// <summary>Material glyph U+F3BC.</summary>
    public IconDescriptor FilePng => Create(0xF3BC);
    /// <summary>Material glyph U+EA0E.</summary>
    public IconDescriptor FilePresent => Create(0xEA0E);
    /// <summary>Material glyph U+F17F.</summary>
    public IconDescriptor FileSave => Create(0xF17F);
    /// <summary>Material glyph U+E505.</summary>
    public IconDescriptor FileSaveOff => Create(0xE505);
    /// <summary>Material glyph U+F09B.</summary>
    public IconDescriptor FileUpload => Create(0xF09B);
    /// <summary>Material glyph U+F886.</summary>
    public IconDescriptor FileUploadOff => Create(0xF886);
    /// <summary>Material glyph U+EA85.</summary>
    public IconDescriptor Files => Create(0xEA85);
    /// <summary>Material glyph U+E3D0.</summary>
    public IconDescriptor Filter1 => Create(0xE3D0);
    /// <summary>Material glyph U+E3D1.</summary>
    public IconDescriptor Filter2 => Create(0xE3D1);
    /// <summary>Material glyph U+E3D2.</summary>
    public IconDescriptor Filter3 => Create(0xE3D2);
    /// <summary>Material glyph U+E3D4.</summary>
    public IconDescriptor Filter4 => Create(0xE3D4);
    /// <summary>Material glyph U+E3D5.</summary>
    public IconDescriptor Filter5 => Create(0xE3D5);
    /// <summary>Material glyph U+E3D6.</summary>
    public IconDescriptor Filter6 => Create(0xE3D6);
    /// <summary>Material glyph U+E3D7.</summary>
    public IconDescriptor Filter7 => Create(0xE3D7);
    /// <summary>Material glyph U+E3D8.</summary>
    public IconDescriptor Filter8 => Create(0xE3D8);
    /// <summary>Material glyph U+E3D9.</summary>
    public IconDescriptor Filter9 => Create(0xE3D9);
    /// <summary>Material glyph U+E3DA.</summary>
    public IconDescriptor Filter9Plus => Create(0xE3DA);
    /// <summary>Material glyph U+EF4F.</summary>
    public IconDescriptor FilterAlt => Create(0xEF4F);
    /// <summary>Material glyph U+EB32.</summary>
    public IconDescriptor FilterAltOff => Create(0xEB32);
    /// <summary>Material glyph U+F3D1.</summary>
    public IconDescriptor FilterArrowRight => Create(0xF3D1);
    /// <summary>Material glyph U+E3DB.</summary>
    public IconDescriptor FilterBAndW => Create(0xE3DB);
    /// <summary>Material glyph U+FFEA4.</summary>
    public IconDescriptor FilterCancel => Create(0xFFEA4);
    /// <summary>Material glyph U+E3DC.</summary>
    public IconDescriptor FilterCenterFocus => Create(0xE3DC);
    /// <summary>Material glyph U+E3DD.</summary>
    public IconDescriptor FilterDrama => Create(0xE3DD);
    /// <summary>Material glyph U+E3DE.</summary>
    public IconDescriptor FilterFrames => Create(0xE3DE);
    /// <summary>Material glyph U+E3DF.</summary>
    public IconDescriptor FilterHdr => Create(0xE3DF);
    /// <summary>Material glyph U+E152.</summary>
    public IconDescriptor FilterList => Create(0xE152);
    /// <summary>Material glyph U+E94E.</summary>
    public IconDescriptor FilterListAlt => Create(0xE94E);
    /// <summary>Material glyph U+EB57.</summary>
    public IconDescriptor FilterListOff => Create(0xEB57);
    /// <summary>Material glyph U+E3E0.</summary>
    public IconDescriptor FilterNone => Create(0xE3E0);
    /// <summary>Material glyph U+FFEA3.</summary>
    public IconDescriptor FilterPlus => Create(0xFFEA3);
    /// <summary>Material glyph U+E3E1.</summary>
    public IconDescriptor FilterRetrolux => Create(0xE3E1);
    /// <summary>Material glyph U+E3E2.</summary>
    public IconDescriptor FilterTiltShift => Create(0xE3E2);
    /// <summary>Material glyph U+E3E3.</summary>
    public IconDescriptor FilterVintage => Create(0xE3E3);
    /// <summary>Material glyph U+E6BF.</summary>
    public IconDescriptor Finance => Create(0xE6BF);
    /// <summary>Material glyph U+F84E.</summary>
    public IconDescriptor FinanceChip => Create(0xF84E);
    /// <summary>Material glyph U+EF92.</summary>
    public IconDescriptor FinanceMode => Create(0xEF92);
    /// <summary>Material glyph U+E880.</summary>
    public IconDescriptor FindInPage => Create(0xE880);
    /// <summary>Material glyph U+E881.</summary>
    public IconDescriptor FindReplace => Create(0xE881);
    /// <summary>Material glyph U+E90D.</summary>
    public IconDescriptor Fingerprint => Create(0xE90D);
    /// <summary>Material glyph U+F49D.</summary>
    public IconDescriptor FingerprintOff => Create(0xF49D);
    /// <summary>Material glyph U+FFFA8.</summary>
    public IconDescriptor FireCheck => Create(0xFFFA8);
    /// <summary>Material glyph U+F1D8.</summary>
    public IconDescriptor FireExtinguisher => Create(0xF1D8);
    /// <summary>Material glyph U+F1A3.</summary>
    public IconDescriptor FireHydrant => Create(0xF1A3);
    /// <summary>Material glyph U+F8F2.</summary>
    public IconDescriptor FireTruck => Create(0xF8F2);
    /// <summary>Material glyph U+EA43.</summary>
    public IconDescriptor Fireplace => Create(0xEA43);
    /// <summary>Material glyph U+E5DC.</summary>
    public IconDescriptor FirstPage => Create(0xE5DC);
    /// <summary>Material glyph U+F77A.</summary>
    public IconDescriptor FitPage => Create(0xF77A);
    /// <summary>Material glyph U+F397.</summary>
    public IconDescriptor FitPageHeight => Create(0xF397);
    /// <summary>Material glyph U+F396.</summary>
    public IconDescriptor FitPageWidth => Create(0xF396);
    /// <summary>Material glyph U+EA10.</summary>
    public IconDescriptor FitScreen => Create(0xEA10);
    /// <summary>Material glyph U+F779.</summary>
    public IconDescriptor FitWidth => Create(0xF779);
    /// <summary>Material glyph U+EB43.</summary>
    public IconDescriptor FitnessCenter => Create(0xEB43);
    /// <summary>Material glyph U+F463.</summary>
    public IconDescriptor FitnessTracker => Create(0xF463);
    /// <summary>Material glyph U+EEF1.</summary>
    public IconDescriptor FitnessTrackers => Create(0xEEF1);
    /// <summary>Material glyph U+F40F.</summary>
    public IconDescriptor Flag2 => Create(0xF40F);
    /// <summary>Material glyph U+F3D8.</summary>
    public IconDescriptor FlagCheck => Create(0xF3D8);
    /// <summary>Material glyph U+EAF8.</summary>
    public IconDescriptor FlagCircle => Create(0xEAF8);
    /// <summary>Material glyph U+EF50.</summary>
    public IconDescriptor Flaky => Create(0xEF50);
    /// <summary>Material glyph U+E3E4.</summary>
    public IconDescriptor Flare => Create(0xE3E4);
    /// <summary>Material glyph U+E3E5.</summary>
    public IconDescriptor FlashAuto => Create(0xE3E5);
    /// <summary>Material glyph U+E3E6.</summary>
    public IconDescriptor FlashOff => Create(0xE3E6);
    /// <summary>Material glyph U+E3E7.</summary>
    public IconDescriptor FlashOn => Create(0xE3E7);
    /// <summary>Material glyph U+F00A.</summary>
    public IconDescriptor FlashlightOff => Create(0xF00A);
    /// <summary>Material glyph U+F00B.</summary>
    public IconDescriptor FlashlightOn => Create(0xF00B);
    /// <summary>Material glyph U+F00C.</summary>
    public IconDescriptor Flatware => Create(0xF00C);
    /// <summary>Material glyph U+F778.</summary>
    public IconDescriptor FlexDirection => Create(0xF778);
    /// <summary>Material glyph U+F777.</summary>
    public IconDescriptor FlexNoWrap => Create(0xF777);
    /// <summary>Material glyph U+F776.</summary>
    public IconDescriptor FlexWrap => Create(0xF776);
    /// <summary>Material glyph U+E539.</summary>
    public IconDescriptor Flight => Create(0xE539);
    /// <summary>Material glyph U+E7CB.</summary>
    public IconDescriptor FlightClass => Create(0xE7CB);
    /// <summary>Material glyph U+E904.</summary>
    public IconDescriptor FlightLand => Create(0xE904);
    /// <summary>Material glyph U+E905.</summary>
    public IconDescriptor FlightTakeoff => Create(0xE905);
    /// <summary>Material glyph U+E9AB.</summary>
    public IconDescriptor FlightsAndHotels => Create(0xE9AB);
    /// <summary>Material glyph U+EF93.</summary>
    public IconDescriptor Flightsmode => Create(0xEF93);
    /// <summary>Material glyph U+E3E8.</summary>
    public IconDescriptor Flip => Create(0xE3E8);
    /// <summary>Material glyph U+EA37.</summary>
    public IconDescriptor FlipCameraAndroid => Create(0xEA37);
    /// <summary>Material glyph U+EA38.</summary>
    public IconDescriptor FlipCameraIos => Create(0xEA38);
    /// <summary>Material glyph U+E882.</summary>
    public IconDescriptor FlipToBack => Create(0xE882);
    /// <summary>Material glyph U+E883.</summary>
    public IconDescriptor FlipToFront => Create(0xE883);
    /// <summary>Material glyph U+F45C.</summary>
    public IconDescriptor FloatLandscape2 => Create(0xF45C);
    /// <summary>Material glyph U+F45B.</summary>
    public IconDescriptor FloatPortrait2 => Create(0xF45B);
    /// <summary>Material glyph U+EBE6.</summary>
    public IconDescriptor Flood => Create(0xEBE6);
    /// <summary>Material glyph U+F6E4.</summary>
    public IconDescriptor Floor => Create(0xF6E4);
    /// <summary>Material glyph U+E21E.</summary>
    public IconDescriptor FloorLamp => Create(0xE21E);
    /// <summary>Material glyph U+F07D.</summary>
    public IconDescriptor Flourescent => Create(0xF07D);
    /// <summary>Material glyph U+F38D.</summary>
    public IconDescriptor Flowchart => Create(0xF38D);
    /// <summary>Material glyph U+E0AE.</summary>
    public IconDescriptor Flowsheet => Create(0xE0AE);
    /// <summary>Material glyph U+E483.</summary>
    public IconDescriptor Fluid => Create(0xE483);
    /// <summary>Material glyph U+F80D.</summary>
    public IconDescriptor FluidBalance => Create(0xF80D);
    /// <summary>Material glyph U+F80C.</summary>
    public IconDescriptor FluidMed => Create(0xF80C);
    /// <summary>Material glyph U+F1DD.</summary>
    public IconDescriptor Flutter => Create(0xF1DD);
    /// <summary>Material glyph U+E00B.</summary>
    public IconDescriptor FlutterDash => Create(0xE00B);
    /// <summary>Material glyph U+F478.</summary>
    public IconDescriptor Flyover => Create(0xF478);
    /// <summary>Material glyph U+F00E.</summary>
    public IconDescriptor FmdBad => Create(0xF00E);
    /// <summary>Material glyph U+F1DB.</summary>
    public IconDescriptor FmdGood => Create(0xF1DB);
    /// <summary>Material glyph U+E818.</summary>
    public IconDescriptor Foggy => Create(0xE818);
    /// <summary>Material glyph U+F5ED.</summary>
    public IconDescriptor FoldedHands => Create(0xF5ED);
    /// <summary>Material glyph U+E2C7.</summary>
    public IconDescriptor Folder => Create(0xE2C7);
    /// <summary>Material glyph U+F3D7.</summary>
    public IconDescriptor FolderCheck => Create(0xF3D7);
    /// <summary>Material glyph U+F3D6.</summary>
    public IconDescriptor FolderCheck2 => Create(0xF3D6);
    /// <summary>Material glyph U+F3C8.</summary>
    public IconDescriptor FolderCode => Create(0xF3C8);
    /// <summary>Material glyph U+EBBD.</summary>
    public IconDescriptor FolderCopy => Create(0xEBBD);
    /// <summary>Material glyph U+F586.</summary>
    public IconDescriptor FolderData => Create(0xF586);
    /// <summary>Material glyph U+EB34.</summary>
    public IconDescriptor FolderDelete => Create(0xEB34);
    /// <summary>Material glyph U+F3D5.</summary>
    public IconDescriptor FolderEye => Create(0xF3D5);
    /// <summary>Material glyph U+F395.</summary>
    public IconDescriptor FolderInfo => Create(0xF395);
    /// <summary>Material glyph U+F4E4.</summary>
    public IconDescriptor FolderLimited => Create(0xF4E4);
    /// <summary>Material glyph U+F775.</summary>
    public IconDescriptor FolderManaged => Create(0xF775);
    /// <summary>Material glyph U+F3D4.</summary>
    public IconDescriptor FolderMatch => Create(0xF3D4);
    /// <summary>Material glyph U+EB83.</summary>
    public IconDescriptor FolderOff => Create(0xEB83);
    /// <summary>Material glyph U+E2C8.</summary>
    public IconDescriptor FolderOpen => Create(0xE2C8);
    /// <summary>Material glyph U+E2C9.</summary>
    public IconDescriptor FolderShared => Create(0xE2C9);
    /// <summary>Material glyph U+E617.</summary>
    public IconDescriptor FolderSpecial => Create(0xE617);
    /// <summary>Material glyph U+F774.</summary>
    public IconDescriptor FolderSupervised => Create(0xF774);
    /// <summary>Material glyph U+EB2C.</summary>
    public IconDescriptor FolderZip => Create(0xEB2C);
    /// <summary>Material glyph U+F222.</summary>
    public IconDescriptor FollowTheSigns => Create(0xF222);
    /// <summary>Material glyph U+E167.</summary>
    public IconDescriptor FontDownload => Create(0xE167);
    /// <summary>Material glyph U+E4F9.</summary>
    public IconDescriptor FontDownloadOff => Create(0xE4F9);
    /// <summary>Material glyph U+F1F2.</summary>
    public IconDescriptor FoodBank => Create(0xF1F2);
    /// <summary>Material glyph U+F893.</summary>
    public IconDescriptor FootBones => Create(0xF893);
    /// <summary>Material glyph U+F87D.</summary>
    public IconDescriptor Footprint => Create(0xF87D);
    /// <summary>Material glyph U+E9AC.</summary>
    public IconDescriptor ForYou => Create(0xE9AC);
    /// <summary>Material glyph U+EA99.</summary>
    public IconDescriptor Forest => Create(0xEA99);
    /// <summary>Material glyph U+FFFA6.</summary>
    public IconDescriptor ForkChart => Create(0xFFFA6);
    /// <summary>Material glyph U+EBA0.</summary>
    public IconDescriptor ForkLeft => Create(0xEBA0);
    /// <summary>Material glyph U+EBAC.</summary>
    public IconDescriptor ForkRight => Create(0xEBAC);
    /// <summary>Material glyph U+F3E4.</summary>
    public IconDescriptor ForkSpoon => Create(0xF3E4);
    /// <summary>Material glyph U+F868.</summary>
    public IconDescriptor Forklift => Create(0xF868);
    /// <summary>Material glyph U+E234.</summary>
    public IconDescriptor FormatAlignCenter => Create(0xE234);
    /// <summary>Material glyph U+E235.</summary>
    public IconDescriptor FormatAlignJustify => Create(0xE235);
    /// <summary>Material glyph U+E236.</summary>
    public IconDescriptor FormatAlignLeft => Create(0xE236);
    /// <summary>Material glyph U+E237.</summary>
    public IconDescriptor FormatAlignRight => Create(0xE237);
    /// <summary>Material glyph U+E238.</summary>
    public IconDescriptor FormatBold => Create(0xE238);
    /// <summary>Material glyph U+E239.</summary>
    public IconDescriptor FormatClear => Create(0xE239);
    /// <summary>Material glyph U+E23A.</summary>
    public IconDescriptor FormatColorFill => Create(0xE23A);
    /// <summary>Material glyph U+E23B.</summary>
    public IconDescriptor FormatColorReset => Create(0xE23B);
    /// <summary>Material glyph U+E23C.</summary>
    public IconDescriptor FormatColorText => Create(0xE23C);
    /// <summary>Material glyph U+F85D.</summary>
    public IconDescriptor FormatH1 => Create(0xF85D);
    /// <summary>Material glyph U+F85E.</summary>
    public IconDescriptor FormatH2 => Create(0xF85E);
    /// <summary>Material glyph U+F85F.</summary>
    public IconDescriptor FormatH3 => Create(0xF85F);
    /// <summary>Material glyph U+F860.</summary>
    public IconDescriptor FormatH4 => Create(0xF860);
    /// <summary>Material glyph U+F861.</summary>
    public IconDescriptor FormatH5 => Create(0xF861);
    /// <summary>Material glyph U+F862.</summary>
    public IconDescriptor FormatH6 => Create(0xF862);
    /// <summary>Material glyph U+EEB0.</summary>
    public IconDescriptor FormatImageBack => Create(0xEEB0);
    /// <summary>Material glyph U+EEAF.</summary>
    public IconDescriptor FormatImageBreakLeft => Create(0xEEAF);
    /// <summary>Material glyph U+EEAE.</summary>
    public IconDescriptor FormatImageBreakRight => Create(0xEEAE);
    /// <summary>Material glyph U+EEAD.</summary>
    public IconDescriptor FormatImageFront => Create(0xEEAD);
    /// <summary>Material glyph U+EEAC.</summary>
    public IconDescriptor FormatImageInlineLeft => Create(0xEEAC);
    /// <summary>Material glyph U+FFFFD.</summary>
    public IconDescriptor FormatImageInlineRight => Create(0xFFFFD);
    /// <summary>Material glyph U+F863.</summary>
    public IconDescriptor FormatImageLeft => Create(0xF863);
    /// <summary>Material glyph U+F864.</summary>
    public IconDescriptor FormatImageRight => Create(0xF864);
    /// <summary>Material glyph U+E23D.</summary>
    public IconDescriptor FormatIndentDecrease => Create(0xE23D);
    /// <summary>Material glyph U+E23E.</summary>
    public IconDescriptor FormatIndentIncrease => Create(0xE23E);
    /// <summary>Material glyph U+F82B.</summary>
    public IconDescriptor FormatInkHighlighter => Create(0xF82B);
    /// <summary>Material glyph U+E23F.</summary>
    public IconDescriptor FormatItalic => Create(0xE23F);
    /// <summary>Material glyph U+F773.</summary>
    public IconDescriptor FormatLetterSpacing => Create(0xF773);
    /// <summary>Material glyph U+F618.</summary>
    public IconDescriptor FormatLetterSpacing2 => Create(0xF618);
    /// <summary>Material glyph U+F617.</summary>
    public IconDescriptor FormatLetterSpacingStandard => Create(0xF617);
    /// <summary>Material glyph U+F616.</summary>
    public IconDescriptor FormatLetterSpacingWide => Create(0xF616);
    /// <summary>Material glyph U+F615.</summary>
    public IconDescriptor FormatLetterSpacingWider => Create(0xF615);
    /// <summary>Material glyph U+E240.</summary>
    public IconDescriptor FormatLineSpacing => Create(0xE240);
    /// <summary>Material glyph U+E241.</summary>
    public IconDescriptor FormatListBulleted => Create(0xE241);
    /// <summary>Material glyph U+F849.</summary>
    public IconDescriptor FormatListBulletedAdd => Create(0xF849);
    /// <summary>Material glyph U+E242.</summary>
    public IconDescriptor FormatListNumbered => Create(0xE242);
    /// <summary>Material glyph U+E267.</summary>
    public IconDescriptor FormatListNumberedRtl => Create(0xE267);
    /// <summary>Material glyph U+EB65.</summary>
    public IconDescriptor FormatOverline => Create(0xEB65);
    /// <summary>Material glyph U+E243.</summary>
    public IconDescriptor FormatPaint => Create(0xE243);
    /// <summary>Material glyph U+FFF97.</summary>
    public IconDescriptor FormatPaintOff => Create(0xFFF97);
    /// <summary>Material glyph U+F865.</summary>
    public IconDescriptor FormatParagraph => Create(0xF865);
    /// <summary>Material glyph U+E244.</summary>
    public IconDescriptor FormatQuote => Create(0xE244);
    /// <summary>Material glyph U+F413.</summary>
    public IconDescriptor FormatQuoteOff => Create(0xF413);
    /// <summary>Material glyph U+E25E.</summary>
    public IconDescriptor FormatShapes => Create(0xE25E);
    /// <summary>Material glyph U+E245.</summary>
    public IconDescriptor FormatSize => Create(0xE245);
    /// <summary>Material glyph U+E246.</summary>
    public IconDescriptor FormatStrikethrough => Create(0xE246);
    /// <summary>Material glyph U+F82A.</summary>
    public IconDescriptor FormatTextClip => Create(0xF82A);
    /// <summary>Material glyph U+F829.</summary>
    public IconDescriptor FormatTextOverflow => Create(0xF829);
    /// <summary>Material glyph U+F828.</summary>
    public IconDescriptor FormatTextWrap => Create(0xF828);
    /// <summary>Material glyph U+E247.</summary>
    public IconDescriptor FormatTextdirectionLToR => Create(0xE247);
    /// <summary>Material glyph U+E248.</summary>
    public IconDescriptor FormatTextdirectionRToL => Create(0xE248);
    /// <summary>Material glyph U+F4B8.</summary>
    public IconDescriptor FormatTextdirectionVertical => Create(0xF4B8);
    /// <summary>Material glyph U+E249.</summary>
    public IconDescriptor FormatUnderlined => Create(0xE249);
    /// <summary>Material glyph U+F885.</summary>
    public IconDescriptor FormatUnderlinedSquiggle => Create(0xF885);
    /// <summary>Material glyph U+F0C7.</summary>
    public IconDescriptor FormsAddOn => Create(0xF0C7);
    /// <summary>Material glyph U+F0C8.</summary>
    public IconDescriptor FormsAppsScript => Create(0xF0C8);
    /// <summary>Material glyph U+EAAD.</summary>
    public IconDescriptor Fort => Create(0xEAAD);
    /// <summary>Material glyph U+E8AF.</summary>
    public IconDescriptor Forum => Create(0xE8AF);
    /// <summary>Material glyph U+F57A.</summary>
    public IconDescriptor Forward => Create(0xF57A);
    /// <summary>Material glyph U+E056.</summary>
    public IconDescriptor Forward10 => Create(0xE056);
    /// <summary>Material glyph U+E057.</summary>
    public IconDescriptor Forward30 => Create(0xE057);
    /// <summary>Material glyph U+E058.</summary>
    public IconDescriptor Forward5 => Create(0xE058);
    /// <summary>Material glyph U+F6F5.</summary>
    public IconDescriptor ForwardCircle => Create(0xF6F5);
    /// <summary>Material glyph U+F6F4.</summary>
    public IconDescriptor ForwardMedia => Create(0xF6F4);
    /// <summary>Material glyph U+F187.</summary>
    public IconDescriptor ForwardToInbox => Create(0xF187);
    /// <summary>Material glyph U+F200.</summary>
    public IconDescriptor Foundation => Create(0xF200);
    /// <summary>Material glyph U+F345.</summary>
    public IconDescriptor Fragrance => Create(0xF345);
    /// <summary>Material glyph U+EEEF.</summary>
    public IconDescriptor FrameBug => Create(0xEEEF);
    /// <summary>Material glyph U+EEEE.</summary>
    public IconDescriptor FrameExclamation => Create(0xEEEE);
    /// <summary>Material glyph U+F772.</summary>
    public IconDescriptor FrameInspect => Create(0xF772);
    /// <summary>Material glyph U+F8A6.</summary>
    public IconDescriptor FramePerson => Create(0xF8A6);
    /// <summary>Material glyph U+F4D5.</summary>
    public IconDescriptor FramePersonMic => Create(0xF4D5);
    /// <summary>Material glyph U+F7D1.</summary>
    public IconDescriptor FramePersonOff => Create(0xF7D1);
    /// <summary>Material glyph U+F771.</summary>
    public IconDescriptor FrameReload => Create(0xF771);
    /// <summary>Material glyph U+F770.</summary>
    public IconDescriptor FrameSource => Create(0xF770);
    /// <summary>Material glyph U+EB44.</summary>
    public IconDescriptor FreeBreakfast => Create(0xEB44);
    /// <summary>Material glyph U+E748.</summary>
    public IconDescriptor FreeCancellation => Create(0xE748);
    /// <summary>Material glyph U+E769.</summary>
    public IconDescriptor FrontHand => Create(0xE769);
    /// <summary>Material glyph U+F869.</summary>
    public IconDescriptor FrontLoader => Create(0xF869);
    /// <summary>Material glyph U+EB12.</summary>
    public IconDescriptor FullCoverage => Create(0xEB12);
    /// <summary>Material glyph U+F58B.</summary>
    public IconDescriptor FullHd => Create(0xF58B);
    /// <summary>Material glyph U+F212.</summary>
    public IconDescriptor FullStackedBarChart => Create(0xF212);
    /// <summary>Material glyph U+E5D0.</summary>
    public IconDescriptor Fullscreen => Create(0xE5D0);
    /// <summary>Material glyph U+E5D1.</summary>
    public IconDescriptor FullscreenExit => Create(0xE5D1);
    /// <summary>Material glyph U+F45A.</summary>
    public IconDescriptor FullscreenPortrait => Create(0xF45A);
    /// <summary>Material glyph U+F866.</summary>
    public IconDescriptor Function => Create(0xF866);
    /// <summary>Material glyph U+FFEA2.</summary>
    public IconDescriptor FunctionSearch => Create(0xFFEA2);
    /// <summary>Material glyph U+E24A.</summary>
    public IconDescriptor Functions => Create(0xE24A);
    /// <summary>Material glyph U+F477.</summary>
    public IconDescriptor Funicular => Create(0xF477);
    /// <summary>Material glyph U+F010.</summary>
    public IconDescriptor GMobiledata => Create(0xF010);
    /// <summary>Material glyph U+F7E1.</summary>
    public IconDescriptor GMobiledataBadge => Create(0xF7E1);
    /// <summary>Material glyph U+E927.</summary>
    public IconDescriptor GTranslate => Create(0xE927);
    /// <summary>Material glyph U+F86F.</summary>
    public IconDescriptor GalleryThumbnail => Create(0xF86F);
    /// <summary>Material glyph U+EEE0.</summary>
    public IconDescriptor GameBumperLeft => Create(0xEEE0);
    /// <summary>Material glyph U+EEDF.</summary>
    public IconDescriptor GameBumperRight => Create(0xEEDF);
    /// <summary>Material glyph U+EEDE.</summary>
    public IconDescriptor GameButtonL => Create(0xEEDE);
    /// <summary>Material glyph U+EEDD.</summary>
    public IconDescriptor GameButtonL1 => Create(0xEEDD);
    /// <summary>Material glyph U+EEDC.</summary>
    public IconDescriptor GameButtonL2 => Create(0xEEDC);
    /// <summary>Material glyph U+EEDB.</summary>
    public IconDescriptor GameButtonR => Create(0xEEDB);
    /// <summary>Material glyph U+EEDA.</summary>
    public IconDescriptor GameButtonR1 => Create(0xEEDA);
    /// <summary>Material glyph U+EED9.</summary>
    public IconDescriptor GameButtonR2 => Create(0xEED9);
    /// <summary>Material glyph U+EED8.</summary>
    public IconDescriptor GameButtonZl => Create(0xEED8);
    /// <summary>Material glyph U+EED7.</summary>
    public IconDescriptor GameButtonZr => Create(0xEED7);
    /// <summary>Material glyph U+EED6.</summary>
    public IconDescriptor GameStickL3 => Create(0xEED6);
    /// <summary>Material glyph U+EED5.</summary>
    public IconDescriptor GameStickLeft => Create(0xEED5);
    /// <summary>Material glyph U+EED4.</summary>
    public IconDescriptor GameStickR3 => Create(0xEED4);
    /// <summary>Material glyph U+EED3.</summary>
    public IconDescriptor GameStickRight => Create(0xEED3);
    /// <summary>Material glyph U+EED2.</summary>
    public IconDescriptor GameTriggerLeft => Create(0xEED2);
    /// <summary>Material glyph U+EED1.</summary>
    public IconDescriptor GameTriggerRight => Create(0xEED1);
    /// <summary>Material glyph U+E30F.</summary>
    public IconDescriptor Gamepad => Create(0xE30F);
    /// <summary>Material glyph U+EED0.</summary>
    public IconDescriptor GamepadCircleDown => Create(0xEED0);
    /// <summary>Material glyph U+EECF.</summary>
    public IconDescriptor GamepadCircleLeft => Create(0xEECF);
    /// <summary>Material glyph U+EECE.</summary>
    public IconDescriptor GamepadCircleRight => Create(0xEECE);
    /// <summary>Material glyph U+EECD.</summary>
    public IconDescriptor GamepadCircleUp => Create(0xEECD);
    /// <summary>Material glyph U+EECC.</summary>
    public IconDescriptor GamepadDown => Create(0xEECC);
    /// <summary>Material glyph U+EECB.</summary>
    public IconDescriptor GamepadLeft => Create(0xEECB);
    /// <summary>Material glyph U+EECA.</summary>
    public IconDescriptor GamepadRight => Create(0xEECA);
    /// <summary>Material glyph U+EEC9.</summary>
    public IconDescriptor GamepadUp => Create(0xEEC9);
    /// <summary>Material glyph U+F011.</summary>
    public IconDescriptor Garage => Create(0xF011);
    /// <summary>Material glyph U+F28D.</summary>
    public IconDescriptor GarageCheck => Create(0xF28D);
    /// <summary>Material glyph U+E714.</summary>
    public IconDescriptor GarageDoor => Create(0xE714);
    /// <summary>Material glyph U+FFF77.</summary>
    public IconDescriptor GarageDoorOpen => Create(0xFFF77);
    /// <summary>Material glyph U+E82D.</summary>
    public IconDescriptor GarageHome => Create(0xE82D);
    /// <summary>Material glyph U+F28C.</summary>
    public IconDescriptor GarageMoney => Create(0xF28C);
    /// <summary>Material glyph U+F8A9.</summary>
    public IconDescriptor GardenCart => Create(0xF8A9);
    /// <summary>Material glyph U+EC19.</summary>
    public IconDescriptor GasMeter => Create(0xEC19);
    /// <summary>Material glyph U+E0F1.</summary>
    public IconDescriptor Gastroenterology => Create(0xE0F1);
    /// <summary>Material glyph U+E277.</summary>
    public IconDescriptor Gate => Create(0xE277);
    /// <summary>Material glyph U+E90E.</summary>
    public IconDescriptor Gavel => Create(0xE90E);
    /// <summary>Material glyph U+E6DE.</summary>
    public IconDescriptor GeneralDevice => Create(0xE6DE);
    /// <summary>Material glyph U+E749.</summary>
    public IconDescriptor GeneratingTokens => Create(0xE749);
    /// <summary>Material glyph U+E0F3.</summary>
    public IconDescriptor Genetics => Create(0xE0F3);
    /// <summary>Material glyph U+E6EE.</summary>
    public IconDescriptor Genres => Create(0xE6EE);
    /// <summary>Material glyph U+E155.</summary>
    public IconDescriptor Gesture => Create(0xE155);
    /// <summary>Material glyph U+F657.</summary>
    public IconDescriptor GestureSelect => Create(0xF657);
    /// <summary>Material glyph U+E908.</summary>
    public IconDescriptor Gif => Create(0xE908);
    /// <summary>Material glyph U+F40E.</summary>
    public IconDescriptor Gif2 => Create(0xF40E);
    /// <summary>Material glyph U+E7A3.</summary>
    public IconDescriptor GifBox => Create(0xE7A3);
    /// <summary>Material glyph U+EB68.</summary>
    public IconDescriptor Girl => Create(0xEB68);
    /// <summary>Material glyph U+E58B.</summary>
    public IconDescriptor Gite => Create(0xE58B);
    /// <summary>Material glyph U+F6E3.</summary>
    public IconDescriptor GlassCup => Create(0xF6E3);
    /// <summary>Material glyph U+E64C.</summary>
    public IconDescriptor Globe => Create(0xE64C);
    /// <summary>Material glyph U+FFFB7.</summary>
    public IconDescriptor Globe2Cancel => Create(0xFFFB7);
    /// <summary>Material glyph U+FFFB6.</summary>
    public IconDescriptor Globe2Question => Create(0xFFFB6);
    /// <summary>Material glyph U+F799.</summary>
    public IconDescriptor GlobeAsia => Create(0xF799);
    /// <summary>Material glyph U+F3C9.</summary>
    public IconDescriptor GlobeBook => Create(0xF3C9);
    /// <summary>Material glyph U+FFED1.</summary>
    public IconDescriptor GlobeClock => Create(0xFFED1);
    /// <summary>Material glyph U+F35D.</summary>
    public IconDescriptor GlobeLocationPin => Create(0xF35D);
    /// <summary>Material glyph U+F798.</summary>
    public IconDescriptor GlobeUk => Create(0xF798);
    /// <summary>Material glyph U+E4A0.</summary>
    public IconDescriptor Glucose => Create(0xE4A0);
    /// <summary>Material glyph U+F8A3.</summary>
    public IconDescriptor Glyphs => Create(0xF8A3);
    /// <summary>Material glyph U+F71D.</summary>
    public IconDescriptor GoToLine => Create(0xF71D);
    /// <summary>Material glyph U+EB45.</summary>
    public IconDescriptor GolfCourse => Create(0xEB45);
    /// <summary>Material glyph U+F476.</summary>
    public IconDescriptor GondolaLift => Create(0xF476);
    /// <summary>Material glyph U+E715.</summary>
    public IconDescriptor GoogleHomeDevices => Create(0xE715);
    /// <summary>Material glyph U+F5DB.</summary>
    public IconDescriptor GoogleTvRemote => Create(0xF5DB);
    /// <summary>Material glyph U+F579.</summary>
    public IconDescriptor GoogleWifi => Create(0xF579);
    /// <summary>Material glyph U+F012.</summary>
    public IconDescriptor GppBad => Create(0xF012);
    /// <summary>Material glyph U+F013.</summary>
    public IconDescriptor GppGood => Create(0xF013);
    /// <summary>Material glyph U+F014.</summary>
    public IconDescriptor GppMaybe => Create(0xF014);
    /// <summary>Material glyph U+E55C.</summary>
    public IconDescriptor GpsFixed => Create(0xE55C);
    /// <summary>Material glyph U+E1B7.</summary>
    public IconDescriptor GpsNotFixed => Create(0xE1B7);
    /// <summary>Material glyph U+E1B6.</summary>
    public IconDescriptor GpsOff => Create(0xE1B6);
    /// <summary>Material glyph U+F09A.</summary>
    public IconDescriptor Grade => Create(0xF09A);
    /// <summary>Material glyph U+E3E9.</summary>
    public IconDescriptor Gradient => Create(0xE3E9);
    /// <summary>Material glyph U+EA4F.</summary>
    public IconDescriptor Grading => Create(0xEA4F);
    /// <summary>Material glyph U+E3EA.</summary>
    public IconDescriptor Grain => Create(0xE3EA);
    /// <summary>Material glyph U+F3A0.</summary>
    public IconDescriptor Graph1 => Create(0xF3A0);
    /// <summary>Material glyph U+F39F.</summary>
    public IconDescriptor Graph2 => Create(0xF39F);
    /// <summary>Material glyph U+F39E.</summary>
    public IconDescriptor Graph3 => Create(0xF39E);
    /// <summary>Material glyph U+F39D.</summary>
    public IconDescriptor Graph4 => Create(0xF39D);
    /// <summary>Material glyph U+F39C.</summary>
    public IconDescriptor Graph5 => Create(0xF39C);
    /// <summary>Material glyph U+F39B.</summary>
    public IconDescriptor Graph6 => Create(0xF39B);
    /// <summary>Material glyph U+F346.</summary>
    public IconDescriptor Graph7 => Create(0xF346);
    /// <summary>Material glyph U+FFFEC.</summary>
    public IconDescriptor Graph8 => Create(0xFFFEC);
    /// <summary>Material glyph U+E1B8.</summary>
    public IconDescriptor GraphicEq => Create(0xE1B8);
    /// <summary>Material glyph U+FFF98.</summary>
    public IconDescriptor GraphicEqOff => Create(0xFFF98);
    /// <summary>Material glyph U+F205.</summary>
    public IconDescriptor Grass => Create(0xF205);
    /// <summary>Material glyph U+F015.</summary>
    public IconDescriptor Grid3X3 => Create(0xF015);
    /// <summary>Material glyph U+F67C.</summary>
    public IconDescriptor Grid3X3Off => Create(0xF67C);
    /// <summary>Material glyph U+F016.</summary>
    public IconDescriptor Grid4X4 => Create(0xF016);
    /// <summary>Material glyph U+F017.</summary>
    public IconDescriptor GridGoldenratio => Create(0xF017);
    /// <summary>Material glyph U+F76F.</summary>
    public IconDescriptor GridGuides => Create(0xF76F);
    /// <summary>Material glyph U+FFF8D.</summary>
    public IconDescriptor GridLayoutSide => Create(0xFFF8D);
    /// <summary>Material glyph U+E3EB.</summary>
    public IconDescriptor GridOff => Create(0xE3EB);
    /// <summary>Material glyph U+E3EC.</summary>
    public IconDescriptor GridOn => Create(0xE3EC);
    /// <summary>Material glyph U+E9B0.</summary>
    public IconDescriptor GridView => Create(0xE9B0);
    /// <summary>Material glyph U+EF97.</summary>
    public IconDescriptor Grocery => Create(0xEF97);
    /// <summary>Material glyph U+EA21.</summary>
    public IconDescriptor Group => Create(0xEA21);
    /// <summary>Material glyph U+E7F0.</summary>
    public IconDescriptor GroupAdd => Create(0xE7F0);
    /// <summary>Material glyph U+FFEA1.</summary>
    public IconDescriptor GroupEye => Create(0xFFEA1);
    /// <summary>Material glyph U+E747.</summary>
    public IconDescriptor GroupOff => Create(0xE747);
    /// <summary>Material glyph U+E7AD.</summary>
    public IconDescriptor GroupRemove => Create(0xE7AD);
    /// <summary>Material glyph U+F3CE.</summary>
    public IconDescriptor GroupSearch => Create(0xF3CE);
    /// <summary>Material glyph U+E886.</summary>
    public IconDescriptor GroupWork => Create(0xE886);
    /// <summary>Material glyph U+F211.</summary>
    public IconDescriptor GroupedBarChart => Create(0xF211);
    /// <summary>Material glyph U+F233.</summary>
    public IconDescriptor Groups => Create(0xF233);
    /// <summary>Material glyph U+F8DF.</summary>
    public IconDescriptor Groups2 => Create(0xF8DF);
    /// <summary>Material glyph U+F8E0.</summary>
    public IconDescriptor Groups3 => Create(0xF8E0);
    /// <summary>Material glyph U+F4C1.</summary>
    public IconDescriptor Guardian => Create(0xF4C1);
    /// <summary>Material glyph U+E0F4.</summary>
    public IconDescriptor Gynecology => Create(0xE0F4);
    /// <summary>Material glyph U+F018.</summary>
    public IconDescriptor HMobiledata => Create(0xF018);
    /// <summary>Material glyph U+F7E0.</summary>
    public IconDescriptor HMobiledataBadge => Create(0xF7E0);
    /// <summary>Material glyph U+F019.</summary>
    public IconDescriptor HPlusMobiledata => Create(0xF019);
    /// <summary>Material glyph U+F7DF.</summary>
    public IconDescriptor HPlusMobiledataBadge => Create(0xF7DF);
    /// <summary>Material glyph U+E9B1.</summary>
    public IconDescriptor Hail => Create(0xE9B1);
    /// <summary>Material glyph U+E6F8.</summary>
    public IconDescriptor Hallway => Create(0xE6F8);
    /// <summary>Material glyph U+F23F.</summary>
    public IconDescriptor HanamiDango => Create(0xF23F);
    /// <summary>Material glyph U+F894.</summary>
    public IconDescriptor HandBones => Create(0xF894);
    /// <summary>Material glyph U+EF9C.</summary>
    public IconDescriptor HandGesture => Create(0xEF9C);
    /// <summary>Material glyph U+F3F3.</summary>
    public IconDescriptor HandGestureOff => Create(0xF3F3);
    /// <summary>Material glyph U+F294.</summary>
    public IconDescriptor HandMeal => Create(0xF294);
    /// <summary>Material glyph U+F293.</summary>
    public IconDescriptor HandPackage => Create(0xF293);
    /// <summary>Material glyph U+F4C6.</summary>
    public IconDescriptor HandheldController => Create(0xF4C6);
    /// <summary>Material glyph U+EBCB.</summary>
    public IconDescriptor Handshake => Create(0xEBCB);
    /// <summary>Material glyph U+EB02.</summary>
    public IconDescriptor HandwritingRecognition => Create(0xEB02);
    /// <summary>Material glyph U+F10B.</summary>
    public IconDescriptor Handyman => Create(0xF10B);
    /// <summary>Material glyph U+E0C1.</summary>
    public IconDescriptor HangoutVideo => Create(0xE0C1);
    /// <summary>Material glyph U+E0C2.</summary>
    public IconDescriptor HangoutVideoOff => Create(0xE0C2);
    /// <summary>Material glyph U+F3DA.</summary>
    public IconDescriptor HardDisk => Create(0xF3DA);
    /// <summary>Material glyph U+F80E.</summary>
    public IconDescriptor HardDrive => Create(0xF80E);
    /// <summary>Material glyph U+F7A4.</summary>
    public IconDescriptor HardDrive2 => Create(0xF7A4);
    /// <summary>Material glyph U+EA59.</summary>
    public IconDescriptor Hardware => Create(0xEA59);
    /// <summary>Material glyph U+E052.</summary>
    public IconDescriptor Hd => Create(0xE052);
    /// <summary>Material glyph U+F01A.</summary>
    public IconDescriptor HdrAuto => Create(0xF01A);
    /// <summary>Material glyph U+F01B.</summary>
    public IconDescriptor HdrAutoSelect => Create(0xF01B);
    /// <summary>Material glyph U+EF51.</summary>
    public IconDescriptor HdrEnhancedSelect => Create(0xEF51);
    /// <summary>Material glyph U+E3ED.</summary>
    public IconDescriptor HdrOff => Create(0xE3ED);
    /// <summary>Material glyph U+F01C.</summary>
    public IconDescriptor HdrOffSelect => Create(0xF01C);
    /// <summary>Material glyph U+E3EE.</summary>
    public IconDescriptor HdrOn => Create(0xE3EE);
    /// <summary>Material glyph U+F01D.</summary>
    public IconDescriptor HdrOnSelect => Create(0xF01D);
    /// <summary>Material glyph U+F01E.</summary>
    public IconDescriptor HdrPlus => Create(0xF01E);
    /// <summary>Material glyph U+E3EF.</summary>
    public IconDescriptor HdrPlusOff => Create(0xE3EF);
    /// <summary>Material glyph U+E3F1.</summary>
    public IconDescriptor HdrStrong => Create(0xE3F1);
    /// <summary>Material glyph U+E3F2.</summary>
    public IconDescriptor HdrWeak => Create(0xE3F2);
    /// <summary>Material glyph U+F4C5.</summary>
    public IconDescriptor HeadMountedDevice => Create(0xF4C5);
    /// <summary>Material glyph U+F01F.</summary>
    public IconDescriptor Headphones => Create(0xF01F);
    /// <summary>Material glyph U+F020.</summary>
    public IconDescriptor HeadphonesBattery => Create(0xF020);
    /// <summary>Material glyph U+E311.</summary>
    public IconDescriptor HeadsetMic => Create(0xE311);
    /// <summary>Material glyph U+E33A.</summary>
    public IconDescriptor HeadsetOff => Create(0xE33A);
    /// <summary>Material glyph U+E3F3.</summary>
    public IconDescriptor Healing => Create(0xE3F3);
    /// <summary>Material glyph U+EF9D.</summary>
    public IconDescriptor HealthAndBeauty => Create(0xEF9D);
    /// <summary>Material glyph U+E1D5.</summary>
    public IconDescriptor HealthAndSafety => Create(0xE1D5);
    /// <summary>Material glyph U+F2C3.</summary>
    public IconDescriptor HealthCross => Create(0xF2C3);
    /// <summary>Material glyph U+F6E2.</summary>
    public IconDescriptor HealthMetrics => Create(0xF6E2);
    /// <summary>Material glyph U+F76E.</summary>
    public IconDescriptor HeapSnapshotLarge => Create(0xF76E);
    /// <summary>Material glyph U+F76D.</summary>
    public IconDescriptor HeapSnapshotMultiple => Create(0xF76D);
    /// <summary>Material glyph U+F76C.</summary>
    public IconDescriptor HeapSnapshotThumbnail => Create(0xF76C);
    /// <summary>Material glyph U+E023.</summary>
    public IconDescriptor Hearing => Create(0xE023);
    /// <summary>Material glyph U+F464.</summary>
    public IconDescriptor HearingAid => Create(0xF464);
    /// <summary>Material glyph U+F3B0.</summary>
    public IconDescriptor HearingAidDisabled => Create(0xF3B0);
    /// <summary>Material glyph U+F2EC.</summary>
    public IconDescriptor HearingAidDisabledLeft => Create(0xF2EC);
    /// <summary>Material glyph U+F2ED.</summary>
    public IconDescriptor HearingAidLeft => Create(0xF2ED);
    /// <summary>Material glyph U+F104.</summary>
    public IconDescriptor HearingDisabled => Create(0xF104);
    /// <summary>Material glyph U+EAC2.</summary>
    public IconDescriptor HeartBroken => Create(0xEAC2);
    /// <summary>Material glyph U+F60A.</summary>
    public IconDescriptor HeartCheck => Create(0xF60A);
    /// <summary>Material glyph U+F883.</summary>
    public IconDescriptor HeartMinus => Create(0xF883);
    /// <summary>Material glyph U+F884.</summary>
    public IconDescriptor HeartPlus => Create(0xF884);
    /// <summary>Material glyph U+F292.</summary>
    public IconDescriptor HeartSmile => Create(0xF292);
    /// <summary>Material glyph U+F537.</summary>
    public IconDescriptor Heat => Create(0xF537);
    /// <summary>Material glyph U+EC18.</summary>
    public IconDescriptor HeatPump => Create(0xEC18);
    /// <summary>Material glyph U+E27E.</summary>
    public IconDescriptor HeatPumpBalance => Create(0xE27E);
    /// <summary>Material glyph U+EA16.</summary>
    public IconDescriptor Height => Create(0xEA16);
    /// <summary>Material glyph U+F60C.</summary>
    public IconDescriptor Helicopter => Create(0xF60C);
    /// <summary>Material glyph U+E8FD.</summary>
    public IconDescriptor Help => Create(0xE8FD);
    /// <summary>Material glyph U+F1C0.</summary>
    public IconDescriptor HelpCenter => Create(0xF1C0);
    /// <summary>Material glyph U+F810.</summary>
    public IconDescriptor HelpClinic => Create(0xF810);
    /// <summary>Material glyph U+E0F6.</summary>
    public IconDescriptor Hematology => Create(0xE0F6);
    /// <summary>Material glyph U+F021.</summary>
    public IconDescriptor Hevc => Create(0xF021);
    /// <summary>Material glyph U+EB39.</summary>
    public IconDescriptor Hexagon => Create(0xEB39);
    /// <summary>Material glyph U+EF9E.</summary>
    public IconDescriptor Hide => Create(0xEF9E);
    /// <summary>Material glyph U+F022.</summary>
    public IconDescriptor HideImage => Create(0xF022);
    /// <summary>Material glyph U+F023.</summary>
    public IconDescriptor HideSource => Create(0xF023);
    /// <summary>Material glyph U+F29A.</summary>
    public IconDescriptor HighChair => Create(0xF29A);
    /// <summary>Material glyph U+F79C.</summary>
    public IconDescriptor HighDensity => Create(0xF79C);
    /// <summary>Material glyph U+E024.</summary>
    public IconDescriptor HighQuality => Create(0xE024);
    /// <summary>Material glyph U+FFED6.</summary>
    public IconDescriptor HighQualityOff => Create(0xFFED6);
    /// <summary>Material glyph U+F54B.</summary>
    public IconDescriptor HighRes => Create(0xF54B);
    /// <summary>Material glyph U+E25F.</summary>
    public IconDescriptor Highlight => Create(0xE25F);
    /// <summary>Material glyph U+EF52.</summary>
    public IconDescriptor HighlightAlt => Create(0xEF52);
    /// <summary>Material glyph U+F510.</summary>
    public IconDescriptor HighlightKeyboardFocus => Create(0xF510);
    /// <summary>Material glyph U+F511.</summary>
    public IconDescriptor HighlightMouseCursor => Create(0xF511);
    /// <summary>Material glyph U+F512.</summary>
    public IconDescriptor HighlightTextCursor => Create(0xF512);
    /// <summary>Material glyph U+F76B.</summary>
    public IconDescriptor HighlighterSize1 => Create(0xF76B);
    /// <summary>Material glyph U+F76A.</summary>
    public IconDescriptor HighlighterSize2 => Create(0xF76A);
    /// <summary>Material glyph U+F769.</summary>
    public IconDescriptor HighlighterSize3 => Create(0xF769);
    /// <summary>Material glyph U+F768.</summary>
    public IconDescriptor HighlighterSize4 => Create(0xF768);
    /// <summary>Material glyph U+F767.</summary>
    public IconDescriptor HighlighterSize5 => Create(0xF767);
    /// <summary>Material glyph U+E50A.</summary>
    public IconDescriptor Hiking => Create(0xE50A);
    /// <summary>Material glyph U+F3E6.</summary>
    public IconDescriptor History2 => Create(0xF3E6);
    /// <summary>Material glyph U+EA3E.</summary>
    public IconDescriptor HistoryEdu => Create(0xEA3E);
    /// <summary>Material glyph U+F4DA.</summary>
    public IconDescriptor HistoryOff => Create(0xF4DA);
    /// <summary>Material glyph U+F17D.</summary>
    public IconDescriptor HistoryToggleOff => Create(0xF17D);
    /// <summary>Material glyph U+EAA6.</summary>
    public IconDescriptor Hive => Create(0xEAA6);
    /// <summary>Material glyph U+EB8A.</summary>
    public IconDescriptor Hls => Create(0xEB8A);
    /// <summary>Material glyph U+EB8C.</summary>
    public IconDescriptor HlsOff => Create(0xEB8C);
    /// <summary>Material glyph U+E58A.</summary>
    public IconDescriptor HolidayVillage => Create(0xE58A);
    /// <summary>Material glyph U+E9B2.</summary>
    public IconDescriptor Home => Create(0xE9B2);
    /// <summary>Material glyph U+EF9F.</summary>
    public IconDescriptor HomeAndGarden => Create(0xEF9F);
    /// <summary>Material glyph U+E295.</summary>
    public IconDescriptor HomeAppLogo => Create(0xE295);
    /// <summary>Material glyph U+E4B9.</summary>
    public IconDescriptor HomeHealth => Create(0xE4B9);
    /// <summary>Material glyph U+EFA0.</summary>
    public IconDescriptor HomeImprovementAndTools => Create(0xEFA0);
    /// <summary>Material glyph U+E283.</summary>
    public IconDescriptor HomeIotDevice => Create(0xE283);
    /// <summary>Material glyph U+F024.</summary>
    public IconDescriptor HomeMax => Create(0xF024);
    /// <summary>Material glyph U+E849.</summary>
    public IconDescriptor HomeMaxDots => Create(0xE849);
    /// <summary>Material glyph U+F025.</summary>
    public IconDescriptor HomeMini => Create(0xF025);
    /// <summary>Material glyph U+F14D.</summary>
    public IconDescriptor HomePin => Create(0xF14D);
    /// <summary>Material glyph U+F100.</summary>
    public IconDescriptor HomeRepairService => Create(0xF100);
    /// <summary>Material glyph U+F11C.</summary>
    public IconDescriptor HomeSpeaker => Create(0xF11C);
    /// <summary>Material glyph U+F86C.</summary>
    public IconDescriptor HomeStorage => Create(0xF86C);
    /// <summary>Material glyph U+FFF7E.</summary>
    public IconDescriptor HomeStorageGear => Create(0xFFF7E);
    /// <summary>Material glyph U+F030.</summary>
    public IconDescriptor HomeWork => Create(0xF030);
    /// <summary>Material glyph U+FFF9C.</summary>
    public IconDescriptor HorizontalAlignCenter => Create(0xFFF9C);
    /// <summary>Material glyph U+FFF9B.</summary>
    public IconDescriptor HorizontalAlignLeft => Create(0xFFF9B);
    /// <summary>Material glyph U+FFF9A.</summary>
    public IconDescriptor HorizontalAlignRight => Create(0xFFF9A);
    /// <summary>Material glyph U+E014.</summary>
    public IconDescriptor HorizontalDistribute => Create(0xE014);
    /// <summary>Material glyph U+F108.</summary>
    public IconDescriptor HorizontalRule => Create(0xF108);
    /// <summary>Material glyph U+E947.</summary>
    public IconDescriptor HorizontalSplit => Create(0xE947);
    /// <summary>Material glyph U+F3D9.</summary>
    public IconDescriptor Host => Create(0xF3D9);
    /// <summary>Material glyph U+EB46.</summary>
    public IconDescriptor HotTub => Create(0xEB46);
    /// <summary>Material glyph U+E549.</summary>
    public IconDescriptor Hotel => Create(0xE549);
    /// <summary>Material glyph U+E743.</summary>
    public IconDescriptor HotelClass => Create(0xE743);
    /// <summary>Material glyph U+EBFF.</summary>
    public IconDescriptor Hourglass => Create(0xEBFF);
    /// <summary>Material glyph U+F37E.</summary>
    public IconDescriptor HourglassArrowDown => Create(0xF37E);
    /// <summary>Material glyph U+F37D.</summary>
    public IconDescriptor HourglassArrowUp => Create(0xF37D);
    /// <summary>Material glyph U+EA5C.</summary>
    public IconDescriptor HourglassBottom => Create(0xEA5C);
    /// <summary>Material glyph U+FFFED.</summary>
    public IconDescriptor HourglassCheck => Create(0xFFFED);
    /// <summary>Material glyph U+EF53.</summary>
    public IconDescriptor HourglassDisabled => Create(0xEF53);
    /// <summary>Material glyph U+E88B.</summary>
    public IconDescriptor HourglassEmpty => Create(0xE88B);
    /// <summary>Material glyph U+E88C.</summary>
    public IconDescriptor HourglassFull => Create(0xE88C);
    /// <summary>Material glyph U+F38C.</summary>
    public IconDescriptor HourglassPause => Create(0xF38C);
    /// <summary>Material glyph U+EA5B.</summary>
    public IconDescriptor HourglassTop => Create(0xEA5B);
    /// <summary>Material glyph U+EA44.</summary>
    public IconDescriptor House => Create(0xEA44);
    /// <summary>Material glyph U+F202.</summary>
    public IconDescriptor HouseSiding => Create(0xF202);
    /// <summary>Material glyph U+E786.</summary>
    public IconDescriptor HouseWithShield => Create(0xE786);
    /// <summary>Material glyph U+E584.</summary>
    public IconDescriptor Houseboat => Create(0xE584);
    /// <summary>Material glyph U+EFA1.</summary>
    public IconDescriptor HouseholdSupplies => Create(0xEFA1);
    /// <summary>Material glyph U+F475.</summary>
    public IconDescriptor Hov => Create(0xF475);
    /// <summary>Material glyph U+E174.</summary>
    public IconDescriptor HowToReg => Create(0xE174);
    /// <summary>Material glyph U+E175.</summary>
    public IconDescriptor HowToVote => Create(0xE175);
    /// <summary>Material glyph U+F6BA.</summary>
    public IconDescriptor HrResting => Create(0xF6BA);
    /// <summary>Material glyph U+EB7E.</summary>
    public IconDescriptor Html => Create(0xEB7E);
    /// <summary>Material glyph U+E902.</summary>
    public IconDescriptor Http => Create(0xE902);
    /// <summary>Material glyph U+E899.</summary>
    public IconDescriptor Https => Create(0xE899);
    /// <summary>Material glyph U+E9F4.</summary>
    public IconDescriptor Hub => Create(0xE9F4);
    /// <summary>Material glyph U+F895.</summary>
    public IconDescriptor Humerus => Create(0xF895);
    /// <summary>Material glyph U+F896.</summary>
    public IconDescriptor HumerusAlt => Create(0xF896);
    /// <summary>Material glyph U+F163.</summary>
    public IconDescriptor HumidityHigh => Create(0xF163);
    /// <summary>Material glyph U+F558.</summary>
    public IconDescriptor HumidityIndoor => Create(0xF558);
    /// <summary>Material glyph U+F164.</summary>
    public IconDescriptor HumidityLow => Create(0xF164);
    /// <summary>Material glyph U+F165.</summary>
    public IconDescriptor HumidityMid => Create(0xF165);
    /// <summary>Material glyph U+F87E.</summary>
    public IconDescriptor HumidityPercentage => Create(0xF87E);
    /// <summary>Material glyph U+F10E.</summary>
    public IconDescriptor Hvac => Create(0xF10E);
    /// <summary>Material glyph U+F332.</summary>
    public IconDescriptor HvacMaxDefrost => Create(0xF332);
    /// <summary>Material glyph U+E50B.</summary>
    public IconDescriptor IceSkating => Create(0xE50B);
    /// <summary>Material glyph U+EA69.</summary>
    public IconDescriptor Icecream => Create(0xEA69);
    /// <summary>Material glyph U+F4CA.</summary>
    public IconDescriptor IdCard => Create(0xF4CA);
    /// <summary>Material glyph U+FFEEA.</summary>
    public IconDescriptor IdCard2 => Create(0xFFEEA);
    /// <summary>Material glyph U+E2DD.</summary>
    public IconDescriptor IdentityAwareProxy => Create(0xE2DD);
    /// <summary>Material glyph U+EBB7.</summary>
    public IconDescriptor IdentityPlatform => Create(0xEBB7);
    /// <summary>Material glyph U+E025.</summary>
    public IconDescriptor Ifl => Create(0xE025);
    /// <summary>Material glyph U+F71B.</summary>
    public IconDescriptor Iframe => Create(0xF71B);
    /// <summary>Material glyph U+F71C.</summary>
    public IconDescriptor IframeOff => Create(0xF71C);
    /// <summary>Material glyph U+F317.</summary>
    public IconDescriptor ImageArrowUp => Create(0xF317);
    /// <summary>Material glyph U+E6A6.</summary>
    public IconDescriptor ImageAspectRatio => Create(0xE6A6);
    /// <summary>Material glyph U+F247.</summary>
    public IconDescriptor ImageInset => Create(0xF247);
    /// <summary>Material glyph U+F116.</summary>
    public IconDescriptor ImageNotSupported => Create(0xF116);
    /// <summary>Material glyph U+E43F.</summary>
    public IconDescriptor ImageSearch => Create(0xE43F);
    /// <summary>Material glyph U+E9B4.</summary>
    public IconDescriptor ImagesearchRoller => Create(0xE9B4);
    /// <summary>Material glyph U+EFA2.</summary>
    public IconDescriptor Imagesmode => Create(0xEFA2);
    /// <summary>Material glyph U+E0FB.</summary>
    public IconDescriptor Immunology => Create(0xE0FB);
    /// <summary>Material glyph U+E0E0.</summary>
    public IconDescriptor ImportContacts => Create(0xE0E0);
    /// <summary>Material glyph U+E8D5.</summary>
    public IconDescriptor ImportExport => Create(0xE8D5);
    /// <summary>Material glyph U+E912.</summary>
    public IconDescriptor ImportantDevices => Create(0xE912);
    /// <summary>Material glyph U+E833.</summary>
    public IconDescriptor InHomeMode => Create(0xE833);
    /// <summary>Material glyph U+E0FC.</summary>
    public IconDescriptor InactiveOrder => Create(0xE0FC);
    /// <summary>Material glyph U+E156.</summary>
    public IconDescriptor Inbox => Create(0xE156);
    /// <summary>Material glyph U+F859.</summary>
    public IconDescriptor InboxCustomize => Create(0xF859);
    /// <summary>Material glyph U+F399.</summary>
    public IconDescriptor InboxText => Create(0xF399);
    /// <summary>Material glyph U+F360.</summary>
    public IconDescriptor InboxTextAsterisk => Create(0xF360);
    /// <summary>Material glyph U+F35E.</summary>
    public IconDescriptor InboxTextPerson => Create(0xF35E);
    /// <summary>Material glyph U+F35C.</summary>
    public IconDescriptor InboxTextShare => Create(0xF35C);
    /// <summary>Material glyph U+E79B.</summary>
    public IconDescriptor IncompleteCircle => Create(0xE79B);
    /// <summary>Material glyph U+E909.</summary>
    public IconDescriptor IndeterminateCheckBox => Create(0xE909);
    /// <summary>Material glyph U+F56D.</summary>
    public IconDescriptor IndeterminateQuestionBox => Create(0xF56D);
    /// <summary>Material glyph U+E88E.</summary>
    public IconDescriptor Info => Create(0xE88E);
    /// <summary>Material glyph U+F59B.</summary>
    public IconDescriptor InfoI => Create(0xF59B);
    /// <summary>Material glyph U+F87C.</summary>
    public IconDescriptor Infrared => Create(0xF87C);
    /// <summary>Material glyph U+E6D0.</summary>
    public IconDescriptor InkEraser => Create(0xE6D0);
    /// <summary>Material glyph U+E7E3.</summary>
    public IconDescriptor InkEraserOff => Create(0xE7E3);
    /// <summary>Material glyph U+E6D1.</summary>
    public IconDescriptor InkHighlighter => Create(0xE6D1);
    /// <summary>Material glyph U+F524.</summary>
    public IconDescriptor InkHighlighterMove => Create(0xF524);
    /// <summary>Material glyph U+FFF14.</summary>
    public IconDescriptor InkHighlighterOff => Create(0xFFF14);
    /// <summary>Material glyph U+E6D2.</summary>
    public IconDescriptor InkMarker => Create(0xE6D2);
    /// <summary>Material glyph U+E6D3.</summary>
    public IconDescriptor InkPen => Create(0xE6D3);
    /// <summary>Material glyph U+E0FE.</summary>
    public IconDescriptor Inpatient => Create(0xE0FE);
    /// <summary>Material glyph U+E890.</summary>
    public IconDescriptor Input => Create(0xE890);
    /// <summary>Material glyph U+F71A.</summary>
    public IconDescriptor InputCircle => Create(0xF71A);
    /// <summary>Material glyph U+E250.</summary>
    public IconDescriptor InsertLink => Create(0xE250);
    /// <summary>Material glyph U+EACA.</summary>
    public IconDescriptor InsertPageBreak => Create(0xEACA);
    /// <summary>Material glyph U+F827.</summary>
    public IconDescriptor InsertText => Create(0xF827);
    /// <summary>Material glyph U+F092.</summary>
    public IconDescriptor Insights => Create(0xF092);
    /// <summary>Material glyph U+EB71.</summary>
    public IconDescriptor InstallDesktop => Create(0xEB71);
    /// <summary>Material glyph U+E026.</summary>
    public IconDescriptor InstantMix => Create(0xE026);
    /// <summary>Material glyph U+EF54.</summary>
    public IconDescriptor IntegrationInstructions => Create(0xEF54);
    /// <summary>Material glyph U+F7FF.</summary>
    public IconDescriptor InteractiveSpace => Create(0xF7FF);
    /// <summary>Material glyph U+E7C8.</summary>
    public IconDescriptor Interests => Create(0xE7C8);
    /// <summary>Material glyph U+E83B.</summary>
    public IconDescriptor InterpreterMode => Create(0xE83B);
    /// <summary>Material glyph U+E179.</summary>
    public IconDescriptor Inventory => Create(0xE179);
    /// <summary>Material glyph U+E1A1.</summary>
    public IconDescriptor Inventory2 => Create(0xE1A1);
    /// <summary>Material glyph U+E891.</summary>
    public IconDescriptor InvertColors => Create(0xE891);
    /// <summary>Material glyph U+E0C4.</summary>
    public IconDescriptor InvertColorsOff => Create(0xE0C4);
    /// <summary>Material glyph U+E027.</summary>
    public IconDescriptor Ios => Create(0xE027);
    /// <summary>Material glyph U+E6B8.</summary>
    public IconDescriptor IosShare => Create(0xE6B8);
    /// <summary>Material glyph U+E583.</summary>
    public IconDescriptor Iron => Create(0xE583);
    /// <summary>Material glyph U+E9B5.</summary>
    public IconDescriptor JamboardKiosk => Create(0xE9B5);
    /// <summary>Material glyph U+F284.</summary>
    public IconDescriptor JapaneseCurry => Create(0xF284);
    /// <summary>Material glyph U+F283.</summary>
    public IconDescriptor JapaneseFlag => Create(0xF283);
    /// <summary>Material glyph U+EB7C.</summary>
    public IconDescriptor Javascript => Create(0xEB7C);
    /// <summary>Material glyph U+FFEDB.</summary>
    public IconDescriptor Jewelry => Create(0xFFEDB);
    /// <summary>Material glyph U+F84F.</summary>
    public IconDescriptor Join => Create(0xF84F);
    /// <summary>Material glyph U+EAF4.</summary>
    public IconDescriptor JoinInner => Create(0xEAF4);
    /// <summary>Material glyph U+EAF2.</summary>
    public IconDescriptor JoinLeft => Create(0xEAF2);
    /// <summary>Material glyph U+EAEA.</summary>
    public IconDescriptor JoinRight => Create(0xEAEA);
    /// <summary>Material glyph U+F5EE.</summary>
    public IconDescriptor Joystick => Create(0xF5EE);
    /// <summary>Material glyph U+F719.</summary>
    public IconDescriptor JumpToElement => Create(0xF719);
    /// <summary>Material glyph U+F23E.</summary>
    public IconDescriptor KanjiAlcohol => Create(0xF23E);
    /// <summary>Material glyph U+E50C.</summary>
    public IconDescriptor Kayaking => Create(0xE50C);
    /// <summary>Material glyph U+E842.</summary>
    public IconDescriptor KebabDining => Create(0xE842);
    /// <summary>Material glyph U+F027.</summary>
    public IconDescriptor Keep => Create(0xF027);
    /// <summary>Material glyph U+E6F9.</summary>
    public IconDescriptor KeepOff => Create(0xE6F9);
    /// <summary>Material glyph U+F56F.</summary>
    public IconDescriptor KeepPublic => Create(0xF56F);
    /// <summary>Material glyph U+E2B9.</summary>
    public IconDescriptor Kettle => Create(0xE2B9);
    /// <summary>Material glyph U+E73C.</summary>
    public IconDescriptor Key => Create(0xE73C);
    /// <summary>Material glyph U+EB84.</summary>
    public IconDescriptor KeyOff => Create(0xEB84);
    /// <summary>Material glyph U+F51A.</summary>
    public IconDescriptor KeyVertical => Create(0xF51A);
    /// <summary>Material glyph U+F199.</summary>
    public IconDescriptor KeyVisualizer => Create(0xF199);
    /// <summary>Material glyph U+E312.</summary>
    public IconDescriptor Keyboard => Create(0xE312);
    /// <summary>Material glyph U+F028.</summary>
    public IconDescriptor KeyboardAlt => Create(0xF028);
    /// <summary>Material glyph U+E313.</summary>
    public IconDescriptor KeyboardArrowDown => Create(0xE313);
    /// <summary>Material glyph U+E314.</summary>
    public IconDescriptor KeyboardArrowLeft => Create(0xE314);
    /// <summary>Material glyph U+E315.</summary>
    public IconDescriptor KeyboardArrowRight => Create(0xE315);
    /// <summary>Material glyph U+E316.</summary>
    public IconDescriptor KeyboardArrowUp => Create(0xE316);
    /// <summary>Material glyph U+E317.</summary>
    public IconDescriptor KeyboardBackspace => Create(0xE317);
    /// <summary>Material glyph U+E318.</summary>
    public IconDescriptor KeyboardCapslock => Create(0xE318);
    /// <summary>Material glyph U+F7DE.</summary>
    public IconDescriptor KeyboardCapslockBadge => Create(0xF7DE);
    /// <summary>Material glyph U+EAE7.</summary>
    public IconDescriptor KeyboardCommandKey => Create(0xEAE7);
    /// <summary>Material glyph U+EAE6.</summary>
    public IconDescriptor KeyboardControlKey => Create(0xEAE6);
    /// <summary>Material glyph U+EAD0.</summary>
    public IconDescriptor KeyboardDoubleArrowDown => Create(0xEAD0);
    /// <summary>Material glyph U+EAC3.</summary>
    public IconDescriptor KeyboardDoubleArrowLeft => Create(0xEAC3);
    /// <summary>Material glyph U+EAC9.</summary>
    public IconDescriptor KeyboardDoubleArrowRight => Create(0xEAC9);
    /// <summary>Material glyph U+EACF.</summary>
    public IconDescriptor KeyboardDoubleArrowUp => Create(0xEACF);
    /// <summary>Material glyph U+F7DD.</summary>
    public IconDescriptor KeyboardExternalInput => Create(0xF7DD);
    /// <summary>Material glyph U+F7DC.</summary>
    public IconDescriptor KeyboardFull => Create(0xF7DC);
    /// <summary>Material glyph U+E31A.</summary>
    public IconDescriptor KeyboardHide => Create(0xE31A);
    /// <summary>Material glyph U+F67B.</summary>
    public IconDescriptor KeyboardKeys => Create(0xF67B);
    /// <summary>Material glyph U+F492.</summary>
    public IconDescriptor KeyboardLock => Create(0xF492);
    /// <summary>Material glyph U+F491.</summary>
    public IconDescriptor KeyboardLockOff => Create(0xF491);
    /// <summary>Material glyph U+F67A.</summary>
    public IconDescriptor KeyboardOff => Create(0xF67A);
    /// <summary>Material glyph U+F7DB.</summary>
    public IconDescriptor KeyboardOnscreen => Create(0xF7DB);
    /// <summary>Material glyph U+EAE8.</summary>
    public IconDescriptor KeyboardOptionKey => Create(0xEAE8);
    /// <summary>Material glyph U+F7DA.</summary>
    public IconDescriptor KeyboardPreviousLanguage => Create(0xF7DA);
    /// <summary>Material glyph U+E31B.</summary>
    public IconDescriptor KeyboardReturn => Create(0xE31B);
    /// <summary>Material glyph U+E31C.</summary>
    public IconDescriptor KeyboardTab => Create(0xE31C);
    /// <summary>Material glyph U+EC73.</summary>
    public IconDescriptor KeyboardTabRtl => Create(0xEC73);
    /// <summary>Material glyph U+E31D.</summary>
    public IconDescriptor KeyboardVoice => Create(0xE31D);
    /// <summary>Material glyph U+F526.</summary>
    public IconDescriptor KidStar => Create(0xF526);
    /// <summary>Material glyph U+EA45.</summary>
    public IconDescriptor KingBed => Create(0xEA45);
    /// <summary>Material glyph U+EB47.</summary>
    public IconDescriptor Kitchen => Create(0xEB47);
    /// <summary>Material glyph U+E50D.</summary>
    public IconDescriptor Kitesurfing => Create(0xE50D);
    /// <summary>Material glyph U+E103.</summary>
    public IconDescriptor LabPanel => Create(0xE103);
    /// <summary>Material glyph U+E104.</summary>
    public IconDescriptor LabProfile => Create(0xE104);
    /// <summary>Material glyph U+F80B.</summary>
    public IconDescriptor LabResearch => Create(0xF80B);
    /// <summary>Material glyph U+E893.</summary>
    public IconDescriptor Label => Create(0xE893);
    /// <summary>Material glyph U+E948.</summary>
    public IconDescriptor LabelImportant => Create(0xE948);
    /// <summary>Material glyph U+E9B6.</summary>
    public IconDescriptor LabelOff => Create(0xE9B6);
    /// <summary>Material glyph U+E105.</summary>
    public IconDescriptor Labs => Create(0xE105);
    /// <summary>Material glyph U+EB2F.</summary>
    public IconDescriptor Lan => Create(0xEB2F);
    /// <summary>Material glyph U+E564.</summary>
    public IconDescriptor Landscape => Create(0xE564);
    /// <summary>Material glyph U+F4C4.</summary>
    public IconDescriptor Landscape2 => Create(0xF4C4);
    /// <summary>Material glyph U+F310.</summary>
    public IconDescriptor Landscape2Edit => Create(0xF310);
    /// <summary>Material glyph U+F4C3.</summary>
    public IconDescriptor Landscape2Off => Create(0xF4C3);
    /// <summary>Material glyph U+EBD7.</summary>
    public IconDescriptor Landslide => Create(0xEBD7);
    /// <summary>Material glyph U+EA07.</summary>
    public IconDescriptor Language => Create(0xEA07);
    /// <summary>Material glyph U+F766.</summary>
    public IconDescriptor LanguageChineseArray => Create(0xF766);
    /// <summary>Material glyph U+F765.</summary>
    public IconDescriptor LanguageChineseCangjie => Create(0xF765);
    /// <summary>Material glyph U+F764.</summary>
    public IconDescriptor LanguageChineseDayi => Create(0xF764);
    /// <summary>Material glyph U+F763.</summary>
    public IconDescriptor LanguageChinesePinyin => Create(0xF763);
    /// <summary>Material glyph U+F762.</summary>
    public IconDescriptor LanguageChineseQuick => Create(0xF762);
    /// <summary>Material glyph U+F761.</summary>
    public IconDescriptor LanguageChineseWubi => Create(0xF761);
    /// <summary>Material glyph U+F760.</summary>
    public IconDescriptor LanguageFrench => Create(0xF760);
    /// <summary>Material glyph U+F75F.</summary>
    public IconDescriptor LanguageGbEnglish => Create(0xF75F);
    /// <summary>Material glyph U+F75E.</summary>
    public IconDescriptor LanguageInternational => Create(0xF75E);
    /// <summary>Material glyph U+F513.</summary>
    public IconDescriptor LanguageJapaneseKana => Create(0xF513);
    /// <summary>Material glyph U+F75D.</summary>
    public IconDescriptor LanguageKoreanLatin => Create(0xF75D);
    /// <summary>Material glyph U+F75C.</summary>
    public IconDescriptor LanguagePinyin => Create(0xF75C);
    /// <summary>Material glyph U+F5E9.</summary>
    public IconDescriptor LanguageSpanish => Create(0xF5E9);
    /// <summary>Material glyph U+F759.</summary>
    public IconDescriptor LanguageUs => Create(0xF759);
    /// <summary>Material glyph U+F75B.</summary>
    public IconDescriptor LanguageUsColemak => Create(0xF75B);
    /// <summary>Material glyph U+F75A.</summary>
    public IconDescriptor LanguageUsDvorak => Create(0xF75A);
    /// <summary>Material glyph U+F6B9.</summary>
    public IconDescriptor Laps => Create(0xF6B9);
    /// <summary>Material glyph U+F3CD.</summary>
    public IconDescriptor LaptopCar => Create(0xF3CD);
    /// <summary>Material glyph U+E31F.</summary>
    public IconDescriptor LaptopChromebook => Create(0xE31F);
    /// <summary>Material glyph U+E320.</summary>
    public IconDescriptor LaptopMac => Create(0xE320);
    /// <summary>Material glyph U+E321.</summary>
    public IconDescriptor LaptopWindows => Create(0xE321);
    /// <summary>Material glyph U+EB03.</summary>
    public IconDescriptor LassoSelect => Create(0xEB03);
    /// <summary>Material glyph U+E5DD.</summary>
    public IconDescriptor LastPage => Create(0xE5DD);
    /// <summary>Material glyph U+E89E.</summary>
    public IconDescriptor Launch => Create(0xE89E);
    /// <summary>Material glyph U+E2A8.</summary>
    public IconDescriptor Laundry => Create(0xE2A8);
    /// <summary>Material glyph U+E53B.</summary>
    public IconDescriptor Layers => Create(0xE53B);
    /// <summary>Material glyph U+E53C.</summary>
    public IconDescriptor LayersClear => Create(0xE53C);
    /// <summary>Material glyph U+E106.</summary>
    public IconDescriptor Lda => Create(0xE106);
    /// <summary>Material glyph U+F20C.</summary>
    public IconDescriptor Leaderboard => Create(0xF20C);
    /// <summary>Material glyph U+E3F8.</summary>
    public IconDescriptor LeakAdd => Create(0xE3F8);
    /// <summary>Material glyph U+E3F9.</summary>
    public IconDescriptor LeakRemove => Create(0xE3F9);
    /// <summary>Material glyph U+F718.</summary>
    public IconDescriptor LeftClick => Create(0xF718);
    /// <summary>Material glyph U+F717.</summary>
    public IconDescriptor LeftPanelClose => Create(0xF717);
    /// <summary>Material glyph U+F716.</summary>
    public IconDescriptor LeftPanelOpen => Create(0xF716);
    /// <summary>Material glyph U+F11B.</summary>
    public IconDescriptor LegendToggle => Create(0xF11B);
    /// <summary>Material glyph U+F029.</summary>
    public IconDescriptor LensBlur => Create(0xF029);
    /// <summary>Material glyph U+F758.</summary>
    public IconDescriptor LetterSwitch => Create(0xF758);
    /// <summary>Material glyph U+E03C.</summary>
    public IconDescriptor LibraryAdd => Create(0xE03C);
    /// <summary>Material glyph U+E9B7.</summary>
    public IconDescriptor LibraryAddCheck => Create(0xE9B7);
    /// <summary>Material glyph U+E02F.</summary>
    public IconDescriptor LibraryBooks => Create(0xE02F);
    /// <summary>Material glyph U+E030.</summary>
    public IconDescriptor LibraryMusic => Create(0xE030);
    /// <summary>Material glyph U+EB04.</summary>
    public IconDescriptor License => Create(0xEB04);
    /// <summary>Material glyph U+EFA3.</summary>
    public IconDescriptor LiftToTalk => Create(0xEFA3);
    /// <summary>Material glyph U+F02A.</summary>
    public IconDescriptor Light => Create(0xF02A);
    /// <summary>Material glyph U+E28B.</summary>
    public IconDescriptor LightGroup => Create(0xE28B);
    /// <summary>Material glyph U+FFF76.</summary>
    public IconDescriptor LightGroup2 => Create(0xFFF76);
    /// <summary>Material glyph U+E518.</summary>
    public IconDescriptor LightMode => Create(0xE518);
    /// <summary>Material glyph U+FFF00.</summary>
    public IconDescriptor LightModeAuto => Create(0xFFF00);
    /// <summary>Material glyph U+E9B8.</summary>
    public IconDescriptor LightOff => Create(0xE9B8);
    /// <summary>Material glyph U+E90F.</summary>
    public IconDescriptor Lightbulb => Create(0xE90F);
    /// <summary>Material glyph U+F3E3.</summary>
    public IconDescriptor Lightbulb2 => Create(0xF3E3);
    /// <summary>Material glyph U+EBFE.</summary>
    public IconDescriptor LightbulbCircle => Create(0xEBFE);
    /// <summary>Material glyph U+EFA4.</summary>
    public IconDescriptor LightningStand => Create(0xEFA4);
    /// <summary>Material glyph U+FFF75.</summary>
    public IconDescriptor Lightstrip => Create(0xFFF75);
    /// <summary>Material glyph U+EA9A.</summary>
    public IconDescriptor LineAxis => Create(0xEA9A);
    /// <summary>Material glyph U+F757.</summary>
    public IconDescriptor LineCurve => Create(0xF757);
    /// <summary>Material glyph U+F826.</summary>
    public IconDescriptor LineEnd => Create(0xF826);
    /// <summary>Material glyph U+F81D.</summary>
    public IconDescriptor LineEndArrow => Create(0xF81D);
    /// <summary>Material glyph U+F81C.</summary>
    public IconDescriptor LineEndArrowNotch => Create(0xF81C);
    /// <summary>Material glyph U+F81B.</summary>
    public IconDescriptor LineEndCircle => Create(0xF81B);
    /// <summary>Material glyph U+F81A.</summary>
    public IconDescriptor LineEndDiamond => Create(0xF81A);
    /// <summary>Material glyph U+F819.</summary>
    public IconDescriptor LineEndSquare => Create(0xF819);
    /// <summary>Material glyph U+F825.</summary>
    public IconDescriptor LineStart => Create(0xF825);
    /// <summary>Material glyph U+F818.</summary>
    public IconDescriptor LineStartArrow => Create(0xF818);
    /// <summary>Material glyph U+F817.</summary>
    public IconDescriptor LineStartArrowNotch => Create(0xF817);
    /// <summary>Material glyph U+F816.</summary>
    public IconDescriptor LineStartCircle => Create(0xF816);
    /// <summary>Material glyph U+F815.</summary>
    public IconDescriptor LineStartDiamond => Create(0xF815);
    /// <summary>Material glyph U+F814.</summary>
    public IconDescriptor LineStartSquare => Create(0xF814);
    /// <summary>Material glyph U+E919.</summary>
    public IconDescriptor LineStyle => Create(0xE919);
    /// <summary>Material glyph U+E91A.</summary>
    public IconDescriptor LineWeight => Create(0xE91A);
    /// <summary>Material glyph U+E260.</summary>
    public IconDescriptor LinearScale => Create(0xE260);
    /// <summary>Material glyph U+FFFB5.</summary>
    public IconDescriptor Link2 => Create(0xFFFB5);
    /// <summary>Material glyph U+E16F.</summary>
    public IconDescriptor LinkOff => Create(0xE16F);
    /// <summary>Material glyph U+E438.</summary>
    public IconDescriptor LinkedCamera => Create(0xE438);
    /// <summary>Material glyph U+F535.</summary>
    public IconDescriptor LinkedServices => Create(0xF535);
    /// <summary>Material glyph U+EEB2.</summary>
    public IconDescriptor Lips => Create(0xEEB2);
    /// <summary>Material glyph U+EA60.</summary>
    public IconDescriptor Liquor => Create(0xEA60);
    /// <summary>Material glyph U+E896.</summary>
    public IconDescriptor List => Create(0xE896);
    /// <summary>Material glyph U+FFECA.</summary>
    public IconDescriptor List2 => Create(0xFFECA);
    /// <summary>Material glyph U+E0EE.</summary>
    public IconDescriptor ListAlt => Create(0xE0EE);
    /// <summary>Material glyph U+F756.</summary>
    public IconDescriptor ListAltAdd => Create(0xF756);
    /// <summary>Material glyph U+F3DE.</summary>
    public IconDescriptor ListAltCheck => Create(0xF3DE);
    /// <summary>Material glyph U+FFF33.</summary>
    public IconDescriptor ListArrow => Create(0xFFF33);
    /// <summary>Material glyph U+E9B9.</summary>
    public IconDescriptor Lists => Create(0xE9B9);
    /// <summary>Material glyph U+E0C6.</summary>
    public IconDescriptor LiveHelp => Create(0xE0C6);
    /// <summary>Material glyph U+E63A.</summary>
    public IconDescriptor LiveTv => Create(0xE63A);
    /// <summary>Material glyph U+F02B.</summary>
    public IconDescriptor Living => Create(0xF02B);
    /// <summary>Material glyph U+E553.</summary>
    public IconDescriptor LocalActivity => Create(0xE553);
    /// <summary>Material glyph U+E53E.</summary>
    public IconDescriptor LocalAtm => Create(0xE53E);
    /// <summary>Material glyph U+E540.</summary>
    public IconDescriptor LocalBar => Create(0xE540);
    /// <summary>Material glyph U+E542.</summary>
    public IconDescriptor LocalCarWash => Create(0xE542);
    /// <summary>Material glyph U+E543.</summary>
    public IconDescriptor LocalConvenienceStore => Create(0xE543);
    /// <summary>Material glyph U+E561.</summary>
    public IconDescriptor LocalDining => Create(0xE561);
    /// <summary>Material glyph U+E544.</summary>
    public IconDescriptor LocalDrink => Create(0xE544);
    /// <summary>Material glyph U+EF55.</summary>
    public IconDescriptor LocalFireDepartment => Create(0xEF55);
    /// <summary>Material glyph U+E545.</summary>
    public IconDescriptor LocalFlorist => Create(0xE545);
    /// <summary>Material glyph U+E546.</summary>
    public IconDescriptor LocalGasStation => Create(0xE546);
    /// <summary>Material glyph U+E8CC.</summary>
    public IconDescriptor LocalGroceryStore => Create(0xE8CC);
    /// <summary>Material glyph U+E548.</summary>
    public IconDescriptor LocalHospital => Create(0xE548);
    /// <summary>Material glyph U+E54A.</summary>
    public IconDescriptor LocalLaundryService => Create(0xE54A);
    /// <summary>Material glyph U+E54B.</summary>
    public IconDescriptor LocalLibrary => Create(0xE54B);
    /// <summary>Material glyph U+E54C.</summary>
    public IconDescriptor LocalMall => Create(0xE54C);
    /// <summary>Material glyph U+E8DA.</summary>
    public IconDescriptor LocalMovies => Create(0xE8DA);
    /// <summary>Material glyph U+F05B.</summary>
    public IconDescriptor LocalOffer => Create(0xF05B);
    /// <summary>Material glyph U+E54F.</summary>
    public IconDescriptor LocalParking => Create(0xE54F);
    /// <summary>Material glyph U+E550.</summary>
    public IconDescriptor LocalPharmacy => Create(0xE550);
    /// <summary>Material glyph U+E552.</summary>
    public IconDescriptor LocalPizza => Create(0xE552);
    /// <summary>Material glyph U+EF56.</summary>
    public IconDescriptor LocalPolice => Create(0xEF56);
    /// <summary>Material glyph U+E554.</summary>
    public IconDescriptor LocalPostOffice => Create(0xE554);
    /// <summary>Material glyph U+E8AD.</summary>
    public IconDescriptor LocalPrintshop => Create(0xE8AD);
    /// <summary>Material glyph U+E557.</summary>
    public IconDescriptor LocalSee => Create(0xE557);
    /// <summary>Material glyph U+E558.</summary>
    public IconDescriptor LocalShipping => Create(0xE558);
    /// <summary>Material glyph U+E559.</summary>
    public IconDescriptor LocalTaxi => Create(0xE559);
    /// <summary>Material glyph U+F14F.</summary>
    public IconDescriptor LocationAutomation => Create(0xF14F);
    /// <summary>Material glyph U+F150.</summary>
    public IconDescriptor LocationAway => Create(0xF150);
    /// <summary>Material glyph U+F850.</summary>
    public IconDescriptor LocationChip => Create(0xF850);
    /// <summary>Material glyph U+E7F1.</summary>
    public IconDescriptor LocationCity => Create(0xE7F1);
    /// <summary>Material glyph U+F152.</summary>
    public IconDescriptor LocationHome => Create(0xF152);
    /// <summary>Material glyph U+E0C7.</summary>
    public IconDescriptor LocationOff => Create(0xE0C7);
    /// <summary>Material glyph U+F8C1.</summary>
    public IconDescriptor LocatorTag => Create(0xF8C1);
    /// <summary>Material glyph U+EF57.</summary>
    public IconDescriptor LockClock => Create(0xEF57);
    /// <summary>Material glyph U+E898.</summary>
    public IconDescriptor LockOpen => Create(0xE898);
    /// <summary>Material glyph U+F361.</summary>
    public IconDescriptor LockOpenCircle => Create(0xF361);
    /// <summary>Material glyph U+F656.</summary>
    public IconDescriptor LockOpenRight => Create(0xF656);
    /// <summary>Material glyph U+F8F3.</summary>
    public IconDescriptor LockPerson => Create(0xF8F3);
    /// <summary>Material glyph U+EADE.</summary>
    public IconDescriptor LockReset => Create(0xEADE);
    /// <summary>Material glyph U+EA77.</summary>
    public IconDescriptor Login => Create(0xEA77);
    /// <summary>Material glyph U+EAD6.</summary>
    public IconDescriptor LogoDev => Create(0xEAD6);
    /// <summary>Material glyph U+E9BA.</summary>
    public IconDescriptor Logout => Create(0xE9BA);
    /// <summary>Material glyph U+E3FC.</summary>
    public IconDescriptor Looks => Create(0xE3FC);
    /// <summary>Material glyph U+FFE97.</summary>
    public IconDescriptor Looks0 => Create(0xFFE97);
    /// <summary>Material glyph U+E3FB.</summary>
    public IconDescriptor Looks3 => Create(0xE3FB);
    /// <summary>Material glyph U+E3FD.</summary>
    public IconDescriptor Looks4 => Create(0xE3FD);
    /// <summary>Material glyph U+E3FE.</summary>
    public IconDescriptor Looks5 => Create(0xE3FE);
    /// <summary>Material glyph U+E3FF.</summary>
    public IconDescriptor Looks6 => Create(0xE3FF);
    /// <summary>Material glyph U+FFE9A.</summary>
    public IconDescriptor Looks7 => Create(0xFFE9A);
    /// <summary>Material glyph U+FFE99.</summary>
    public IconDescriptor Looks8 => Create(0xFFE99);
    /// <summary>Material glyph U+FFE98.</summary>
    public IconDescriptor Looks9 => Create(0xFFE98);
    /// <summary>Material glyph U+E400.</summary>
    public IconDescriptor LooksOne => Create(0xE400);
    /// <summary>Material glyph U+E401.</summary>
    public IconDescriptor LooksTwo => Create(0xE401);
    /// <summary>Material glyph U+E402.</summary>
    public IconDescriptor Loupe => Create(0xE402);
    /// <summary>Material glyph U+F79B.</summary>
    public IconDescriptor LowDensity => Create(0xF79B);
    /// <summary>Material glyph U+E16D.</summary>
    public IconDescriptor LowPriority => Create(0xE16D);
    /// <summary>Material glyph U+F48A.</summary>
    public IconDescriptor Lowercase => Create(0xF48A);
    /// <summary>Material glyph U+E89A.</summary>
    public IconDescriptor Loyalty => Create(0xE89A);
    /// <summary>Material glyph U+F02C.</summary>
    public IconDescriptor LteMobiledata => Create(0xF02C);
    /// <summary>Material glyph U+F7D9.</summary>
    public IconDescriptor LteMobiledataBadge => Create(0xF7D9);
    /// <summary>Material glyph U+F02D.</summary>
    public IconDescriptor LtePlusMobiledata => Create(0xF02D);
    /// <summary>Material glyph U+F7D8.</summary>
    public IconDescriptor LtePlusMobiledataBadge => Create(0xF7D8);
    /// <summary>Material glyph U+F235.</summary>
    public IconDescriptor Luggage => Create(0xF235);
    /// <summary>Material glyph U+EA61.</summary>
    public IconDescriptor LunchDining => Create(0xEA61);
    /// <summary>Material glyph U+EC0B.</summary>
    public IconDescriptor Lyrics => Create(0xEC0B);
    /// <summary>Material glyph U+F6F2.</summary>
    public IconDescriptor MacroAuto => Create(0xF6F2);
    /// <summary>Material glyph U+F8D2.</summary>
    public IconDescriptor MacroOff => Create(0xF8D2);
    /// <summary>Material glyph U+F136.</summary>
    public IconDescriptor MagicButton => Create(0xF136);
    /// <summary>Material glyph U+F7F4.</summary>
    public IconDescriptor MagicExchange => Create(0xF7F4);
    /// <summary>Material glyph U+F7D7.</summary>
    public IconDescriptor MagicTether => Create(0xF7D7);
    /// <summary>Material glyph U+F83D.</summary>
    public IconDescriptor MagnificationLarge => Create(0xF83D);
    /// <summary>Material glyph U+F83C.</summary>
    public IconDescriptor MagnificationSmall => Create(0xF83C);
    /// <summary>Material glyph U+F7D6.</summary>
    public IconDescriptor MagnifyDocked => Create(0xF7D6);
    /// <summary>Material glyph U+F7D5.</summary>
    public IconDescriptor MagnifyFullscreen => Create(0xF7D5);
    /// <summary>Material glyph U+EEF4.</summary>
    public IconDescriptor MailAsterisk => Create(0xEEF4);
    /// <summary>Material glyph U+EC0A.</summary>
    public IconDescriptor MailLock => Create(0xEC0A);
    /// <summary>Material glyph U+F48B.</summary>
    public IconDescriptor MailOff => Create(0xF48B);
    /// <summary>Material glyph U+F249.</summary>
    public IconDescriptor MailShield => Create(0xF249);
    /// <summary>Material glyph U+E58E.</summary>
    public IconDescriptor Male => Create(0xE58E);
    /// <summary>Material glyph U+E4EB.</summary>
    public IconDescriptor Man => Create(0xE4EB);
    /// <summary>Material glyph U+F8E1.</summary>
    public IconDescriptor Man2 => Create(0xF8E1);
    /// <summary>Material glyph U+F8E2.</summary>
    public IconDescriptor Man3 => Create(0xF8E2);
    /// <summary>Material glyph U+F8E3.</summary>
    public IconDescriptor Man4 => Create(0xF8E3);
    /// <summary>Material glyph U+F02E.</summary>
    public IconDescriptor ManageAccounts => Create(0xF02E);
    /// <summary>Material glyph U+EBE7.</summary>
    public IconDescriptor ManageHistory => Create(0xEBE7);
    /// <summary>Material glyph U+F02F.</summary>
    public IconDescriptor ManageSearch => Create(0xF02F);
    /// <summary>Material glyph U+F5E3.</summary>
    public IconDescriptor Manga => Create(0xF5E3);
    /// <summary>Material glyph U+E726.</summary>
    public IconDescriptor Manufacturing => Create(0xE726);
    /// <summary>Material glyph U+E55B.</summary>
    public IconDescriptor Map => Create(0xE55B);
    /// <summary>Material glyph U+F298.</summary>
    public IconDescriptor MapPinHeart => Create(0xF298);
    /// <summary>Material glyph U+F297.</summary>
    public IconDescriptor MapPinReview => Create(0xF297);
    /// <summary>Material glyph U+F3CA.</summary>
    public IconDescriptor MapSearch => Create(0xF3CA);
    /// <summary>Material glyph U+EF58.</summary>
    public IconDescriptor MapsUgc => Create(0xEF58);
    /// <summary>Material glyph U+E9BB.</summary>
    public IconDescriptor Margin => Create(0xE9BB);
    /// <summary>Material glyph U+E9BC.</summary>
    public IconDescriptor MarkAsUnread => Create(0xE9BC);
    /// <summary>Material glyph U+F18B.</summary>
    public IconDescriptor MarkChatRead => Create(0xF18B);
    /// <summary>Material glyph U+F189.</summary>
    public IconDescriptor MarkChatUnread => Create(0xF189);
    /// <summary>Material glyph U+F18C.</summary>
    public IconDescriptor MarkEmailRead => Create(0xF18C);
    /// <summary>Material glyph U+F18A.</summary>
    public IconDescriptor MarkEmailUnread => Create(0xF18A);
    /// <summary>Material glyph U+EB9D.</summary>
    public IconDescriptor MarkUnreadChatAlt => Create(0xEB9D);
    /// <summary>Material glyph U+F552.</summary>
    public IconDescriptor Markdown => Create(0xF552);
    /// <summary>Material glyph U+FFEA0.</summary>
    public IconDescriptor MarkdownConvert => Create(0xFFEA0);
    /// <summary>Material glyph U+F553.</summary>
    public IconDescriptor MarkdownCopy => Create(0xF553);
    /// <summary>Material glyph U+FFE9F.</summary>
    public IconDescriptor MarkdownDocument => Create(0xFFE9F);
    /// <summary>Material glyph U+F554.</summary>
    public IconDescriptor MarkdownPaste => Create(0xF554);
    /// <summary>Material glyph U+E89B.</summary>
    public IconDescriptor MarkunreadMailbox => Create(0xE89B);
    /// <summary>Material glyph U+E72E.</summary>
    public IconDescriptor MaskedTransitions => Create(0xE72E);
    /// <summary>Material glyph U+F42B.</summary>
    public IconDescriptor MaskedTransitionsAdd => Create(0xF42B);
    /// <summary>Material glyph U+F218.</summary>
    public IconDescriptor Masks => Create(0xF218);
    /// <summary>Material glyph U+F2C2.</summary>
    public IconDescriptor Massage => Create(0xF2C2);
    /// <summary>Material glyph U+F6F1.</summary>
    public IconDescriptor MatchCase => Create(0xF6F1);
    /// <summary>Material glyph U+F36F.</summary>
    public IconDescriptor MatchCaseOff => Create(0xF36F);
    /// <summary>Material glyph U+F6F0.</summary>
    public IconDescriptor MatchWord => Create(0xF6F0);
    /// <summary>Material glyph U+E907.</summary>
    public IconDescriptor Matter => Create(0xE907);
    /// <summary>Material glyph U+E930.</summary>
    public IconDescriptor Maximize => Create(0xE930);
    /// <summary>Material glyph U+F23D.</summary>
    public IconDescriptor MealDinner => Create(0xF23D);
    /// <summary>Material glyph U+F23C.</summary>
    public IconDescriptor MealLunch => Create(0xF23C);
    /// <summary>Material glyph U+F6AF.</summary>
    public IconDescriptor MeasuringTape => Create(0xF6AF);
    /// <summary>Material glyph U+F031.</summary>
    public IconDescriptor MediaBluetoothOff => Create(0xF031);
    /// <summary>Material glyph U+F032.</summary>
    public IconDescriptor MediaBluetoothOn => Create(0xF032);
    /// <summary>Material glyph U+F83F.</summary>
    public IconDescriptor MediaLink => Create(0xF83F);
    /// <summary>Material glyph U+F4F2.</summary>
    public IconDescriptor MediaOutput => Create(0xF4F2);
    /// <summary>Material glyph U+F4F3.</summary>
    public IconDescriptor MediaOutputOff => Create(0xF4F3);
    /// <summary>Material glyph U+EFA7.</summary>
    public IconDescriptor Mediation => Create(0xEFA7);
    /// <summary>Material glyph U+EBED.</summary>
    public IconDescriptor MedicalInformation => Create(0xEBED);
    /// <summary>Material glyph U+F80A.</summary>
    public IconDescriptor MedicalMask => Create(0xF80A);
    /// <summary>Material glyph U+F109.</summary>
    public IconDescriptor MedicalServices => Create(0xF109);
    /// <summary>Material glyph U+F033.</summary>
    public IconDescriptor Medication => Create(0xF033);
    /// <summary>Material glyph U+EA87.</summary>
    public IconDescriptor MedicationLiquid => Create(0xEA87);
    /// <summary>Material glyph U+EB4F.</summary>
    public IconDescriptor MeetingRoom => Create(0xEB4F);
    /// <summary>Material glyph U+E322.</summary>
    public IconDescriptor Memory => Create(0xE322);
    /// <summary>Material glyph U+F7A3.</summary>
    public IconDescriptor MemoryAlt => Create(0xF7A3);
    /// <summary>Material glyph U+F6E1.</summary>
    public IconDescriptor MenstrualHealth => Create(0xF6E1);
    /// <summary>Material glyph U+E5D2.</summary>
    public IconDescriptor Menu => Create(0xE5D2);
    /// <summary>Material glyph U+EA19.</summary>
    public IconDescriptor MenuBook => Create(0xEA19);
    /// <summary>Material glyph U+F291.</summary>
    public IconDescriptor MenuBook2 => Create(0xF291);
    /// <summary>Material glyph U+E9BD.</summary>
    public IconDescriptor MenuOpen => Create(0xE9BD);
    /// <summary>Material glyph U+EB98.</summary>
    public IconDescriptor Merge => Create(0xEB98);
    /// <summary>Material glyph U+E252.</summary>
    public IconDescriptor MergeType => Create(0xE252);
    /// <summary>Material glyph U+E10B.</summary>
    public IconDescriptor Metabolism => Create(0xE10B);
    /// <summary>Material glyph U+F474.</summary>
    public IconDescriptor Metro => Create(0xF474);
    /// <summary>Material glyph U+F11D.</summary>
    public IconDescriptor MfgNestYaleLock => Create(0xF11D);
    /// <summary>Material glyph U+F392.</summary>
    public IconDescriptor MicAlert => Create(0xF392);
    /// <summary>Material glyph U+F5D1.</summary>
    public IconDescriptor MicDouble => Create(0xF5D1);
    /// <summary>Material glyph U+EF59.</summary>
    public IconDescriptor MicExternalOff => Create(0xEF59);
    /// <summary>Material glyph U+EF5A.</summary>
    public IconDescriptor MicExternalOn => Create(0xEF5A);
    /// <summary>Material glyph U+EEBA.</summary>
    public IconDescriptor MicGear => Create(0xEEBA);
    /// <summary>Material glyph U+E02B.</summary>
    public IconDescriptor MicOff => Create(0xE02B);
    /// <summary>Material glyph U+E10C.</summary>
    public IconDescriptor Microbiology => Create(0xE10C);
    /// <summary>Material glyph U+F204.</summary>
    public IconDescriptor Microwave => Create(0xF204);
    /// <summary>Material glyph U+E847.</summary>
    public IconDescriptor MicrowaveGen => Create(0xE847);
    /// <summary>Material glyph U+EA3F.</summary>
    public IconDescriptor MilitaryTech => Create(0xEA3F);
    /// <summary>Material glyph U+E9BE.</summary>
    public IconDescriptor Mimo => Create(0xE9BE);
    /// <summary>Material glyph U+E9BF.</summary>
    public IconDescriptor MimoDisconnect => Create(0xE9BF);
    /// <summary>Material glyph U+F6E0.</summary>
    public IconDescriptor Mindfulness => Create(0xF6E0);
    /// <summary>Material glyph U+E931.</summary>
    public IconDescriptor Minimize => Create(0xE931);
    /// <summary>Material glyph U+EBF1.</summary>
    public IconDescriptor MinorCrash => Create(0xEBF1);
    /// <summary>Material glyph U+EFA9.</summary>
    public IconDescriptor Mintmark => Create(0xEFA9);
    /// <summary>Material glyph U+F0CE.</summary>
    public IconDescriptor MissedVideoCall => Create(0xF0CE);
    /// <summary>Material glyph U+E701.</summary>
    public IconDescriptor MissingController => Create(0xE701);
    /// <summary>Material glyph U+E188.</summary>
    public IconDescriptor Mist => Create(0xE188);
    /// <summary>Material glyph U+F547.</summary>
    public IconDescriptor Mitre => Create(0xF547);
    /// <summary>Material glyph U+E4C8.</summary>
    public IconDescriptor MixtureMed => Create(0xE4C8);
    /// <summary>Material glyph U+E618.</summary>
    public IconDescriptor Mms => Create(0xE618);
    /// <summary>Material glyph U+E7BA.</summary>
    public IconDescriptor Mobile => Create(0xE7BA);
    /// <summary>Material glyph U+F2DB.</summary>
    public IconDescriptor Mobile2 => Create(0xF2DB);
    /// <summary>Material glyph U+F2DA.</summary>
    public IconDescriptor Mobile3 => Create(0xF2DA);
    /// <summary>Material glyph U+F2D3.</summary>
    public IconDescriptor MobileAlert => Create(0xF2D3);
    /// <summary>Material glyph U+F2D2.</summary>
    public IconDescriptor MobileArrowRight => Create(0xF2D2);
    /// <summary>Material glyph U+F44E.</summary>
    public IconDescriptor MobileCamera => Create(0xF44E);
    /// <summary>Material glyph U+F2EA.</summary>
    public IconDescriptor MobileCancel => Create(0xF2EA);
    /// <summary>Material glyph U+F2CC.</summary>
    public IconDescriptor MobileCast => Create(0xF2CC);
    /// <summary>Material glyph U+F79F.</summary>
    public IconDescriptor MobileChat => Create(0xF79F);
    /// <summary>Material glyph U+F073.</summary>
    public IconDescriptor MobileCheck => Create(0xF073);
    /// <summary>Material glyph U+F2D0.</summary>
    public IconDescriptor MobileDots => Create(0xF2D0);
    /// <summary>Material glyph U+F323.</summary>
    public IconDescriptor MobileHand => Create(0xF323);
    /// <summary>Material glyph U+F313.</summary>
    public IconDescriptor MobileHandLeft => Create(0xF313);
    /// <summary>Material glyph U+F312.</summary>
    public IconDescriptor MobileHandLeftOff => Create(0xF312);
    /// <summary>Material glyph U+F314.</summary>
    public IconDescriptor MobileHandOff => Create(0xF314);
    /// <summary>Material glyph U+F2DC.</summary>
    public IconDescriptor MobileInfo => Create(0xF2DC);
    /// <summary>Material glyph U+ED3E.</summary>
    public IconDescriptor MobileLandscape => Create(0xED3E);
    /// <summary>Material glyph U+F2BF.</summary>
    public IconDescriptor MobileLayout => Create(0xF2BF);
    /// <summary>Material glyph U+F2D8.</summary>
    public IconDescriptor MobileLockLandscape => Create(0xF2D8);
    /// <summary>Material glyph U+F2BE.</summary>
    public IconDescriptor MobileLockPortrait => Create(0xF2BE);
    /// <summary>Material glyph U+F322.</summary>
    public IconDescriptor MobileLoupe => Create(0xF322);
    /// <summary>Material glyph U+F2D1.</summary>
    public IconDescriptor MobileMenu => Create(0xF2D1);
    /// <summary>Material glyph U+E201.</summary>
    public IconDescriptor MobileOff => Create(0xE201);
    /// <summary>Material glyph U+F2D5.</summary>
    public IconDescriptor MobileRotate => Create(0xF2D5);
    /// <summary>Material glyph U+F2D6.</summary>
    public IconDescriptor MobileRotateLock => Create(0xF2D6);
    /// <summary>Material glyph U+F321.</summary>
    public IconDescriptor MobileScreensaver => Create(0xF321);
    /// <summary>Material glyph U+F2DE.</summary>
    public IconDescriptor MobileShareStack => Create(0xF2DE);
    /// <summary>Material glyph U+F2E8.</summary>
    public IconDescriptor MobileSound => Create(0xF2E8);
    /// <summary>Material glyph U+F318.</summary>
    public IconDescriptor MobileSound2 => Create(0xF318);
    /// <summary>Material glyph U+F7AA.</summary>
    public IconDescriptor MobileSoundOff => Create(0xF7AA);
    /// <summary>Material glyph U+F320.</summary>
    public IconDescriptor MobileSpeaker => Create(0xF320);
    /// <summary>Material glyph U+FFEB2.</summary>
    public IconDescriptor MobileTap => Create(0xFFEB2);
    /// <summary>Material glyph U+F2A9.</summary>
    public IconDescriptor MobileTheft => Create(0xF2A9);
    /// <summary>Material glyph U+EEEA.</summary>
    public IconDescriptor MobileUnlock => Create(0xEEEA);
    /// <summary>Material glyph U+F2CB.</summary>
    public IconDescriptor MobileVibrate => Create(0xF2CB);
    /// <summary>Material glyph U+F2B0.</summary>
    public IconDescriptor MobileWrench => Create(0xF2B0);
    /// <summary>Material glyph U+FFFA3.</summary>
    public IconDescriptor MobiledataArrows => Create(0xFFFA3);
    /// <summary>Material glyph U+F034.</summary>
    public IconDescriptor MobiledataOff => Create(0xF034);
    /// <summary>Material glyph U+E253.</summary>
    public IconDescriptor ModeComment => Create(0xE253);
    /// <summary>Material glyph U+F166.</summary>
    public IconDescriptor ModeCool => Create(0xF166);
    /// <summary>Material glyph U+F167.</summary>
    public IconDescriptor ModeCoolOff => Create(0xF167);
    /// <summary>Material glyph U+F557.</summary>
    public IconDescriptor ModeDual => Create(0xF557);
    /// <summary>Material glyph U+F168.</summary>
    public IconDescriptor ModeFan => Create(0xF168);
    /// <summary>Material glyph U+FFFD0.</summary>
    public IconDescriptor ModeFan2 => Create(0xFFFD0);
    /// <summary>Material glyph U+EC17.</summary>
    public IconDescriptor ModeFanOff => Create(0xEC17);
    /// <summary>Material glyph U+F16A.</summary>
    public IconDescriptor ModeHeat => Create(0xF16A);
    /// <summary>Material glyph U+F16B.</summary>
    public IconDescriptor ModeHeatCool => Create(0xF16B);
    /// <summary>Material glyph U+F16D.</summary>
    public IconDescriptor ModeHeatOff => Create(0xF16D);
    /// <summary>Material glyph U+E7CE.</summary>
    public IconDescriptor ModeOfTravel => Create(0xE7CE);
    /// <summary>Material glyph U+F16F.</summary>
    public IconDescriptor ModeOffOn => Create(0xF16F);
    /// <summary>Material glyph U+F037.</summary>
    public IconDescriptor ModeStandby => Create(0xF037);
    /// <summary>Material glyph U+F0CF.</summary>
    public IconDescriptor ModelTraining => Create(0xF0CF);
    /// <summary>Material glyph U+F3AA.</summary>
    public IconDescriptor Modeling => Create(0xF3AA);
    /// <summary>Material glyph U+E263.</summary>
    public IconDescriptor MonetizationOn => Create(0xE263);
    /// <summary>Material glyph U+E57D.</summary>
    public IconDescriptor Money => Create(0xE57D);
    /// <summary>Material glyph U+F3EE.</summary>
    public IconDescriptor MoneyBag => Create(0xF3EE);
    /// <summary>Material glyph U+F038.</summary>
    public IconDescriptor MoneyOff => Create(0xF038);
    /// <summary>Material glyph U+F245.</summary>
    public IconDescriptor MoneyRange => Create(0xF245);
    /// <summary>Material glyph U+EF5B.</summary>
    public IconDescriptor Monitor => Create(0xEF5B);
    /// <summary>Material glyph U+EAA2.</summary>
    public IconDescriptor MonitorHeart => Create(0xEAA2);
    /// <summary>Material glyph U+F039.</summary>
    public IconDescriptor MonitorWeight => Create(0xF039);
    /// <summary>Material glyph U+F6DF.</summary>
    public IconDescriptor MonitorWeightGain => Create(0xF6DF);
    /// <summary>Material glyph U+F6DE.</summary>
    public IconDescriptor MonitorWeightLoss => Create(0xF6DE);
    /// <summary>Material glyph U+F190.</summary>
    public IconDescriptor Monitoring => Create(0xF190);
    /// <summary>Material glyph U+E403.</summary>
    public IconDescriptor MonochromePhotos => Create(0xE403);
    /// <summary>Material glyph U+F473.</summary>
    public IconDescriptor Monorail => Create(0xF473);
    /// <summary>Material glyph U+E7F3.</summary>
    public IconDescriptor MoodBad => Create(0xE7F3);
    /// <summary>Material glyph U+FFFB4.</summary>
    public IconDescriptor MoodHeart => Create(0xFFFB4);
    /// <summary>Material glyph U+F34F.</summary>
    public IconDescriptor MoonStars => Create(0xF34F);
    /// <summary>Material glyph U+E28D.</summary>
    public IconDescriptor Mop => Create(0xE28D);
    /// <summary>Material glyph U+F28B.</summary>
    public IconDescriptor MopedPackage => Create(0xF28B);
    /// <summary>Material glyph U+E619.</summary>
    public IconDescriptor More => Create(0xE619);
    /// <summary>Material glyph U+F196.</summary>
    public IconDescriptor MoreDown => Create(0xF196);
    /// <summary>Material glyph U+E5D3.</summary>
    public IconDescriptor MoreHoriz => Create(0xE5D3);
    /// <summary>Material glyph U+EA5D.</summary>
    public IconDescriptor MoreTime => Create(0xEA5D);
    /// <summary>Material glyph U+F197.</summary>
    public IconDescriptor MoreUp => Create(0xF197);
    /// <summary>Material glyph U+E5D4.</summary>
    public IconDescriptor MoreVert => Create(0xE5D4);
    /// <summary>Material glyph U+EAB2.</summary>
    public IconDescriptor Mosque => Create(0xEAB2);
    /// <summary>Material glyph U+F0D0.</summary>
    public IconDescriptor MotionBlur => Create(0xF0D0);
    /// <summary>Material glyph U+F842.</summary>
    public IconDescriptor MotionMode => Create(0xF842);
    /// <summary>Material glyph U+F03A.</summary>
    public IconDescriptor MotionPhotosAuto => Create(0xF03A);
    /// <summary>Material glyph U+E9C0.</summary>
    public IconDescriptor MotionPhotosOff => Create(0xE9C0);
    /// <summary>Material glyph U+E9C1.</summary>
    public IconDescriptor MotionPhotosOn => Create(0xE9C1);
    /// <summary>Material glyph U+F227.</summary>
    public IconDescriptor MotionPhotosPause => Create(0xF227);
    /// <summary>Material glyph U+F40B.</summary>
    public IconDescriptor MotionPlay => Create(0xF40B);
    /// <summary>Material glyph U+E792.</summary>
    public IconDescriptor MotionSensorActive => Create(0xE792);
    /// <summary>Material glyph U+E784.</summary>
    public IconDescriptor MotionSensorAlert => Create(0xE784);
    /// <summary>Material glyph U+E783.</summary>
    public IconDescriptor MotionSensorIdle => Create(0xE783);
    /// <summary>Material glyph U+E78E.</summary>
    public IconDescriptor MotionSensorUrgent => Create(0xE78E);
    /// <summary>Material glyph U+E91B.</summary>
    public IconDescriptor Motorcycle => Create(0xE91B);
    /// <summary>Material glyph U+F5E2.</summary>
    public IconDescriptor MountainFlag => Create(0xF5E2);
    /// <summary>Material glyph U+F282.</summary>
    public IconDescriptor MountainSteam => Create(0xF282);
    /// <summary>Material glyph U+E323.</summary>
    public IconDescriptor Mouse => Create(0xE323);
    /// <summary>Material glyph U+F490.</summary>
    public IconDescriptor MouseLock => Create(0xF490);
    /// <summary>Material glyph U+F48F.</summary>
    public IconDescriptor MouseLockOff => Create(0xF48F);
    /// <summary>Material glyph U+E740.</summary>
    public IconDescriptor Move => Create(0xE740);
    /// <summary>Material glyph U+EB61.</summary>
    public IconDescriptor MoveDown => Create(0xEB61);
    /// <summary>Material glyph U+F715.</summary>
    public IconDescriptor MoveGroup => Create(0xF715);
    /// <summary>Material glyph U+F1FF.</summary>
    public IconDescriptor MoveItem => Create(0xF1FF);
    /// <summary>Material glyph U+E741.</summary>
    public IconDescriptor MoveLocation => Create(0xE741);
    /// <summary>Material glyph U+F714.</summary>
    public IconDescriptor MoveSelectionDown => Create(0xF714);
    /// <summary>Material glyph U+F713.</summary>
    public IconDescriptor MoveSelectionLeft => Create(0xF713);
    /// <summary>Material glyph U+F712.</summary>
    public IconDescriptor MoveSelectionRight => Create(0xF712);
    /// <summary>Material glyph U+F711.</summary>
    public IconDescriptor MoveSelectionUp => Create(0xF711);
    /// <summary>Material glyph U+E168.</summary>
    public IconDescriptor MoveToInbox => Create(0xE168);
    /// <summary>Material glyph U+EB64.</summary>
    public IconDescriptor MoveUp => Create(0xEB64);
    /// <summary>Material glyph U+E594.</summary>
    public IconDescriptor MovedLocation => Create(0xE594);
    /// <summary>Material glyph U+E404.</summary>
    public IconDescriptor Movie => Create(0xE404);
    /// <summary>Material glyph U+F840.</summary>
    public IconDescriptor MovieEdit => Create(0xF840);
    /// <summary>Material glyph U+FFF7D.</summary>
    public IconDescriptor MovieEditOff => Create(0xFFF7D);
    /// <summary>Material glyph U+E43A.</summary>
    public IconDescriptor MovieFilter => Create(0xE43A);
    /// <summary>Material glyph U+E02D.</summary>
    public IconDescriptor MovieInfo => Create(0xE02D);
    /// <summary>Material glyph U+F499.</summary>
    public IconDescriptor MovieOff => Create(0xF499);
    /// <summary>Material glyph U+F2A3.</summary>
    public IconDescriptor MovieSpeaker => Create(0xF2A3);
    /// <summary>Material glyph U+E501.</summary>
    public IconDescriptor Moving => Create(0xE501);
    /// <summary>Material glyph U+E73D.</summary>
    public IconDescriptor MovingBeds => Create(0xE73D);
    /// <summary>Material glyph U+E73E.</summary>
    public IconDescriptor MovingMinistry => Create(0xE73E);
    /// <summary>Material glyph U+E9C3.</summary>
    public IconDescriptor Mp => Create(0xE9C3);
    /// <summary>Material glyph U+E293.</summary>
    public IconDescriptor Multicooker => Create(0xE293);
    /// <summary>Material glyph U+E6DF.</summary>
    public IconDescriptor MultilineChart => Create(0xE6DF);
    /// <summary>Material glyph U+F41B.</summary>
    public IconDescriptor MultimodalHandEye => Create(0xF41B);
    /// <summary>Material glyph U+EFAB.</summary>
    public IconDescriptor MultipleAirports => Create(0xEFAB);
    /// <summary>Material glyph U+F1B9.</summary>
    public IconDescriptor MultipleStop => Create(0xF1B9);
    /// <summary>Material glyph U+EA36.</summary>
    public IconDescriptor Museum => Create(0xEA36);
    /// <summary>Material glyph U+EB1A.</summary>
    public IconDescriptor MusicCast => Create(0xEB1A);
    /// <summary>Material glyph U+F2C1.</summary>
    public IconDescriptor MusicHistory => Create(0xF2C1);
    /// <summary>Material glyph U+FFFD8.</summary>
    public IconDescriptor MusicNote2 => Create(0xFFFD8);
    /// <summary>Material glyph U+F391.</summary>
    public IconDescriptor MusicNoteAdd => Create(0xF391);
    /// <summary>Material glyph U+E440.</summary>
    public IconDescriptor MusicOff => Create(0xE440);
    /// <summary>Material glyph U+E063.</summary>
    public IconDescriptor MusicVideo => Create(0xE063);
    /// <summary>Material glyph U+F5E1.</summary>
    public IconDescriptor Mystery => Create(0xF5E1);
    /// <summary>Material glyph U+EF5C.</summary>
    public IconDescriptor Nat => Create(0xEF5C);
    /// <summary>Material glyph U+E406.</summary>
    public IconDescriptor Nature => Create(0xE406);
    /// <summary>Material glyph U+E407.</summary>
    public IconDescriptor NaturePeople => Create(0xE407);
    /// <summary>Material glyph U+E55D.</summary>
    public IconDescriptor Navigation => Create(0xE55D);
    /// <summary>Material glyph U+E569.</summary>
    public IconDescriptor NearMe => Create(0xE569);
    /// <summary>Material glyph U+F1EF.</summary>
    public IconDescriptor NearMeDisabled => Create(0xF1EF);
    /// <summary>Material glyph U+E6B7.</summary>
    public IconDescriptor Nearby => Create(0xE6B7);
    /// <summary>Material glyph U+F03B.</summary>
    public IconDescriptor NearbyError => Create(0xF03B);
    /// <summary>Material glyph U+F03C.</summary>
    public IconDescriptor NearbyOff => Create(0xF03C);
    /// <summary>Material glyph U+E10D.</summary>
    public IconDescriptor Nephrology => Create(0xE10D);
    /// <summary>Material glyph U+EBBF.</summary>
    public IconDescriptor NestAudio => Create(0xEBBF);
    /// <summary>Material glyph U+F8B7.</summary>
    public IconDescriptor NestCamFloodlight => Create(0xF8B7);
    /// <summary>Material glyph U+F11E.</summary>
    public IconDescriptor NestCamIndoor => Create(0xF11E);
    /// <summary>Material glyph U+F11F.</summary>
    public IconDescriptor NestCamIq => Create(0xF11F);
    /// <summary>Material glyph U+F120.</summary>
    public IconDescriptor NestCamIqOutdoor => Create(0xF120);
    /// <summary>Material glyph U+F8B8.</summary>
    public IconDescriptor NestCamMagnetMount => Create(0xF8B8);
    /// <summary>Material glyph U+F121.</summary>
    public IconDescriptor NestCamOutdoor => Create(0xF121);
    /// <summary>Material glyph U+F8B9.</summary>
    public IconDescriptor NestCamStand => Create(0xF8B9);
    /// <summary>Material glyph U+F8BA.</summary>
    public IconDescriptor NestCamWallMount => Create(0xF8BA);
    /// <summary>Material glyph U+EC16.</summary>
    public IconDescriptor NestCamWiredStand => Create(0xEC16);
    /// <summary>Material glyph U+F8BB.</summary>
    public IconDescriptor NestClockFarsightAnalog => Create(0xF8BB);
    /// <summary>Material glyph U+F8BC.</summary>
    public IconDescriptor NestClockFarsightDigital => Create(0xF8BC);
    /// <summary>Material glyph U+F122.</summary>
    public IconDescriptor NestConnect => Create(0xF122);
    /// <summary>Material glyph U+F123.</summary>
    public IconDescriptor NestDetect => Create(0xF123);
    /// <summary>Material glyph U+F124.</summary>
    public IconDescriptor NestDisplay => Create(0xF124);
    /// <summary>Material glyph U+F125.</summary>
    public IconDescriptor NestDisplayMax => Create(0xF125);
    /// <summary>Material glyph U+F8BD.</summary>
    public IconDescriptor NestDoorbellVisitor => Create(0xF8BD);
    /// <summary>Material glyph U+F8BE.</summary>
    public IconDescriptor NestEcoLeaf => Create(0xF8BE);
    /// <summary>Material glyph U+F27D.</summary>
    public IconDescriptor NestFarsightCool => Create(0xF27D);
    /// <summary>Material glyph U+F27C.</summary>
    public IconDescriptor NestFarsightDual => Create(0xF27C);
    /// <summary>Material glyph U+F27B.</summary>
    public IconDescriptor NestFarsightEco => Create(0xF27B);
    /// <summary>Material glyph U+F27A.</summary>
    public IconDescriptor NestFarsightHeat => Create(0xF27A);
    /// <summary>Material glyph U+F279.</summary>
    public IconDescriptor NestFarsightSeasonal => Create(0xF279);
    /// <summary>Material glyph U+F8BF.</summary>
    public IconDescriptor NestFarsightWeather => Create(0xF8BF);
    /// <summary>Material glyph U+F8C0.</summary>
    public IconDescriptor NestFoundSavings => Create(0xF8C0);
    /// <summary>Material glyph U+F126.</summary>
    public IconDescriptor NestHeatLinkE => Create(0xF126);
    /// <summary>Material glyph U+F127.</summary>
    public IconDescriptor NestHeatLinkGen3 => Create(0xF127);
    /// <summary>Material glyph U+E82C.</summary>
    public IconDescriptor NestHelloDoorbell => Create(0xE82C);
    /// <summary>Material glyph U+E789.</summary>
    public IconDescriptor NestMini => Create(0xE789);
    /// <summary>Material glyph U+F8C2.</summary>
    public IconDescriptor NestMultiRoom => Create(0xF8C2);
    /// <summary>Material glyph U+E68E.</summary>
    public IconDescriptor NestProtect => Create(0xE68E);
    /// <summary>Material glyph U+F12A.</summary>
    public IconDescriptor NestRemoteComfortSensor => Create(0xF12A);
    /// <summary>Material glyph U+F12B.</summary>
    public IconDescriptor NestSecureAlarm => Create(0xF12B);
    /// <summary>Material glyph U+F8C3.</summary>
    public IconDescriptor NestSunblock => Create(0xF8C3);
    /// <summary>Material glyph U+E68F.</summary>
    public IconDescriptor NestThermostat => Create(0xE68F);
    /// <summary>Material glyph U+F12D.</summary>
    public IconDescriptor NestThermostatEEu => Create(0xF12D);
    /// <summary>Material glyph U+F12E.</summary>
    public IconDescriptor NestThermostatGen3 => Create(0xF12E);
    /// <summary>Material glyph U+F12F.</summary>
    public IconDescriptor NestThermostatSensor => Create(0xF12F);
    /// <summary>Material glyph U+F130.</summary>
    public IconDescriptor NestThermostatSensorEu => Create(0xF130);
    /// <summary>Material glyph U+F131.</summary>
    public IconDescriptor NestThermostatZirconiumEu => Create(0xF131);
    /// <summary>Material glyph U+F8C4.</summary>
    public IconDescriptor NestTrueRadiant => Create(0xF8C4);
    /// <summary>Material glyph U+F8C5.</summary>
    public IconDescriptor NestWakeOnApproach => Create(0xF8C5);
    /// <summary>Material glyph U+F8C6.</summary>
    public IconDescriptor NestWakeOnPress => Create(0xF8C6);
    /// <summary>Material glyph U+F132.</summary>
    public IconDescriptor NestWifiGale => Create(0xF132);
    /// <summary>Material glyph U+F133.</summary>
    public IconDescriptor NestWifiMistral => Create(0xF133);
    /// <summary>Material glyph U+F134.</summary>
    public IconDescriptor NestWifiPoint => Create(0xF134);
    /// <summary>Material glyph U+F56B.</summary>
    public IconDescriptor NestWifiPro => Create(0xF56B);
    /// <summary>Material glyph U+F56A.</summary>
    public IconDescriptor NestWifiPro2 => Create(0xF56A);
    /// <summary>Material glyph U+E1B9.</summary>
    public IconDescriptor NetworkCell => Create(0xE1B9);
    /// <summary>Material glyph U+E640.</summary>
    public IconDescriptor NetworkCheck => Create(0xE640);
    /// <summary>Material glyph U+F371.</summary>
    public IconDescriptor NetworkIntelNode => Create(0xF371);
    /// <summary>Material glyph U+EFAC.</summary>
    public IconDescriptor NetworkIntelligence => Create(0xEFAC);
    /// <summary>Material glyph U+F5F6.</summary>
    public IconDescriptor NetworkIntelligenceHistory => Create(0xF5F6);
    /// <summary>Material glyph U+F5F5.</summary>
    public IconDescriptor NetworkIntelligenceUpdate => Create(0xF5F5);
    /// <summary>Material glyph U+E61A.</summary>
    public IconDescriptor NetworkLocked => Create(0xE61A);
    /// <summary>Material glyph U+F7AB.</summary>
    public IconDescriptor NetworkManage => Create(0xF7AB);
    /// <summary>Material glyph U+F56E.</summary>
    public IconDescriptor NetworkNode => Create(0xF56E);
    /// <summary>Material glyph U+EBCA.</summary>
    public IconDescriptor NetworkPing => Create(0xEBCA);
    /// <summary>Material glyph U+E1BA.</summary>
    public IconDescriptor NetworkWifi => Create(0xE1BA);
    /// <summary>Material glyph U+EBE4.</summary>
    public IconDescriptor NetworkWifi1Bar => Create(0xEBE4);
    /// <summary>Material glyph U+F58F.</summary>
    public IconDescriptor NetworkWifi1BarLocked => Create(0xF58F);
    /// <summary>Material glyph U+EBD6.</summary>
    public IconDescriptor NetworkWifi2Bar => Create(0xEBD6);
    /// <summary>Material glyph U+F58E.</summary>
    public IconDescriptor NetworkWifi2BarLocked => Create(0xF58E);
    /// <summary>Material glyph U+EBE1.</summary>
    public IconDescriptor NetworkWifi3Bar => Create(0xEBE1);
    /// <summary>Material glyph U+F58D.</summary>
    public IconDescriptor NetworkWifi3BarLocked => Create(0xF58D);
    /// <summary>Material glyph U+F532.</summary>
    public IconDescriptor NetworkWifiLocked => Create(0xF532);
    /// <summary>Material glyph U+E10E.</summary>
    public IconDescriptor Neurology => Create(0xE10E);
    /// <summary>Material glyph U+E609.</summary>
    public IconDescriptor NewLabel => Create(0xE609);
    /// <summary>Material glyph U+EF76.</summary>
    public IconDescriptor NewReleases => Create(0xEF76);
    /// <summary>Material glyph U+F710.</summary>
    public IconDescriptor NewWindow => Create(0xF710);
    /// <summary>Material glyph U+E032.</summary>
    public IconDescriptor News => Create(0xE032);
    /// <summary>Material glyph U+EFAD.</summary>
    public IconDescriptor Newsmode => Create(0xEFAD);
    /// <summary>Material glyph U+EB81.</summary>
    public IconDescriptor Newspaper => Create(0xEB81);
    /// <summary>Material glyph U+E9C4.</summary>
    public IconDescriptor Newsstand => Create(0xE9C4);
    /// <summary>Material glyph U+EF5D.</summary>
    public IconDescriptor NextPlan => Create(0xEF5D);
    /// <summary>Material glyph U+E16A.</summary>
    public IconDescriptor NextWeek => Create(0xE16A);
    /// <summary>Material glyph U+E1BB.</summary>
    public IconDescriptor Nfc => Create(0xE1BB);
    /// <summary>Material glyph U+F369.</summary>
    public IconDescriptor NfcOff => Create(0xF369);
    /// <summary>Material glyph U+F1F1.</summary>
    public IconDescriptor NightShelter => Create(0xF1F1);
    /// <summary>Material glyph U+F1D7.</summary>
    public IconDescriptor NightSightAuto => Create(0xF1D7);
    /// <summary>Material glyph U+F1F9.</summary>
    public IconDescriptor NightSightAutoOff => Create(0xF1F9);
    /// <summary>Material glyph U+F6C3.</summary>
    public IconDescriptor NightSightMax => Create(0xF6C3);
    /// <summary>Material glyph U+EA62.</summary>
    public IconDescriptor Nightlife => Create(0xEA62);
    /// <summary>Material glyph U+F03D.</summary>
    public IconDescriptor Nightlight => Create(0xF03D);
    /// <summary>Material glyph U+F174.</summary>
    public IconDescriptor NightsStay => Create(0xF174);
    /// <summary>Material glyph U+F03E.</summary>
    public IconDescriptor NoAccounts => Create(0xF03E);
    /// <summary>Material glyph U+F8FE.</summary>
    public IconDescriptor NoAdultContent => Create(0xF8FE);
    /// <summary>Material glyph U+F237.</summary>
    public IconDescriptor NoBackpack => Create(0xF237);
    /// <summary>Material glyph U+EBF0.</summary>
    public IconDescriptor NoCrash => Create(0xEBF0);
    /// <summary>Material glyph U+F1A5.</summary>
    public IconDescriptor NoDrinks => Create(0xF1A5);
    /// <summary>Material glyph U+F03F.</summary>
    public IconDescriptor NoEncryption => Create(0xF03F);
    /// <summary>Material glyph U+F1A6.</summary>
    public IconDescriptor NoFlash => Create(0xF1A6);
    /// <summary>Material glyph U+F1A7.</summary>
    public IconDescriptor NoFood => Create(0xF1A7);
    /// <summary>Material glyph U+F23B.</summary>
    public IconDescriptor NoLuggage => Create(0xF23B);
    /// <summary>Material glyph U+F1D6.</summary>
    public IconDescriptor NoMeals => Create(0xF1D6);
    /// <summary>Material glyph U+EB4E.</summary>
    public IconDescriptor NoMeetingRoom => Create(0xEB4E);
    /// <summary>Material glyph U+F1A8.</summary>
    public IconDescriptor NoPhotography => Create(0xF1A8);
    /// <summary>Material glyph U+E1CE.</summary>
    public IconDescriptor NoSim => Create(0xE1CE);
    /// <summary>Material glyph U+E710.</summary>
    public IconDescriptor NoSound => Create(0xE710);
    /// <summary>Material glyph U+F1AF.</summary>
    public IconDescriptor NoStroller => Create(0xF1AF);
    /// <summary>Material glyph U+F1D5.</summary>
    public IconDescriptor NoTransfer => Create(0xF1D5);
    /// <summary>Material glyph U+EBEC.</summary>
    public IconDescriptor NoiseAware => Create(0xEBEC);
    /// <summary>Material glyph U+EBF3.</summary>
    public IconDescriptor NoiseControlOff => Create(0xEBF3);
    /// <summary>Material glyph U+F8A8.</summary>
    public IconDescriptor NoiseControlOn => Create(0xF8A8);
    /// <summary>Material glyph U+E50E.</summary>
    public IconDescriptor NordicWalking => Create(0xE50E);
    /// <summary>Material glyph U+F1E0.</summary>
    public IconDescriptor North => Create(0xF1E0);
    /// <summary>Material glyph U+F1E1.</summary>
    public IconDescriptor NorthEast => Create(0xF1E1);
    /// <summary>Material glyph U+F1E2.</summary>
    public IconDescriptor NorthWest => Create(0xF1E2);
    /// <summary>Material glyph U+F0FE.</summary>
    public IconDescriptor NotAccessible => Create(0xF0FE);
    /// <summary>Material glyph U+F54A.</summary>
    public IconDescriptor NotAccessibleForward => Create(0xF54A);
    /// <summary>Material glyph U+E575.</summary>
    public IconDescriptor NotListedLocation => Create(0xE575);
    /// <summary>Material glyph U+F0D1.</summary>
    public IconDescriptor NotStarted => Create(0xF0D1);
    /// <summary>Material glyph U+E89C.</summary>
    public IconDescriptor NoteAdd => Create(0xE89C);
    /// <summary>Material glyph U+F040.</summary>
    public IconDescriptor NoteAlt => Create(0xF040);
    /// <summary>Material glyph U+F562.</summary>
    public IconDescriptor NoteStack => Create(0xF562);
    /// <summary>Material glyph U+F563.</summary>
    public IconDescriptor NoteStackAdd => Create(0xF563);
    /// <summary>Material glyph U+E26C.</summary>
    public IconDescriptor Notes => Create(0xE26C);
    /// <summary>Material glyph U+E399.</summary>
    public IconDescriptor NotificationAdd => Create(0xE399);
    /// <summary>Material glyph U+EEC1.</summary>
    public IconDescriptor NotificationAudio => Create(0xEEC1);
    /// <summary>Material glyph U+EEC0.</summary>
    public IconDescriptor NotificationAudioOff => Create(0xEEC0);
    /// <summary>Material glyph U+E004.</summary>
    public IconDescriptor NotificationImportant => Create(0xE004);
    /// <summary>Material glyph U+E6C2.</summary>
    public IconDescriptor NotificationMultiple => Create(0xE6C2);
    /// <summary>Material glyph U+F367.</summary>
    public IconDescriptor NotificationSettings => Create(0xF367);
    /// <summary>Material glyph U+F353.</summary>
    public IconDescriptor NotificationSound => Create(0xF353);
    /// <summary>Material glyph U+E7F5.</summary>
    public IconDescriptor Notifications => Create(0xE7F5);
    /// <summary>Material glyph U+E7F7.</summary>
    public IconDescriptor NotificationsActive => Create(0xE7F7);
    /// <summary>Material glyph U+E7F6.</summary>
    public IconDescriptor NotificationsOff => Create(0xE7F6);
    /// <summary>Material glyph U+E7F8.</summary>
    public IconDescriptor NotificationsPaused => Create(0xE7F8);
    /// <summary>Material glyph U+F4FE.</summary>
    public IconDescriptor NotificationsUnread => Create(0xF4FE);
    /// <summary>Material glyph U+EAC7.</summary>
    public IconDescriptor Numbers => Create(0xEAC7);
    /// <summary>Material glyph U+E110.</summary>
    public IconDescriptor Nutrition => Create(0xE110);
    /// <summary>Material glyph U+E6E8.</summary>
    public IconDescriptor Ods => Create(0xE6E8);
    /// <summary>Material glyph U+E6E9.</summary>
    public IconDescriptor Odt => Create(0xE6E9);
    /// <summary>Material glyph U+E932.</summary>
    public IconDescriptor OfflineBolt => Create(0xE932);
    /// <summary>Material glyph U+E90A.</summary>
    public IconDescriptor OfflinePin => Create(0xE90A);
    /// <summary>Material glyph U+F4D0.</summary>
    public IconDescriptor OfflinePinOff => Create(0xF4D0);
    /// <summary>Material glyph U+EC15.</summary>
    public IconDescriptor OilBarrel => Create(0xEC15);
    /// <summary>Material glyph U+F281.</summary>
    public IconDescriptor Okonomiyaki => Create(0xF281);
    /// <summary>Material glyph U+EBFD.</summary>
    public IconDescriptor OnDeviceTraining => Create(0xEBFD);
    /// <summary>Material glyph U+E6C3.</summary>
    public IconDescriptor OnHubDevice => Create(0xE6C3);
    /// <summary>Material glyph U+E114.</summary>
    public IconDescriptor Oncology => Create(0xE114);
    /// <summary>Material glyph U+F0EB.</summary>
    public IconDescriptor OnlinePrediction => Create(0xF0EB);
    /// <summary>Material glyph U+F6F8.</summary>
    public IconDescriptor Onsen => Create(0xF6F8);
    /// <summary>Material glyph U+E91C.</summary>
    public IconDescriptor Opacity => Create(0xE91C);
    /// <summary>Material glyph U+E89D.</summary>
    public IconDescriptor OpenInBrowser => Create(0xE89D);
    /// <summary>Material glyph U+F1CE.</summary>
    public IconDescriptor OpenInFull => Create(0xF1CE);
    /// <summary>Material glyph U+F70F.</summary>
    public IconDescriptor OpenInNewDown => Create(0xF70F);
    /// <summary>Material glyph U+E4F6.</summary>
    public IconDescriptor OpenInNewOff => Create(0xE4F6);
    /// <summary>Material glyph U+EFAE.</summary>
    public IconDescriptor OpenJam => Create(0xEFAE);
    /// <summary>Material glyph U+F4B7.</summary>
    public IconDescriptor OpenRun => Create(0xF4B7);
    /// <summary>Material glyph U+E89F.</summary>
    public IconDescriptor OpenWith => Create(0xE89F);
    /// <summary>Material glyph U+E115.</summary>
    public IconDescriptor Ophthalmology => Create(0xE115);
    /// <summary>Material glyph U+E116.</summary>
    public IconDescriptor OralDisease => Create(0xE116);
    /// <summary>Material glyph U+F426.</summary>
    public IconDescriptor Orbit => Create(0xF426);
    /// <summary>Material glyph U+F812.</summary>
    public IconDescriptor OrderApprove => Create(0xF812);
    /// <summary>Material glyph U+F811.</summary>
    public IconDescriptor OrderPlay => Create(0xF811);
    /// <summary>Material glyph U+EB14.</summary>
    public IconDescriptor Orders => Create(0xEB14);
    /// <summary>Material glyph U+F897.</summary>
    public IconDescriptor Orthopedics => Create(0xF897);
    /// <summary>Material glyph U+E47B.</summary>
    public IconDescriptor OtherAdmission => Create(0xE47B);
    /// <summary>Material glyph U+E58C.</summary>
    public IconDescriptor OtherHouses => Create(0xE58C);
    /// <summary>Material glyph U+E1CA.</summary>
    public IconDescriptor Outbound => Create(0xE1CA);
    /// <summary>Material glyph U+EF5F.</summary>
    public IconDescriptor Outbox => Create(0xEF5F);
    /// <summary>Material glyph U+EB17.</summary>
    public IconDescriptor OutboxAlt => Create(0xEB17);
    /// <summary>Material glyph U+E205.</summary>
    public IconDescriptor OutdoorGarden => Create(0xE205);
    /// <summary>Material glyph U+EA47.</summary>
    public IconDescriptor OutdoorGrill => Create(0xEA47);
    /// <summary>Material glyph U+F0D2.</summary>
    public IconDescriptor OutgoingMail => Create(0xF0D2);
    /// <summary>Material glyph U+F1D4.</summary>
    public IconDescriptor Outlet => Create(0xF1D4);
    /// <summary>Material glyph U+E118.</summary>
    public IconDescriptor Outpatient => Create(0xE118);
    /// <summary>Material glyph U+E119.</summary>
    public IconDescriptor OutpatientMed => Create(0xE119);
    /// <summary>Material glyph U+EBBE.</summary>
    public IconDescriptor Output => Create(0xEBBE);
    /// <summary>Material glyph U+F70E.</summary>
    public IconDescriptor OutputCircle => Create(0xF70E);
    /// <summary>Material glyph U+E9C7.</summary>
    public IconDescriptor Oven => Create(0xE9C7);
    /// <summary>Material glyph U+E843.</summary>
    public IconDescriptor OvenGen => Create(0xE843);
    /// <summary>Material glyph U+E4A7.</summary>
    public IconDescriptor Overview => Create(0xE4A7);
    /// <summary>Material glyph U+F7D4.</summary>
    public IconDescriptor OverviewKey => Create(0xF7D4);
    /// <summary>Material glyph U+F3B4.</summary>
    public IconDescriptor Owl => Create(0xF3B4);
    /// <summary>Material glyph U+E4DE.</summary>
    public IconDescriptor OxygenSaturation => Create(0xE4DE);
    /// <summary>Material glyph U+F52A.</summary>
    public IconDescriptor P2P => Create(0xF52A);
    /// <summary>Material glyph U+F6B8.</summary>
    public IconDescriptor Pace => Create(0xF6B8);
    /// <summary>Material glyph U+E656.</summary>
    public IconDescriptor Pacemaker => Create(0xE656);
    /// <summary>Material glyph U+E48F.</summary>
    public IconDescriptor Package => Create(0xE48F);
    /// <summary>Material glyph U+F569.</summary>
    public IconDescriptor Package2 => Create(0xF569);
    /// <summary>Material glyph U+E9C8.</summary>
    public IconDescriptor Padding => Create(0xE9C8);
    /// <summary>Material glyph U+F2A7.</summary>
    public IconDescriptor Padel => Create(0xF2A7);
    /// <summary>Material glyph U+E731.</summary>
    public IconDescriptor PageControl => Create(0xE731);
    /// <summary>Material glyph U+F383.</summary>
    public IconDescriptor PageFooter => Create(0xF383);
    /// <summary>Material glyph U+F384.</summary>
    public IconDescriptor PageHeader => Create(0xF384);
    /// <summary>Material glyph U+F614.</summary>
    public IconDescriptor PageInfo => Create(0xF614);
    /// <summary>Material glyph U+EEFB.</summary>
    public IconDescriptor PageMenuIos => Create(0xEEFB);
    /// <summary>Material glyph U+F509.</summary>
    public IconDescriptor Pageless => Create(0xF509);
    /// <summary>Material glyph U+E7F9.</summary>
    public IconDescriptor Pages => Create(0xE7F9);
    /// <summary>Material glyph U+E8A0.</summary>
    public IconDescriptor Pageview => Create(0xE8A0);
    /// <summary>Material glyph U+F041.</summary>
    public IconDescriptor Paid => Create(0xF041);
    /// <summary>Material glyph U+F86A.</summary>
    public IconDescriptor Pallet => Create(0xF86A);
    /// <summary>Material glyph U+E925.</summary>
    public IconDescriptor PanTool => Create(0xE925);
    /// <summary>Material glyph U+EBB9.</summary>
    public IconDescriptor PanToolAlt => Create(0xEBB9);
    /// <summary>Material glyph U+F655.</summary>
    public IconDescriptor PanZoom => Create(0xF655);
    /// <summary>Material glyph U+E691.</summary>
    public IconDescriptor Panorama => Create(0xE691);
    /// <summary>Material glyph U+E40C.</summary>
    public IconDescriptor PanoramaFishEye => Create(0xE40C);
    /// <summary>Material glyph U+E40D.</summary>
    public IconDescriptor PanoramaHorizontal => Create(0xE40D);
    /// <summary>Material glyph U+E9C9.</summary>
    public IconDescriptor PanoramaPhotosphere => Create(0xE9C9);
    /// <summary>Material glyph U+E40E.</summary>
    public IconDescriptor PanoramaVertical => Create(0xE40E);
    /// <summary>Material glyph U+E40F.</summary>
    public IconDescriptor PanoramaWideAngle => Create(0xE40F);
    /// <summary>Material glyph U+E50F.</summary>
    public IconDescriptor Paragliding => Create(0xE50F);
    /// <summary>Material glyph U+F22D.</summary>
    public IconDescriptor ParentChildDining => Create(0xF22D);
    /// <summary>Material glyph U+EA63.</summary>
    public IconDescriptor Park => Create(0xEA63);
    /// <summary>Material glyph U+F28A.</summary>
    public IconDescriptor ParkingMeter => Create(0xF28A);
    /// <summary>Material glyph U+F289.</summary>
    public IconDescriptor ParkingSign => Create(0xF289);
    /// <summary>Material glyph U+F288.</summary>
    public IconDescriptor ParkingValet => Create(0xF288);
    /// <summary>Material glyph U+F172.</summary>
    public IconDescriptor PartlyCloudyDay => Create(0xF172);
    /// <summary>Material glyph U+F7F9.</summary>
    public IconDescriptor PartnerExchange => Create(0xF7F9);
    /// <summary>Material glyph U+EF2E.</summary>
    public IconDescriptor PartnerHeart => Create(0xEF2E);
    /// <summary>Material glyph U+EFAF.</summary>
    public IconDescriptor PartnerReports => Create(0xEFAF);
    /// <summary>Material glyph U+E7FA.</summary>
    public IconDescriptor PartyMode => Create(0xE7FA);
    /// <summary>Material glyph U+F87F.</summary>
    public IconDescriptor Passkey => Create(0xF87F);
    /// <summary>Material glyph U+EEC4.</summary>
    public IconDescriptor Passport => Create(0xEEC4);
    /// <summary>Material glyph U+F042.</summary>
    public IconDescriptor Password => Create(0xF042);
    /// <summary>Material glyph U+F4A9.</summary>
    public IconDescriptor Password2 => Create(0xF4A9);
    /// <summary>Material glyph U+F4A8.</summary>
    public IconDescriptor Password2Off => Create(0xF4A8);
    /// <summary>Material glyph U+E653.</summary>
    public IconDescriptor PatientList => Create(0xE653);
    /// <summary>Material glyph U+F043.</summary>
    public IconDescriptor Pattern => Create(0xF043);
    /// <summary>Material glyph U+E034.</summary>
    public IconDescriptor Pause => Create(0xE034);
    /// <summary>Material glyph U+E1A2.</summary>
    public IconDescriptor PauseCircle => Create(0xE1A2);
    /// <summary>Material glyph U+E0EA.</summary>
    public IconDescriptor PausePresentation => Create(0xE0EA);
    /// <summary>Material glyph U+F2C0.</summary>
    public IconDescriptor PaymentArrowDown => Create(0xF2C0);
    /// <summary>Material glyph U+F2A1.</summary>
    public IconDescriptor PaymentCard => Create(0xF2A1);
    /// <summary>Material glyph U+EF63.</summary>
    public IconDescriptor Payments => Create(0xEF63);
    /// <summary>Material glyph U+EB29.</summary>
    public IconDescriptor PedalBike => Create(0xEB29);
    /// <summary>Material glyph U+E11D.</summary>
    public IconDescriptor Pediatrics => Create(0xE11D);
    /// <summary>Material glyph U+F755.</summary>
    public IconDescriptor PenSize1 => Create(0xF755);
    /// <summary>Material glyph U+F754.</summary>
    public IconDescriptor PenSize2 => Create(0xF754);
    /// <summary>Material glyph U+F753.</summary>
    public IconDescriptor PenSize3 => Create(0xF753);
    /// <summary>Material glyph U+F752.</summary>
    public IconDescriptor PenSize4 => Create(0xF752);
    /// <summary>Material glyph U+F751.</summary>
    public IconDescriptor PenSize5 => Create(0xF751);
    /// <summary>Material glyph U+EF64.</summary>
    public IconDescriptor Pending => Create(0xEF64);
    /// <summary>Material glyph U+F1BB.</summary>
    public IconDescriptor PendingActions => Create(0xF1BB);
    /// <summary>Material glyph U+EB50.</summary>
    public IconDescriptor Pentagon => Create(0xEB50);
    /// <summary>Material glyph U+FFEB1.</summary>
    public IconDescriptor PeopleSizeDecrease => Create(0xFFEB1);
    /// <summary>Material glyph U+FFEB0.</summary>
    public IconDescriptor PeopleSizeIncrease => Create(0xFFEB0);
    /// <summary>Material glyph U+EB58.</summary>
    public IconDescriptor Percent => Create(0xEB58);
    /// <summary>Material glyph U+F244.</summary>
    public IconDescriptor PercentDiscount => Create(0xF244);
    /// <summary>Material glyph U+E51A.</summary>
    public IconDescriptor PerformanceMax => Create(0xE51A);
    /// <summary>Material glyph U+E203.</summary>
    public IconDescriptor Pergola => Create(0xE203);
    /// <summary>Material glyph U+E8A2.</summary>
    public IconDescriptor PermCameraMic => Create(0xE8A2);
    /// <summary>Material glyph U+E8A3.</summary>
    public IconDescriptor PermContactCalendar => Create(0xE8A3);
    /// <summary>Material glyph U+E8A4.</summary>
    public IconDescriptor PermDataSetting => Create(0xE8A4);
    /// <summary>Material glyph U+F0D3.</summary>
    public IconDescriptor PermIdentity => Create(0xF0D3);
    /// <summary>Material glyph U+E8A7.</summary>
    public IconDescriptor PermMedia => Create(0xE8A7);
    /// <summary>Material glyph U+E8A8.</summary>
    public IconDescriptor PermPhoneMsg => Create(0xE8A8);
    /// <summary>Material glyph U+E8A9.</summary>
    public IconDescriptor PermScanWifi => Create(0xE8A9);
    /// <summary>Material glyph U+F8E4.</summary>
    public IconDescriptor Person2 => Create(0xF8E4);
    /// <summary>Material glyph U+F8E5.</summary>
    public IconDescriptor Person3 => Create(0xF8E5);
    /// <summary>Material glyph U+F8E6.</summary>
    public IconDescriptor Person4 => Create(0xF8E6);
    /// <summary>Material glyph U+EA4D.</summary>
    public IconDescriptor PersonAdd => Create(0xEA4D);
    /// <summary>Material glyph U+E9CB.</summary>
    public IconDescriptor PersonAddDisabled => Create(0xE9CB);
    /// <summary>Material glyph U+F567.</summary>
    public IconDescriptor PersonAlert => Create(0xF567);
    /// <summary>Material glyph U+F5A3.</summary>
    public IconDescriptor PersonApron => Create(0xF5A3);
    /// <summary>Material glyph U+F5E8.</summary>
    public IconDescriptor PersonBook => Create(0xF5E8);
    /// <summary>Material glyph U+F566.</summary>
    public IconDescriptor PersonCancel => Create(0xF566);
    /// <summary>Material glyph U+F7FE.</summary>
    public IconDescriptor PersonCelebrate => Create(0xF7FE);
    /// <summary>Material glyph U+F565.</summary>
    public IconDescriptor PersonCheck => Create(0xF565);
    /// <summary>Material glyph U+F4FA.</summary>
    public IconDescriptor PersonEdit => Create(0xF4FA);
    /// <summary>Material glyph U+FFE9E.</summary>
    public IconDescriptor PersonEye => Create(0xFFE9E);
    /// <summary>Material glyph U+F290.</summary>
    public IconDescriptor PersonHeart => Create(0xF290);
    /// <summary>Material glyph U+E510.</summary>
    public IconDescriptor PersonOff => Create(0xE510);
    /// <summary>Material glyph U+E55A.</summary>
    public IconDescriptor PersonPin => Create(0xE55A);
    /// <summary>Material glyph U+E56A.</summary>
    public IconDescriptor PersonPinCircle => Create(0xE56A);
    /// <summary>Material glyph U+F7FD.</summary>
    public IconDescriptor PersonPlay => Create(0xF7FD);
    /// <summary>Material glyph U+F59A.</summary>
    public IconDescriptor PersonRaisedHand => Create(0xF59A);
    /// <summary>Material glyph U+EF66.</summary>
    public IconDescriptor PersonRemove => Create(0xEF66);
    /// <summary>Material glyph U+F106.</summary>
    public IconDescriptor PersonSearch => Create(0xF106);
    /// <summary>Material glyph U+E384.</summary>
    public IconDescriptor PersonShield => Create(0xE384);
    /// <summary>Material glyph U+EEBD.</summary>
    public IconDescriptor PersonText => Create(0xEEBD);
    /// <summary>Material glyph U+EB0E.</summary>
    public IconDescriptor PersonalBag => Create(0xEB0E);
    /// <summary>Material glyph U+EB0F.</summary>
    public IconDescriptor PersonalBagOff => Create(0xEB0F);
    /// <summary>Material glyph U+EB10.</summary>
    public IconDescriptor PersonalBagQuestion => Create(0xEB10);
    /// <summary>Material glyph U+E6DA.</summary>
    public IconDescriptor PersonalInjury => Create(0xE6DA);
    /// <summary>Material glyph U+E703.</summary>
    public IconDescriptor PersonalPlaces => Create(0xE703);
    /// <summary>Material glyph U+E63B.</summary>
    public IconDescriptor PersonalVideo => Create(0xE63B);
    /// <summary>Material glyph U+F0FA.</summary>
    public IconDescriptor PestControl => Create(0xF0FA);
    /// <summary>Material glyph U+F0FD.</summary>
    public IconDescriptor PestControlRodent => Create(0xF0FD);
    /// <summary>Material glyph U+EFB1.</summary>
    public IconDescriptor PetSupplies => Create(0xEFB1);
    /// <summary>Material glyph U+E91D.</summary>
    public IconDescriptor Pets => Create(0xE91D);
    /// <summary>Material glyph U+EAD7.</summary>
    public IconDescriptor Phishing => Create(0xEAD7);
    /// <summary>Material glyph U+E61B.</summary>
    public IconDescriptor PhoneBluetoothSpeaker => Create(0xE61B);
    /// <summary>Material glyph U+E649.</summary>
    public IconDescriptor PhoneCallback => Create(0xE649);
    /// <summary>Material glyph U+FFF9D.</summary>
    public IconDescriptor PhoneCancel => Create(0xFFF9D);
    /// <summary>Material glyph U+E9CC.</summary>
    public IconDescriptor PhoneDisabled => Create(0xE9CC);
    /// <summary>Material glyph U+E9CD.</summary>
    public IconDescriptor PhoneEnabled => Create(0xE9CD);
    /// <summary>Material glyph U+E61C.</summary>
    public IconDescriptor PhoneForwarded => Create(0xE61C);
    /// <summary>Material glyph U+E61D.</summary>
    public IconDescriptor PhoneInTalk => Create(0xE61D);
    /// <summary>Material glyph U+E61E.</summary>
    public IconDescriptor PhoneLocked => Create(0xE61E);
    /// <summary>Material glyph U+E61F.</summary>
    public IconDescriptor PhoneMissed => Create(0xE61F);
    /// <summary>Material glyph U+E620.</summary>
    public IconDescriptor PhonePaused => Create(0xE620);
    /// <summary>Material glyph U+E693.</summary>
    public IconDescriptor Photo => Create(0xE693);
    /// <summary>Material glyph U+E411.</summary>
    public IconDescriptor PhotoAlbum => Create(0xE411);
    /// <summary>Material glyph U+F530.</summary>
    public IconDescriptor PhotoAutoMerge => Create(0xF530);
    /// <summary>Material glyph U+EF68.</summary>
    public IconDescriptor PhotoCameraBack => Create(0xEF68);
    /// <summary>Material glyph U+EF69.</summary>
    public IconDescriptor PhotoCameraFront => Create(0xEF69);
    /// <summary>Material glyph U+E43B.</summary>
    public IconDescriptor PhotoFilter => Create(0xE43B);
    /// <summary>Material glyph U+F0D9.</summary>
    public IconDescriptor PhotoFrame => Create(0xF0D9);
    /// <summary>Material glyph U+E413.</summary>
    public IconDescriptor PhotoLibrary => Create(0xE413);
    /// <summary>Material glyph U+EFB2.</summary>
    public IconDescriptor PhotoPrints => Create(0xEFB2);
    /// <summary>Material glyph U+E433.</summary>
    public IconDescriptor PhotoSizeSelectLarge => Create(0xE433);
    /// <summary>Material glyph U+E434.</summary>
    public IconDescriptor PhotoSizeSelectSmall => Create(0xE434);
    /// <summary>Material glyph U+EB8F.</summary>
    public IconDescriptor Php => Create(0xEB8F);
    /// <summary>Material glyph U+E11E.</summary>
    public IconDescriptor PhysicalTherapy => Create(0xE11E);
    /// <summary>Material glyph U+E521.</summary>
    public IconDescriptor Piano => Create(0xE521);
    /// <summary>Material glyph U+E520.</summary>
    public IconDescriptor PianoOff => Create(0xE520);
    /// <summary>Material glyph U+F2A6.</summary>
    public IconDescriptor Pickleball => Create(0xF2A6);
    /// <summary>Material glyph U+E415.</summary>
    public IconDescriptor PictureAsPdf => Create(0xE415);
    /// <summary>Material glyph U+E8AA.</summary>
    public IconDescriptor PictureInPicture => Create(0xE8AA);
    /// <summary>Material glyph U+E911.</summary>
    public IconDescriptor PictureInPictureAlt => Create(0xE911);
    /// <summary>Material glyph U+F550.</summary>
    public IconDescriptor PictureInPictureCenter => Create(0xF550);
    /// <summary>Material glyph U+F54F.</summary>
    public IconDescriptor PictureInPictureLarge => Create(0xF54F);
    /// <summary>Material glyph U+F54E.</summary>
    public IconDescriptor PictureInPictureMedium => Create(0xF54E);
    /// <summary>Material glyph U+F517.</summary>
    public IconDescriptor PictureInPictureMobile => Create(0xF517);
    /// <summary>Material glyph U+F52F.</summary>
    public IconDescriptor PictureInPictureOff => Create(0xF52F);
    /// <summary>Material glyph U+F54D.</summary>
    public IconDescriptor PictureInPictureSmall => Create(0xF54D);
    /// <summary>Material glyph U+F0DA.</summary>
    public IconDescriptor PieChart => Create(0xF0DA);
    /// <summary>Material glyph U+E11F.</summary>
    public IconDescriptor Pill => Create(0xE11F);
    /// <summary>Material glyph U+F809.</summary>
    public IconDescriptor PillOff => Create(0xF809);
    /// <summary>Material glyph U+F045.</summary>
    public IconDescriptor Pin => Create(0xF045);
    /// <summary>Material glyph U+E55E.</summary>
    public IconDescriptor PinDrop => Create(0xE55E);
    /// <summary>Material glyph U+E767.</summary>
    public IconDescriptor PinEnd => Create(0xE767);
    /// <summary>Material glyph U+FFF2E.</summary>
    public IconDescriptor PinHistory => Create(0xFFF2E);
    /// <summary>Material glyph U+E763.</summary>
    public IconDescriptor PinInvoke => Create(0xE763);
    /// <summary>Material glyph U+FFF2D.</summary>
    public IconDescriptor PinRoad => Create(0xFFF2D);
    /// <summary>Material glyph U+FFEEB.</summary>
    public IconDescriptor PinRoad2 => Create(0xFFEEB);
    /// <summary>Material glyph U+F3AB.</summary>
    public IconDescriptor Pinboard => Create(0xF3AB);
    /// <summary>Material glyph U+F3AC.</summary>
    public IconDescriptor PinboardUnread => Create(0xF3AC);
    /// <summary>Material glyph U+EB38.</summary>
    public IconDescriptor Pinch => Create(0xEB38);
    /// <summary>Material glyph U+F1FA.</summary>
    public IconDescriptor PinchZoomIn => Create(0xF1FA);
    /// <summary>Material glyph U+F1FB.</summary>
    public IconDescriptor PinchZoomOut => Create(0xF1FB);
    /// <summary>Material glyph U+F64D.</summary>
    public IconDescriptor Pip => Create(0xF64D);
    /// <summary>Material glyph U+F70D.</summary>
    public IconDescriptor PipExit => Create(0xF70D);
    /// <summary>Material glyph U+E9CE.</summary>
    public IconDescriptor PivotTableChart => Create(0xE9CE);
    /// <summary>Material glyph U+F1F0.</summary>
    public IconDescriptor PlaceItem => Create(0xF1F0);
    /// <summary>Material glyph U+EA5A.</summary>
    public IconDescriptor Plagiarism => Create(0xEA5A);
    /// <summary>Material glyph U+F2AC.</summary>
    public IconDescriptor PlaneContrails => Create(0xF2AC);
    /// <summary>Material glyph U+F387.</summary>
    public IconDescriptor Planet => Create(0xF387);
    /// <summary>Material glyph U+E692.</summary>
    public IconDescriptor PlannerBannerAdPt => Create(0xE692);
    /// <summary>Material glyph U+E694.</summary>
    public IconDescriptor PlannerReview => Create(0xE694);
    /// <summary>Material glyph U+E037.</summary>
    public IconDescriptor PlayArrow => Create(0xE037);
    /// <summary>Material glyph U+E1C4.</summary>
    public IconDescriptor PlayCircle => Create(0xE1C4);
    /// <summary>Material glyph U+EF6A.</summary>
    public IconDescriptor PlayDisabled => Create(0xEF6A);
    /// <summary>Material glyph U+E906.</summary>
    public IconDescriptor PlayForWork => Create(0xE906);
    /// <summary>Material glyph U+F047.</summary>
    public IconDescriptor PlayLesson => Create(0xF047);
    /// <summary>Material glyph U+F137.</summary>
    public IconDescriptor PlayPause => Create(0xF137);
    /// <summary>Material glyph U+F7FC.</summary>
    public IconDescriptor PlayShapes => Create(0xF7FC);
    /// <summary>Material glyph U+F28E.</summary>
    public IconDescriptor Playground => Create(0xF28E);
    /// <summary>Material glyph U+F28F.</summary>
    public IconDescriptor Playground2 => Create(0xF28F);
    /// <summary>Material glyph U+F5DC.</summary>
    public IconDescriptor PlayingCards => Create(0xF5DC);
    /// <summary>Material glyph U+E03B.</summary>
    public IconDescriptor PlaylistAdd => Create(0xE03B);
    /// <summary>Material glyph U+E065.</summary>
    public IconDescriptor PlaylistAddCheck => Create(0xE065);
    /// <summary>Material glyph U+E7E6.</summary>
    public IconDescriptor PlaylistAddCheckCircle => Create(0xE7E6);
    /// <summary>Material glyph U+E7E5.</summary>
    public IconDescriptor PlaylistAddCircle => Create(0xE7E5);
    /// <summary>Material glyph U+E05F.</summary>
    public IconDescriptor PlaylistPlay => Create(0xE05F);
    /// <summary>Material glyph U+EB80.</summary>
    public IconDescriptor PlaylistRemove => Create(0xEB80);
    /// <summary>Material glyph U+F35A.</summary>
    public IconDescriptor PlugConnect => Create(0xF35A);
    /// <summary>Material glyph U+F107.</summary>
    public IconDescriptor Plumbing => Create(0xF107);
    /// <summary>Material glyph U+F048.</summary>
    public IconDescriptor Podcasts => Create(0xF048);
    /// <summary>Material glyph U+E120.</summary>
    public IconDescriptor Podiatry => Create(0xE120);
    /// <summary>Material glyph U+F7FB.</summary>
    public IconDescriptor Podium => Create(0xF7FB);
    /// <summary>Material glyph U+F17E.</summary>
    public IconDescriptor PointOfSale => Create(0xF17E);
    /// <summary>Material glyph U+F70C.</summary>
    public IconDescriptor PointScan => Create(0xF70C);
    /// <summary>Material glyph U+F49B.</summary>
    public IconDescriptor PokerChip => Create(0xF49B);
    /// <summary>Material glyph U+EA17.</summary>
    public IconDescriptor Policy => Create(0xEA17);
    /// <summary>Material glyph U+F407.</summary>
    public IconDescriptor PolicyAlert => Create(0xF407);
    /// <summary>Material glyph U+EBBB.</summary>
    public IconDescriptor Polyline => Create(0xEBBB);
    /// <summary>Material glyph U+E8AB.</summary>
    public IconDescriptor Polymer => Create(0xE8AB);
    /// <summary>Material glyph U+EB48.</summary>
    public IconDescriptor Pool => Create(0xEB48);
    /// <summary>Material glyph U+F087.</summary>
    public IconDescriptor PortableWifiOff => Create(0xF087);
    /// <summary>Material glyph U+F70B.</summary>
    public IconDescriptor PositionBottomLeft => Create(0xF70B);
    /// <summary>Material glyph U+F70A.</summary>
    public IconDescriptor PositionBottomRight => Create(0xF70A);
    /// <summary>Material glyph U+F709.</summary>
    public IconDescriptor PositionTopRight => Create(0xF709);
    /// <summary>Material glyph U+E705.</summary>
    public IconDescriptor Post => Create(0xE705);
    /// <summary>Material glyph U+EA20.</summary>
    public IconDescriptor PostAdd => Create(0xEA20);
    /// <summary>Material glyph U+F8AA.</summary>
    public IconDescriptor PottedPlant => Create(0xF8AA);
    /// <summary>Material glyph U+E63C.</summary>
    public IconDescriptor Power => Create(0xE63C);
    /// <summary>Material glyph U+E336.</summary>
    public IconDescriptor PowerInput => Create(0xE336);
    /// <summary>Material glyph U+E646.</summary>
    public IconDescriptor PowerOff => Create(0xE646);
    /// <summary>Material glyph U+F8C7.</summary>
    public IconDescriptor PowerRounded => Create(0xF8C7);
    /// <summary>Material glyph U+F418.</summary>
    public IconDescriptor PowerSettingsCircle => Create(0xF418);
    /// <summary>Material glyph U+F838.</summary>
    public IconDescriptor PrayerTimes => Create(0xF838);
    /// <summary>Material glyph U+F049.</summary>
    public IconDescriptor PrecisionManufacturing => Create(0xF049);
    /// <summary>Material glyph U+F5F1.</summary>
    public IconDescriptor Pregnancy => Create(0xF5F1);
    /// <summary>Material glyph U+E7D8.</summary>
    public IconDescriptor Preliminary => Create(0xE7D8);
    /// <summary>Material glyph U+E121.</summary>
    public IconDescriptor Prescriptions => Create(0xE121);
    /// <summary>Material glyph U+E0DF.</summary>
    public IconDescriptor PresentToAll => Create(0xE0DF);
    /// <summary>Material glyph U+F1C5.</summary>
    public IconDescriptor Preview => Create(0xF1C5);
    /// <summary>Material glyph U+F7AF.</summary>
    public IconDescriptor PreviewOff => Create(0xF7AF);
    /// <summary>Material glyph U+F04A.</summary>
    public IconDescriptor PriceChange => Create(0xF04A);
    /// <summary>Material glyph U+F04B.</summary>
    public IconDescriptor PriceCheck => Create(0xF04B);
    /// <summary>Material glyph U+F7A2.</summary>
    public IconDescriptor PrintAdd => Create(0xF7A2);
    /// <summary>Material glyph U+F7A1.</summary>
    public IconDescriptor PrintConnect => Create(0xF7A1);
    /// <summary>Material glyph U+E9CF.</summary>
    public IconDescriptor PrintDisabled => Create(0xE9CF);
    /// <summary>Material glyph U+F7A0.</summary>
    public IconDescriptor PrintError => Create(0xF7A0);
    /// <summary>Material glyph U+F651.</summary>
    public IconDescriptor PrintLock => Create(0xF651);
    /// <summary>Material glyph U+EFB4.</summary>
    public IconDescriptor Priority => Create(0xEFB4);
    /// <summary>Material glyph U+E645.</summary>
    public IconDescriptor PriorityHigh => Create(0xE645);
    /// <summary>Material glyph U+F148.</summary>
    public IconDescriptor Privacy => Create(0xF148);
    /// <summary>Material glyph U+F0DC.</summary>
    public IconDescriptor PrivacyTip => Create(0xF0DC);
    /// <summary>Material glyph U+E744.</summary>
    public IconDescriptor PrivateConnectivity => Create(0xE744);
    /// <summary>Material glyph U+E122.</summary>
    public IconDescriptor Problem => Create(0xE122);
    /// <summary>Material glyph U+E651.</summary>
    public IconDescriptor Procedure => Create(0xE651);
    /// <summary>Material glyph U+F855.</summary>
    public IconDescriptor ProcessChart => Create(0xF855);
    /// <summary>Material glyph U+E1D1.</summary>
    public IconDescriptor ProductionQuantityLimits => Create(0xE1D1);
    /// <summary>Material glyph U+E296.</summary>
    public IconDescriptor Productivity => Create(0xE296);
    /// <summary>Material glyph U+E9D0.</summary>
    public IconDescriptor ProgressActivity => Create(0xE9D0);
    /// <summary>Material glyph U+F4F6.</summary>
    public IconDescriptor PromptSuggestion => Create(0xF4F6);
    /// <summary>Material glyph U+EC14.</summary>
    public IconDescriptor Propane => Create(0xEC14);
    /// <summary>Material glyph U+EC13.</summary>
    public IconDescriptor PropaneTank => Create(0xEC13);
    /// <summary>Material glyph U+E123.</summary>
    public IconDescriptor Psychiatry => Create(0xE123);
    /// <summary>Material glyph U+EA4A.</summary>
    public IconDescriptor Psychology => Create(0xEA4A);
    /// <summary>Material glyph U+F8EA.</summary>
    public IconDescriptor PsychologyAlt => Create(0xF8EA);
    /// <summary>Material glyph U+E80B.</summary>
    public IconDescriptor Public => Create(0xE80B);
    /// <summary>Material glyph U+F1CA.</summary>
    public IconDescriptor PublicOff => Create(0xF1CA);
    /// <summary>Material glyph U+E255.</summary>
    public IconDescriptor Publish => Create(0xE255);
    /// <summary>Material glyph U+F232.</summary>
    public IconDescriptor PublishedWithChanges => Create(0xF232);
    /// <summary>Material glyph U+E124.</summary>
    public IconDescriptor Pulmonology => Create(0xE124);
    /// <summary>Material glyph U+F501.</summary>
    public IconDescriptor PulseAlert => Create(0xF501);
    /// <summary>Material glyph U+EAA8.</summary>
    public IconDescriptor PunchClock => Create(0xEAA8);
    /// <summary>Material glyph U+F10D.</summary>
    public IconDescriptor PushPin => Create(0xF10D);
    /// <summary>Material glyph U+EF6B.</summary>
    public IconDescriptor QrCode => Create(0xEF6B);
    /// <summary>Material glyph U+E00A.</summary>
    public IconDescriptor QrCode2 => Create(0xE00A);
    /// <summary>Material glyph U+F658.</summary>
    public IconDescriptor QrCode2Add => Create(0xF658);
    /// <summary>Material glyph U+F206.</summary>
    public IconDescriptor QrCodeScanner => Create(0xF206);
    /// <summary>Material glyph U+E4FC.</summary>
    public IconDescriptor QueryStats => Create(0xE4FC);
    /// <summary>Material glyph U+F7F3.</summary>
    public IconDescriptor QuestionExchange => Create(0xF7F3);
    /// <summary>Material glyph U+EB8B.</summary>
    public IconDescriptor QuestionMark => Create(0xEB8B);
    /// <summary>Material glyph U+E03D.</summary>
    public IconDescriptor QueueMusic => Create(0xE03D);
    /// <summary>Material glyph U+E066.</summary>
    public IconDescriptor QueuePlayNext => Create(0xE066);
    /// <summary>Material glyph U+E7D1.</summary>
    public IconDescriptor QuickPhrases => Create(0xE7D1);
    /// <summary>Material glyph U+E46E.</summary>
    public IconDescriptor QuickReference => Create(0xE46E);
    /// <summary>Material glyph U+F801.</summary>
    public IconDescriptor QuickReferenceAll => Create(0xF801);
    /// <summary>Material glyph U+EB15.</summary>
    public IconDescriptor QuickReorder => Create(0xEB15);
    /// <summary>Material glyph U+EF6C.</summary>
    public IconDescriptor Quickreply => Create(0xEF6C);
    /// <summary>Material glyph U+F04C.</summary>
    public IconDescriptor Quiz => Create(0xF04C);
    /// <summary>Material glyph U+F04D.</summary>
    public IconDescriptor RMobiledata => Create(0xF04D);
    /// <summary>Material glyph U+F04E.</summary>
    public IconDescriptor Radar => Create(0xF04E);
    /// <summary>Material glyph U+E03E.</summary>
    public IconDescriptor Radio => Create(0xE03E);
    /// <summary>Material glyph U+E837.</summary>
    public IconDescriptor RadioButtonChecked => Create(0xE837);
    /// <summary>Material glyph U+F560.</summary>
    public IconDescriptor RadioButtonPartial => Create(0xF560);
    /// <summary>Material glyph U+E836.</summary>
    public IconDescriptor RadioButtonUnchecked => Create(0xE836);
    /// <summary>Material glyph U+E125.</summary>
    public IconDescriptor Radiology => Create(0xE125);
    /// <summary>Material glyph U+E9D1.</summary>
    public IconDescriptor RailwayAlert => Create(0xE9D1);
    /// <summary>Material glyph U+F461.</summary>
    public IconDescriptor RailwayAlert2 => Create(0xF461);
    /// <summary>Material glyph U+F176.</summary>
    public IconDescriptor Rainy => Create(0xF176);
    /// <summary>Material glyph U+F61F.</summary>
    public IconDescriptor RainyHeavy => Create(0xF61F);
    /// <summary>Material glyph U+F61E.</summary>
    public IconDescriptor RainyLight => Create(0xF61E);
    /// <summary>Material glyph U+F61D.</summary>
    public IconDescriptor RainySnow => Create(0xF61D);
    /// <summary>Material glyph U+EA64.</summary>
    public IconDescriptor RamenDining => Create(0xEA64);
    /// <summary>Material glyph U+EB9C.</summary>
    public IconDescriptor RampLeft => Create(0xEB9C);
    /// <summary>Material glyph U+EB96.</summary>
    public IconDescriptor RampRight => Create(0xEB96);
    /// <summary>Material glyph U+E1EA.</summary>
    public IconDescriptor RangeHood => Create(0xE1EA);
    /// <summary>Material glyph U+E560.</summary>
    public IconDescriptor RateReview => Create(0xE560);
    /// <summary>Material glyph U+E706.</summary>
    public IconDescriptor RateReviewRtl => Create(0xE706);
    /// <summary>Material glyph U+F555.</summary>
    public IconDescriptor Raven => Create(0xF555);
    /// <summary>Material glyph U+F04F.</summary>
    public IconDescriptor RawOff => Create(0xF04F);
    /// <summary>Material glyph U+F050.</summary>
    public IconDescriptor RawOn => Create(0xF050);
    /// <summary>Material glyph U+EF6D.</summary>
    public IconDescriptor ReadMore => Create(0xEF6D);
    /// <summary>Material glyph U+F6DD.</summary>
    public IconDescriptor ReadinessScore => Create(0xF6DD);
    /// <summary>Material glyph U+E73A.</summary>
    public IconDescriptor RealEstateAgent => Create(0xE73A);
    /// <summary>Material glyph U+F6C2.</summary>
    public IconDescriptor RearCamera => Create(0xF6C2);
    /// <summary>Material glyph U+F845.</summary>
    public IconDescriptor Rebase => Create(0xF845);
    /// <summary>Material glyph U+F846.</summary>
    public IconDescriptor RebaseEdit => Create(0xF846);
    /// <summary>Material glyph U+E8B0.</summary>
    public IconDescriptor Receipt => Create(0xE8B0);
    /// <summary>Material glyph U+EF6E.</summary>
    public IconDescriptor ReceiptLong => Create(0xEF6E);
    /// <summary>Material glyph U+F40A.</summary>
    public IconDescriptor ReceiptLongOff => Create(0xF40A);
    /// <summary>Material glyph U+E03F.</summary>
    public IconDescriptor RecentActors => Create(0xE03F);
    /// <summary>Material glyph U+F808.</summary>
    public IconDescriptor RecentPatient => Create(0xF808);
    /// <summary>Material glyph U+F4C0.</summary>
    public IconDescriptor Recenter => Create(0xF4C0);
    /// <summary>Material glyph U+E9D2.</summary>
    public IconDescriptor Recommend => Create(0xE9D2);
    /// <summary>Material glyph U+E91F.</summary>
    public IconDescriptor RecordVoiceOver => Create(0xE91F);
    /// <summary>Material glyph U+EB54.</summary>
    public IconDescriptor Rectangle => Create(0xEB54);
    /// <summary>Material glyph U+EEC8.</summary>
    public IconDescriptor RectangleAdd => Create(0xEEC8);
    /// <summary>Material glyph U+E760.</summary>
    public IconDescriptor Recycling => Create(0xE760);
    /// <summary>Material glyph U+E15A.</summary>
    public IconDescriptor Redo => Create(0xE15A);
    /// <summary>Material glyph U+F21C.</summary>
    public IconDescriptor ReduceCapacity => Create(0xF21C);
    /// <summary>Material glyph U+E5D5.</summary>
    public IconDescriptor Refresh => Create(0xE5D5);
    /// <summary>Material glyph U+F750.</summary>
    public IconDescriptor RegularExpression => Create(0xF750);
    /// <summary>Material glyph U+F6DC.</summary>
    public IconDescriptor Relax => Create(0xF6DC);
    /// <summary>Material glyph U+F654.</summary>
    public IconDescriptor ReleaseAlert => Create(0xF654);
    /// <summary>Material glyph U+F051.</summary>
    public IconDescriptor RememberMe => Create(0xF051);
    /// <summary>Material glyph U+E6C6.</summary>
    public IconDescriptor Reminder => Create(0xE6C6);
    /// <summary>Material glyph U+E83E.</summary>
    public IconDescriptor RemoteGen => Create(0xE83E);
    /// <summary>Material glyph U+E15B.</summary>
    public IconDescriptor Remove => Create(0xE15B);
    /// <summary>Material glyph U+E9D3.</summary>
    public IconDescriptor RemoveDone => Create(0xE9D3);
    /// <summary>Material glyph U+E067.</summary>
    public IconDescriptor RemoveFromQueue => Create(0xE067);
    /// <summary>Material glyph U+E9D4.</summary>
    public IconDescriptor RemoveModerator => Create(0xE9D4);
    /// <summary>Material glyph U+E8F4.</summary>
    public IconDescriptor RemoveRedEye => Create(0xE8F4);
    /// <summary>Material glyph U+EBFC.</summary>
    public IconDescriptor RemoveRoad => Create(0xEBFC);
    /// <summary>Material glyph U+E9D5.</summary>
    public IconDescriptor RemoveSelection => Create(0xE9D5);
    /// <summary>Material glyph U+E928.</summary>
    public IconDescriptor RemoveShoppingCart => Create(0xE928);
    /// <summary>Material glyph U+F708.</summary>
    public IconDescriptor ReopenWindow => Create(0xF708);
    /// <summary>Material glyph U+E8FE.</summary>
    public IconDescriptor Reorder => Create(0xE8FE);
    /// <summary>Material glyph U+F8E8.</summary>
    public IconDescriptor Repartition => Create(0xF8E8);
    /// <summary>Material glyph U+E040.</summary>
    public IconDescriptor Repeat => Create(0xE040);
    /// <summary>Material glyph U+E9D6.</summary>
    public IconDescriptor RepeatOn => Create(0xE9D6);
    /// <summary>Material glyph U+E041.</summary>
    public IconDescriptor RepeatOne => Create(0xE041);
    /// <summary>Material glyph U+E9D7.</summary>
    public IconDescriptor RepeatOneOn => Create(0xE9D7);
    /// <summary>Material glyph U+F451.</summary>
    public IconDescriptor ReplaceAudio => Create(0xF451);
    /// <summary>Material glyph U+F450.</summary>
    public IconDescriptor ReplaceImage => Create(0xF450);
    /// <summary>Material glyph U+F44F.</summary>
    public IconDescriptor ReplaceVideo => Create(0xF44F);
    /// <summary>Material glyph U+E042.</summary>
    public IconDescriptor Replay => Create(0xE042);
    /// <summary>Material glyph U+E059.</summary>
    public IconDescriptor Replay10 => Create(0xE059);
    /// <summary>Material glyph U+E05A.</summary>
    public IconDescriptor Replay30 => Create(0xE05A);
    /// <summary>Material glyph U+E05B.</summary>
    public IconDescriptor Replay5 => Create(0xE05B);
    /// <summary>Material glyph U+E9D8.</summary>
    public IconDescriptor ReplayCircleFilled => Create(0xE9D8);
    /// <summary>Material glyph U+E15E.</summary>
    public IconDescriptor Reply => Create(0xE15E);
    /// <summary>Material glyph U+E15F.</summary>
    public IconDescriptor ReplyAll => Create(0xE15F);
    /// <summary>Material glyph U+F052.</summary>
    public IconDescriptor Report => Create(0xF052);
    /// <summary>Material glyph U+E170.</summary>
    public IconDescriptor ReportOff => Create(0xE170);
    /// <summary>Material glyph U+F083.</summary>
    public IconDescriptor ReportProblem => Create(0xF083);
    /// <summary>Material glyph U+F22C.</summary>
    public IconDescriptor RequestPage => Create(0xF22C);
    /// <summary>Material glyph U+F1B6.</summary>
    public IconDescriptor RequestQuote => Create(0xF1B6);
    /// <summary>Material glyph U+F482.</summary>
    public IconDescriptor ResetBrightness => Create(0xF482);
    /// <summary>Material glyph U+FFEE2.</summary>
    public IconDescriptor ResetColors => Create(0xFFEE2);
    /// <summary>Material glyph U+F266.</summary>
    public IconDescriptor ResetExposure => Create(0xF266);
    /// <summary>Material glyph U+F481.</summary>
    public IconDescriptor ResetFocus => Create(0xF481);
    /// <summary>Material glyph U+F824.</summary>
    public IconDescriptor ResetImage => Create(0xF824);
    /// <summary>Material glyph U+F480.</summary>
    public IconDescriptor ResetIso => Create(0xF480);
    /// <summary>Material glyph U+F47F.</summary>
    public IconDescriptor ResetSettings => Create(0xF47F);
    /// <summary>Material glyph U+F47E.</summary>
    public IconDescriptor ResetShadow => Create(0xF47E);
    /// <summary>Material glyph U+F47D.</summary>
    public IconDescriptor ResetShutterSpeed => Create(0xF47D);
    /// <summary>Material glyph U+E9D9.</summary>
    public IconDescriptor ResetTv => Create(0xE9D9);
    /// <summary>Material glyph U+F47C.</summary>
    public IconDescriptor ResetWhiteBalance => Create(0xF47C);
    /// <summary>Material glyph U+F56C.</summary>
    public IconDescriptor ResetWrench => Create(0xF56C);
    /// <summary>Material glyph U+F707.</summary>
    public IconDescriptor Resize => Create(0xF707);
    /// <summary>Material glyph U+FFF99.</summary>
    public IconDescriptor ResizeWindow => Create(0xFFF99);
    /// <summary>Material glyph U+E127.</summary>
    public IconDescriptor RespiratoryRate => Create(0xE127);
    /// <summary>Material glyph U+E9DA.</summary>
    public IconDescriptor ResponsiveLayout => Create(0xE9DA);
    /// <summary>Material glyph U+F22A.</summary>
    public IconDescriptor RestArea => Create(0xF22A);
    /// <summary>Material glyph U+F053.</summary>
    public IconDescriptor RestartAlt => Create(0xF053);
    /// <summary>Material glyph U+E56C.</summary>
    public IconDescriptor Restaurant => Create(0xE56C);
    /// <summary>Material glyph U+E938.</summary>
    public IconDescriptor RestoreFromTrash => Create(0xE938);
    /// <summary>Material glyph U+E929.</summary>
    public IconDescriptor RestorePage => Create(0xE929);
    /// <summary>Material glyph U+F7D0.</summary>
    public IconDescriptor Resume => Create(0xF7D0);
    /// <summary>Material glyph U+F07C.</summary>
    public IconDescriptor Reviews => Create(0xF07C);
    /// <summary>Material glyph U+EFB6.</summary>
    public IconDescriptor RewardedAds => Create(0xEFB6);
    /// <summary>Material glyph U+E128.</summary>
    public IconDescriptor Rheumatology => Create(0xE128);
    /// <summary>Material glyph U+F898.</summary>
    public IconDescriptor RibCage => Create(0xF898);
    /// <summary>Material glyph U+F1F5.</summary>
    public IconDescriptor RiceBowl => Create(0xF1F5);
    /// <summary>Material glyph U+F706.</summary>
    public IconDescriptor RightClick => Create(0xF706);
    /// <summary>Material glyph U+F705.</summary>
    public IconDescriptor RightPanelClose => Create(0xF705);
    /// <summary>Material glyph U+F704.</summary>
    public IconDescriptor RightPanelOpen => Create(0xF704);
    /// <summary>Material glyph U+F0DD.</summary>
    public IconDescriptor RingVolume => Create(0xF0DD);
    /// <summary>Material glyph U+E9DB.</summary>
    public IconDescriptor Ripples => Create(0xE9DB);
    /// <summary>Material glyph U+F472.</summary>
    public IconDescriptor Road => Create(0xF472);
    /// <summary>Material glyph U+F882.</summary>
    public IconDescriptor Robot => Create(0xF882);
    /// <summary>Material glyph U+F5D0.</summary>
    public IconDescriptor Robot2 => Create(0xF5D0);
    /// <summary>Material glyph U+EBA5.</summary>
    public IconDescriptor Rocket => Create(0xEBA5);
    /// <summary>Material glyph U+EB9B.</summary>
    public IconDescriptor RocketLaunch => Create(0xEB9B);
    /// <summary>Material glyph U+EC12.</summary>
    public IconDescriptor RollerShades => Create(0xEC12);
    /// <summary>Material glyph U+EC11.</summary>
    public IconDescriptor RollerShadesClosed => Create(0xEC11);
    /// <summary>Material glyph U+EBCD.</summary>
    public IconDescriptor RollerSkating => Create(0xEBCD);
    /// <summary>Material glyph U+F201.</summary>
    public IconDescriptor Roofing => Create(0xF201);
    /// <summary>Material glyph U+F1B8.</summary>
    public IconDescriptor RoomPreferences => Create(0xF1B8);
    /// <summary>Material glyph U+EB49.</summary>
    public IconDescriptor RoomService => Create(0xEB49);
    /// <summary>Material glyph U+E418.</summary>
    public IconDescriptor Rotate90DegreesCcw => Create(0xE418);
    /// <summary>Material glyph U+EAAB.</summary>
    public IconDescriptor Rotate90DegreesCw => Create(0xEAAB);
    /// <summary>Material glyph U+F417.</summary>
    public IconDescriptor RotateAuto => Create(0xF417);
    /// <summary>Material glyph U+E419.</summary>
    public IconDescriptor RotateLeft => Create(0xE419);
    /// <summary>Material glyph U+E41A.</summary>
    public IconDescriptor RotateRight => Create(0xE41A);
    /// <summary>Material glyph U+EB99.</summary>
    public IconDescriptor RoundaboutLeft => Create(0xEB99);
    /// <summary>Material glyph U+EBA3.</summary>
    public IconDescriptor RoundaboutRight => Create(0xEBA3);
    /// <summary>Material glyph U+E920.</summary>
    public IconDescriptor RoundedCorner => Create(0xE920);
    /// <summary>Material glyph U+EACD.</summary>
    public IconDescriptor Route => Create(0xEACD);
    /// <summary>Material glyph U+E328.</summary>
    public IconDescriptor Router => Create(0xE328);
    /// <summary>Material glyph U+F2F4.</summary>
    public IconDescriptor RouterOff => Create(0xF2F4);
    /// <summary>Material glyph U+E20C.</summary>
    public IconDescriptor Routine => Create(0xE20C);
    /// <summary>Material glyph U+E921.</summary>
    public IconDescriptor Rowing => Create(0xE921);
    /// <summary>Material glyph U+E0E5.</summary>
    public IconDescriptor RssFeed => Create(0xE0E5);
    /// <summary>Material glyph U+F055.</summary>
    public IconDescriptor Rsvp => Create(0xF055);
    /// <summary>Material glyph U+E9AD.</summary>
    public IconDescriptor Rtt => Create(0xE9AD);
    /// <summary>Material glyph U+EB27.</summary>
    public IconDescriptor Rubric => Create(0xEB27);
    /// <summary>Material glyph U+F1C2.</summary>
    public IconDescriptor Rule => Create(0xF1C2);
    /// <summary>Material glyph U+F1C9.</summary>
    public IconDescriptor RuleFolder => Create(0xF1C9);
    /// <summary>Material glyph U+F64C.</summary>
    public IconDescriptor RuleSettings => Create(0xF64C);
    /// <summary>Material glyph U+EF6F.</summary>
    public IconDescriptor RunCircle => Create(0xEF6F);
    /// <summary>Material glyph U+E51D.</summary>
    public IconDescriptor RunningWithErrors => Create(0xE51D);
    /// <summary>Material glyph U+E642.</summary>
    public IconDescriptor RvHookup => Create(0xE642);
    /// <summary>Material glyph U+EBEF.</summary>
    public IconDescriptor SafetyCheck => Create(0xEBEF);
    /// <summary>Material glyph U+F59D.</summary>
    public IconDescriptor SafetyCheckOff => Create(0xF59D);
    /// <summary>Material glyph U+E1CC.</summary>
    public IconDescriptor SafetyDivider => Create(0xE1CC);
    /// <summary>Material glyph U+E502.</summary>
    public IconDescriptor Sailing => Create(0xE502);
    /// <summary>Material glyph U+F876.</summary>
    public IconDescriptor Salinity => Create(0xF876);
    /// <summary>Material glyph U+F21D.</summary>
    public IconDescriptor Sanitizer => Create(0xF21D);
    /// <summary>Material glyph U+E562.</summary>
    public IconDescriptor Satellite => Create(0xE562);
    /// <summary>Material glyph U+EB3A.</summary>
    public IconDescriptor SatelliteAlt => Create(0xEB3A);
    /// <summary>Material glyph U+F6F7.</summary>
    public IconDescriptor Sauna => Create(0xF6F7);
    /// <summary>Material glyph U+E161.</summary>
    public IconDescriptor Save => Create(0xE161);
    /// <summary>Material glyph U+EB60.</summary>
    public IconDescriptor SaveAs => Create(0xEB60);
    /// <summary>Material glyph U+F398.</summary>
    public IconDescriptor SaveClock => Create(0xF398);
    /// <summary>Material glyph U+EA11.</summary>
    public IconDescriptor SavedSearch => Create(0xEA11);
    /// <summary>Material glyph U+E2EB.</summary>
    public IconDescriptor Savings => Create(0xE2EB);
    /// <summary>Material glyph U+EB5F.</summary>
    public IconDescriptor Scale => Create(0xEB5F);
    /// <summary>Material glyph U+F74E.</summary>
    public IconDescriptor Scan => Create(0xF74E);
    /// <summary>Material glyph U+F74F.</summary>
    public IconDescriptor ScanDelete => Create(0xF74F);
    /// <summary>Material glyph U+E329.</summary>
    public IconDescriptor Scanner => Create(0xE329);
    /// <summary>Material glyph U+E268.</summary>
    public IconDescriptor ScatterPlot => Create(0xE268);
    /// <summary>Material glyph U+E2A7.</summary>
    public IconDescriptor Scene => Create(0xE2A7);
    /// <summary>Material glyph U+EA0A.</summary>
    public IconDescriptor ScheduleSend => Create(0xEA0A);
    /// <summary>Material glyph U+E4FD.</summary>
    public IconDescriptor Schema => Create(0xE4FD);
    /// <summary>Material glyph U+E80C.</summary>
    public IconDescriptor School => Create(0xE80C);
    /// <summary>Material glyph U+EA4B.</summary>
    public IconDescriptor Science => Create(0xEA4B);
    /// <summary>Material glyph U+F542.</summary>
    public IconDescriptor ScienceOff => Create(0xF542);
    /// <summary>Material glyph U+F471.</summary>
    public IconDescriptor Scooter => Create(0xF471);
    /// <summary>Material glyph U+E269.</summary>
    public IconDescriptor Score => Create(0xE269);
    /// <summary>Material glyph U+EBD0.</summary>
    public IconDescriptor Scoreboard => Create(0xEBD0);
    /// <summary>Material glyph U+F679.</summary>
    public IconDescriptor ScreenRecord => Create(0xF679);
    /// <summary>Material glyph U+EBEE.</summary>
    public IconDescriptor ScreenRotationAlt => Create(0xEBEE);
    /// <summary>Material glyph U+F678.</summary>
    public IconDescriptor ScreenRotationUp => Create(0xF678);
    /// <summary>Material glyph U+EF70.</summary>
    public IconDescriptor ScreenSearchDesktop => Create(0xEF70);
    /// <summary>Material glyph U+E0E2.</summary>
    public IconDescriptor ScreenShare => Create(0xE0E2);
    /// <summary>Material glyph U+F056.</summary>
    public IconDescriptor Screenshot => Create(0xF056);
    /// <summary>Material glyph U+F677.</summary>
    public IconDescriptor ScreenshotFrame => Create(0xF677);
    /// <summary>Material glyph U+F374.</summary>
    public IconDescriptor ScreenshotFrame2 => Create(0xF374);
    /// <summary>Material glyph U+F7D3.</summary>
    public IconDescriptor ScreenshotKeyboard => Create(0xF7D3);
    /// <summary>Material glyph U+EC08.</summary>
    public IconDescriptor ScreenshotMonitor => Create(0xEC08);
    /// <summary>Material glyph U+F7D2.</summary>
    public IconDescriptor ScreenshotRegion => Create(0xF7D2);
    /// <summary>Material glyph U+F697.</summary>
    public IconDescriptor ScreenshotTablet => Create(0xF697);
    /// <summary>Material glyph U+F45F.</summary>
    public IconDescriptor Script => Create(0xF45F);
    /// <summary>Material glyph U+E9DC.</summary>
    public IconDescriptor ScrollableHeader => Create(0xE9DC);
    /// <summary>Material glyph U+EBCE.</summary>
    public IconDescriptor ScubaDiving => Create(0xEBCE);
    /// <summary>Material glyph U+E9DD.</summary>
    public IconDescriptor Sd => Create(0xE9DD);
    /// <summary>Material glyph U+E623.</summary>
    public IconDescriptor SdCard => Create(0xE623);
    /// <summary>Material glyph U+F057.</summary>
    public IconDescriptor SdCardAlert => Create(0xF057);
    /// <summary>Material glyph U+E720.</summary>
    public IconDescriptor Sdk => Create(0xE720);
    /// <summary>Material glyph U+EF7A.</summary>
    public IconDescriptor Search => Create(0xEF7A);
    /// <summary>Material glyph U+F3E5.</summary>
    public IconDescriptor SearchActivity => Create(0xF3E5);
    /// <summary>Material glyph U+F800.</summary>
    public IconDescriptor SearchCheck => Create(0xF800);
    /// <summary>Material glyph U+F469.</summary>
    public IconDescriptor SearchCheck2 => Create(0xF469);
    /// <summary>Material glyph U+EEFA.</summary>
    public IconDescriptor SearchGear => Create(0xEEFA);
    /// <summary>Material glyph U+E696.</summary>
    public IconDescriptor SearchHandsFree => Create(0xE696);
    /// <summary>Material glyph U+F4BC.</summary>
    public IconDescriptor SearchInsights => Create(0xF4BC);
    /// <summary>Material glyph U+EA76.</summary>
    public IconDescriptor SearchOff => Create(0xEA76);
    /// <summary>Material glyph U+F331.</summary>
    public IconDescriptor SeatCoolLeft => Create(0xF331);
    /// <summary>Material glyph U+F330.</summary>
    public IconDescriptor SeatCoolRight => Create(0xF330);
    /// <summary>Material glyph U+F32F.</summary>
    public IconDescriptor SeatHeatLeft => Create(0xF32F);
    /// <summary>Material glyph U+F32E.</summary>
    public IconDescriptor SeatHeatRight => Create(0xF32E);
    /// <summary>Material glyph U+FFEDA.</summary>
    public IconDescriptor SeatRead => Create(0xFFEDA);
    /// <summary>Material glyph U+F32D.</summary>
    public IconDescriptor SeatVentLeft => Create(0xF32D);
    /// <summary>Material glyph U+F32C.</summary>
    public IconDescriptor SeatVentRight => Create(0xF32C);
    /// <summary>Material glyph U+FFEE1.</summary>
    public IconDescriptor SeatWindow => Create(0xFFEE1);
    /// <summary>Material glyph U+E32A.</summary>
    public IconDescriptor Security => Create(0xE32A);
    /// <summary>Material glyph U+F503.</summary>
    public IconDescriptor SecurityKey => Create(0xF503);
    /// <summary>Material glyph U+E94B.</summary>
    public IconDescriptor Segment => Create(0xE94B);
    /// <summary>Material glyph U+F74D.</summary>
    public IconDescriptor Select => Create(0xF74D);
    /// <summary>Material glyph U+E162.</summary>
    public IconDescriptor SelectAll => Create(0xE162);
    /// <summary>Material glyph U+F1FE.</summary>
    public IconDescriptor SelectCheckBox => Create(0xF1FE);
    /// <summary>Material glyph U+F7CF.</summary>
    public IconDescriptor SelectToSpeak => Create(0xF7CF);
    /// <summary>Material glyph U+E6FA.</summary>
    public IconDescriptor SelectWindow => Create(0xE6FA);
    /// <summary>Material glyph U+F4C8.</summary>
    public IconDescriptor SelectWindow2 => Create(0xF4C8);
    /// <summary>Material glyph U+E506.</summary>
    public IconDescriptor SelectWindowOff => Create(0xE506);
    /// <summary>Material glyph U+F86D.</summary>
    public IconDescriptor SelfCare => Create(0xF86D);
    /// <summary>Material glyph U+EA78.</summary>
    public IconDescriptor SelfImprovement => Create(0xEA78);
    /// <summary>Material glyph U+FFF7B.</summary>
    public IconDescriptor SellCloud => Create(0xFFF7B);
    /// <summary>Material glyph U+E163.</summary>
    public IconDescriptor Send => Create(0xE163);
    /// <summary>Material glyph U+EA0C.</summary>
    public IconDescriptor SendAndArchive => Create(0xEA0C);
    /// <summary>Material glyph U+E8B7.</summary>
    public IconDescriptor SendMoney => Create(0xE8B7);
    /// <summary>Material glyph U+EADB.</summary>
    public IconDescriptor SendTimeExtension => Create(0xEADB);
    /// <summary>Material glyph U+F1B5.</summary>
    public IconDescriptor SensorDoor => Create(0xF1B5);
    /// <summary>Material glyph U+EC10.</summary>
    public IconDescriptor SensorOccupied => Create(0xEC10);
    /// <summary>Material glyph U+F1B4.</summary>
    public IconDescriptor SensorWindow => Create(0xF1B4);
    /// <summary>Material glyph U+E51E.</summary>
    public IconDescriptor Sensors => Create(0xE51E);
    /// <summary>Material glyph U+F556.</summary>
    public IconDescriptor SensorsKrx => Create(0xF556);
    /// <summary>Material glyph U+F515.</summary>
    public IconDescriptor SensorsKrxOff => Create(0xF515);
    /// <summary>Material glyph U+E51F.</summary>
    public IconDescriptor SensorsOff => Create(0xE51F);
    /// <summary>Material glyph U+F6A7.</summary>
    public IconDescriptor SentimentCalm => Create(0xF6A7);
    /// <summary>Material glyph U+F6A6.</summary>
    public IconDescriptor SentimentContent => Create(0xF6A6);
    /// <summary>Material glyph U+E811.</summary>
    public IconDescriptor SentimentDissatisfied => Create(0xE811);
    /// <summary>Material glyph U+F6A5.</summary>
    public IconDescriptor SentimentExcited => Create(0xF6A5);
    /// <summary>Material glyph U+F194.</summary>
    public IconDescriptor SentimentExtremelyDissatisfied => Create(0xF194);
    /// <summary>Material glyph U+F6A4.</summary>
    public IconDescriptor SentimentFrustrated => Create(0xF6A4);
    /// <summary>Material glyph U+E812.</summary>
    public IconDescriptor SentimentNeutral => Create(0xE812);
    /// <summary>Material glyph U+F6A3.</summary>
    public IconDescriptor SentimentSad => Create(0xF6A3);
    /// <summary>Material glyph U+E813.</summary>
    public IconDescriptor SentimentSatisfied => Create(0xE813);
    /// <summary>Material glyph U+F6A2.</summary>
    public IconDescriptor SentimentStressed => Create(0xF6A2);
    /// <summary>Material glyph U+E814.</summary>
    public IconDescriptor SentimentVeryDissatisfied => Create(0xE814);
    /// <summary>Material glyph U+E815.</summary>
    public IconDescriptor SentimentVerySatisfied => Create(0xE815);
    /// <summary>Material glyph U+F6A1.</summary>
    public IconDescriptor SentimentWorried => Create(0xF6A1);
    /// <summary>Material glyph U+F4AC.</summary>
    public IconDescriptor Serif => Create(0xF4AC);
    /// <summary>Material glyph U+F3BD.</summary>
    public IconDescriptor ServerPerson => Create(0xF3BD);
    /// <summary>Material glyph U+E717.</summary>
    public IconDescriptor ServiceToolbox => Create(0xE717);
    /// <summary>Material glyph U+F1EA.</summary>
    public IconDescriptor SetMeal => Create(0xF1EA);
    /// <summary>Material glyph U+E8B8.</summary>
    public IconDescriptor Settings => Create(0xE8B8);
    /// <summary>Material glyph U+F05D.</summary>
    public IconDescriptor SettingsAccessibility => Create(0xF05D);
    /// <summary>Material glyph U+F835.</summary>
    public IconDescriptor SettingsAccountBox => Create(0xF835);
    /// <summary>Material glyph U+F143.</summary>
    public IconDescriptor SettingsAlert => Create(0xF143);
    /// <summary>Material glyph U+E8B9.</summary>
    public IconDescriptor SettingsApplications => Create(0xE8B9);
    /// <summary>Material glyph U+F625.</summary>
    public IconDescriptor SettingsBRoll => Create(0xF625);
    /// <summary>Material glyph U+E8BA.</summary>
    public IconDescriptor SettingsBackupRestore => Create(0xE8BA);
    /// <summary>Material glyph U+E8BB.</summary>
    public IconDescriptor SettingsBluetooth => Create(0xE8BB);
    /// <summary>Material glyph U+E8BD.</summary>
    public IconDescriptor SettingsBrightness => Create(0xE8BD);
    /// <summary>Material glyph U+F624.</summary>
    public IconDescriptor SettingsCinematicBlur => Create(0xF624);
    /// <summary>Material glyph U+E8BE.</summary>
    public IconDescriptor SettingsEthernet => Create(0xE8BE);
    /// <summary>Material glyph U+F522.</summary>
    public IconDescriptor SettingsHeart => Create(0xF522);
    /// <summary>Material glyph U+E8BF.</summary>
    public IconDescriptor SettingsInputAntenna => Create(0xE8BF);
    /// <summary>Material glyph U+E8C1.</summary>
    public IconDescriptor SettingsInputComponent => Create(0xE8C1);
    /// <summary>Material glyph U+E8C2.</summary>
    public IconDescriptor SettingsInputHdmi => Create(0xE8C2);
    /// <summary>Material glyph U+E8C3.</summary>
    public IconDescriptor SettingsInputSvideo => Create(0xE8C3);
    /// <summary>Material glyph U+F833.</summary>
    public IconDescriptor SettingsMotionMode => Create(0xF833);
    /// <summary>Material glyph U+F832.</summary>
    public IconDescriptor SettingsNightSight => Create(0xF832);
    /// <summary>Material glyph U+E8C4.</summary>
    public IconDescriptor SettingsOverscan => Create(0xE8C4);
    /// <summary>Material glyph U+F831.</summary>
    public IconDescriptor SettingsPanorama => Create(0xF831);
    /// <summary>Material glyph U+E8C5.</summary>
    public IconDescriptor SettingsPhone => Create(0xE8C5);
    /// <summary>Material glyph U+F834.</summary>
    public IconDescriptor SettingsPhotoCamera => Create(0xF834);
    /// <summary>Material glyph U+E8C6.</summary>
    public IconDescriptor SettingsPower => Create(0xE8C6);
    /// <summary>Material glyph U+E8C7.</summary>
    public IconDescriptor SettingsRemote => Create(0xE8C7);
    /// <summary>Material glyph U+FFEDF.</summary>
    public IconDescriptor SettingsScreen => Create(0xFFEDF);
    /// <summary>Material glyph U+EF2D.</summary>
    public IconDescriptor SettingsSeating => Create(0xEF2D);
    /// <summary>Material glyph U+F623.</summary>
    public IconDescriptor SettingsSlowMotion => Create(0xF623);
    /// <summary>Material glyph U+F05E.</summary>
    public IconDescriptor SettingsSuggest => Create(0xF05E);
    /// <summary>Material glyph U+E1C3.</summary>
    public IconDescriptor SettingsSystemDaydream => Create(0xE1C3);
    /// <summary>Material glyph U+F622.</summary>
    public IconDescriptor SettingsTimelapse => Create(0xF622);
    /// <summary>Material glyph U+F621.</summary>
    public IconDescriptor SettingsVideoCamera => Create(0xF621);
    /// <summary>Material glyph U+E8C8.</summary>
    public IconDescriptor SettingsVoice => Create(0xE8C8);
    /// <summary>Material glyph U+E2AC.</summary>
    public IconDescriptor SettopComponent => Create(0xE2AC);
    /// <summary>Material glyph U+EBD3.</summary>
    public IconDescriptor SevereCold => Create(0xEBD3);
    /// <summary>Material glyph U+FFF73.</summary>
    public IconDescriptor Shades => Create(0xFFF73);
    /// <summary>Material glyph U+FFF74.</summary>
    public IconDescriptor ShadesClosed => Create(0xFFF74);
    /// <summary>Material glyph U+E9DF.</summary>
    public IconDescriptor Shadow => Create(0xE9DF);
    /// <summary>Material glyph U+F584.</summary>
    public IconDescriptor ShadowAdd => Create(0xF584);
    /// <summary>Material glyph U+F583.</summary>
    public IconDescriptor ShadowMinus => Create(0xF583);
    /// <summary>Material glyph U+F8D3.</summary>
    public IconDescriptor ShapeLine => Create(0xF8D3);
    /// <summary>Material glyph U+EB01.</summary>
    public IconDescriptor ShapeRecognition => Create(0xEB01);
    /// <summary>Material glyph U+E602.</summary>
    public IconDescriptor Shapes => Create(0xE602);
    /// <summary>Material glyph U+E80D.</summary>
    public IconDescriptor Share => Create(0xE80D);
    /// <summary>Material glyph U+E5F7.</summary>
    public IconDescriptor ShareEta => Create(0xE5F7);
    /// <summary>Material glyph U+F05F.</summary>
    public IconDescriptor ShareLocation => Create(0xF05F);
    /// <summary>Material glyph U+F6CB.</summary>
    public IconDescriptor ShareOff => Create(0xF6CB);
    /// <summary>Material glyph U+F8A4.</summary>
    public IconDescriptor ShareReviews => Create(0xF8A4);
    /// <summary>Material glyph U+F613.</summary>
    public IconDescriptor ShareWindows => Create(0xF613);
    /// <summary>Material glyph U+F225.</summary>
    public IconDescriptor ShavedIce => Create(0xF225);
    /// <summary>Material glyph U+FFE9D.</summary>
    public IconDescriptor SheetsColumnSwap => Create(0xFFE9D);
    /// <summary>Material glyph U+F823.</summary>
    public IconDescriptor SheetsRtl => Create(0xF823);
    /// <summary>Material glyph U+F703.</summary>
    public IconDescriptor ShelfAutoHide => Create(0xF703);
    /// <summary>Material glyph U+F702.</summary>
    public IconDescriptor ShelfPosition => Create(0xF702);
    /// <summary>Material glyph U+F86E.</summary>
    public IconDescriptor Shelves => Create(0xF86E);
    /// <summary>Material glyph U+E9E0.</summary>
    public IconDescriptor Shield => Create(0xE9E0);
    /// <summary>Material glyph U+FFF30.</summary>
    public IconDescriptor ShieldCard => Create(0xFFF30);
    /// <summary>Material glyph U+F686.</summary>
    public IconDescriptor ShieldLock => Create(0xF686);
    /// <summary>Material glyph U+F592.</summary>
    public IconDescriptor ShieldLocked => Create(0xF592);
    /// <summary>Material glyph U+EAA9.</summary>
    public IconDescriptor ShieldMoon => Create(0xEAA9);
    /// <summary>Material glyph U+F650.</summary>
    public IconDescriptor ShieldPerson => Create(0xF650);
    /// <summary>Material glyph U+F529.</summary>
    public IconDescriptor ShieldQuestion => Create(0xF529);
    /// <summary>Material glyph U+FFF2F.</summary>
    public IconDescriptor ShieldRadar => Create(0xFFF2F);
    /// <summary>Material glyph U+F2AD.</summary>
    public IconDescriptor ShieldToggle => Create(0xF2AD);
    /// <summary>Material glyph U+F30F.</summary>
    public IconDescriptor ShieldWatch => Create(0xF30F);
    /// <summary>Material glyph U+E78F.</summary>
    public IconDescriptor ShieldWithHeart => Create(0xE78F);
    /// <summary>Material glyph U+E78D.</summary>
    public IconDescriptor ShieldWithHouse => Create(0xE78D);
    /// <summary>Material glyph U+E5F2.</summary>
    public IconDescriptor Shift => Create(0xE5F2);
    /// <summary>Material glyph U+F7AE.</summary>
    public IconDescriptor ShiftLock => Create(0xF7AE);
    /// <summary>Material glyph U+F483.</summary>
    public IconDescriptor ShiftLockOff => Create(0xF483);
    /// <summary>Material glyph U+FFFB3.</summary>
    public IconDescriptor ShoeCleats => Create(0xFFFB3);
    /// <summary>Material glyph U+E8C9.</summary>
    public IconDescriptor Shop => Create(0xE8C9);
    /// <summary>Material glyph U+E8CA.</summary>
    public IconDescriptor Shop2 => Create(0xE8CA);
    /// <summary>Material glyph U+F1CC.</summary>
    public IconDescriptor ShoppingBag => Create(0xF1CC);
    /// <summary>Material glyph U+F39A.</summary>
    public IconDescriptor ShoppingBagSpeed => Create(0xF39A);
    /// <summary>Material glyph U+E8CB.</summary>
    public IconDescriptor ShoppingBasket => Create(0xE8CB);
    /// <summary>Material glyph U+EB88.</summary>
    public IconDescriptor ShoppingCartCheckout => Create(0xEB88);
    /// <summary>Material glyph U+F4F7.</summary>
    public IconDescriptor ShoppingCartOff => Create(0xF4F7);
    /// <summary>Material glyph U+EFB7.</summary>
    public IconDescriptor Shoppingmode => Create(0xEFB7);
    /// <summary>Material glyph U+E4D0.</summary>
    public IconDescriptor ShortStay => Create(0xE4D0);
    /// <summary>Material glyph U+E261.</summary>
    public IconDescriptor ShortText => Create(0xE261);
    /// <summary>Material glyph U+E6E1.</summary>
    public IconDescriptor ShowChart => Create(0xE6E1);
    /// <summary>Material glyph U+F061.</summary>
    public IconDescriptor Shower => Create(0xF061);
    /// <summary>Material glyph U+E043.</summary>
    public IconDescriptor Shuffle => Create(0xE043);
    /// <summary>Material glyph U+E9E1.</summary>
    public IconDescriptor ShuffleOn => Create(0xE9E1);
    /// <summary>Material glyph U+E43D.</summary>
    public IconDescriptor ShutterSpeed => Create(0xE43D);
    /// <summary>Material glyph U+F57E.</summary>
    public IconDescriptor ShutterSpeedAdd => Create(0xF57E);
    /// <summary>Material glyph U+F57D.</summary>
    public IconDescriptor ShutterSpeedMinus => Create(0xF57D);
    /// <summary>Material glyph U+F220.</summary>
    public IconDescriptor Sick => Create(0xF220);
    /// <summary>Material glyph U+E9E2.</summary>
    public IconDescriptor SideNavigation => Create(0xE9E2);
    /// <summary>Material glyph U+EBE5.</summary>
    public IconDescriptor SignLanguage => Create(0xEBE5);
    /// <summary>Material glyph U+F258.</summary>
    public IconDescriptor SignLanguage2 => Create(0xF258);
    /// <summary>Material glyph U+FFEE4.</summary>
    public IconDescriptor SignLanguageOff => Create(0xFFEE4);
    /// <summary>Material glyph U+F0A8.</summary>
    public IconDescriptor SignalCellular0Bar => Create(0xF0A8);
    /// <summary>Material glyph U+F0A9.</summary>
    public IconDescriptor SignalCellular1Bar => Create(0xF0A9);
    /// <summary>Material glyph U+F0AA.</summary>
    public IconDescriptor SignalCellular2Bar => Create(0xF0AA);
    /// <summary>Material glyph U+F0AB.</summary>
    public IconDescriptor SignalCellular3Bar => Create(0xF0AB);
    /// <summary>Material glyph U+E1C8.</summary>
    public IconDescriptor SignalCellular4Bar => Create(0xE1C8);
    /// <summary>Material glyph U+F7A9.</summary>
    public IconDescriptor SignalCellularAdd => Create(0xF7A9);
    /// <summary>Material glyph U+E202.</summary>
    public IconDescriptor SignalCellularAlt => Create(0xE202);
    /// <summary>Material glyph U+EBDF.</summary>
    public IconDescriptor SignalCellularAlt1Bar => Create(0xEBDF);
    /// <summary>Material glyph U+EBE3.</summary>
    public IconDescriptor SignalCellularAlt2Bar => Create(0xEBE3);
    /// <summary>Material glyph U+FFF8A.</summary>
    public IconDescriptor SignalCellularAltOff => Create(0xFFF8A);
    /// <summary>Material glyph U+F0AC.</summary>
    public IconDescriptor SignalCellularConnectedNoInternet0Bar => Create(0xF0AC);
    /// <summary>Material glyph U+E1CD.</summary>
    public IconDescriptor SignalCellularConnectedNoInternet4Bar => Create(0xE1CD);
    /// <summary>Material glyph U+F062.</summary>
    public IconDescriptor SignalCellularNodata => Create(0xF062);
    /// <summary>Material glyph U+E1CF.</summary>
    public IconDescriptor SignalCellularNull => Create(0xE1CF);
    /// <summary>Material glyph U+E1D0.</summary>
    public IconDescriptor SignalCellularOff => Create(0xE1D0);
    /// <summary>Material glyph U+F5A7.</summary>
    public IconDescriptor SignalCellularPause => Create(0xF5A7);
    /// <summary>Material glyph U+F239.</summary>
    public IconDescriptor SignalDisconnected => Create(0xF239);
    /// <summary>Material glyph U+F0B0.</summary>
    public IconDescriptor SignalWifi0Bar => Create(0xF0B0);
    /// <summary>Material glyph U+F065.</summary>
    public IconDescriptor SignalWifi4Bar => Create(0xF065);
    /// <summary>Material glyph U+E1E1.</summary>
    public IconDescriptor SignalWifi4BarLock => Create(0xE1E1);
    /// <summary>Material glyph U+F064.</summary>
    public IconDescriptor SignalWifiBad => Create(0xF064);
    /// <summary>Material glyph U+E1DA.</summary>
    public IconDescriptor SignalWifiOff => Create(0xE1DA);
    /// <summary>Material glyph U+F0EF.</summary>
    public IconDescriptor SignalWifiStatusbarNotConnected => Create(0xF0EF);
    /// <summary>Material glyph U+F067.</summary>
    public IconDescriptor SignalWifiStatusbarNull => Create(0xF067);
    /// <summary>Material glyph U+F74C.</summary>
    public IconDescriptor Signature => Create(0xF74C);
    /// <summary>Material glyph U+EB91.</summary>
    public IconDescriptor Signpost => Create(0xEB91);
    /// <summary>Material glyph U+E32B.</summary>
    public IconDescriptor SimCard => Create(0xE32B);
    /// <summary>Material glyph U+F068.</summary>
    public IconDescriptor SimCardDownload => Create(0xF068);
    /// <summary>Material glyph U+FFEC1.</summary>
    public IconDescriptor SimCardLock => Create(0xFFEC1);
    /// <summary>Material glyph U+F3E1.</summary>
    public IconDescriptor Simulation => Create(0xF3E1);
    /// <summary>Material glyph U+FFED9.</summary>
    public IconDescriptor SingleArrow => Create(0xFFED9);
    /// <summary>Material glyph U+EA48.</summary>
    public IconDescriptor SingleBed => Create(0xEA48);
    /// <summary>Material glyph U+F069.</summary>
    public IconDescriptor Sip => Create(0xF069);
    /// <summary>Material glyph U+F3A7.</summary>
    public IconDescriptor Siren => Create(0xF3A7);
    /// <summary>Material glyph U+F3A6.</summary>
    public IconDescriptor SirenCheck => Create(0xF3A6);
    /// <summary>Material glyph U+F3A5.</summary>
    public IconDescriptor SirenOpen => Create(0xF3A5);
    /// <summary>Material glyph U+F3A4.</summary>
    public IconDescriptor SirenQuestion => Create(0xF3A4);
    /// <summary>Material glyph U+E511.</summary>
    public IconDescriptor Skateboarding => Create(0xE511);
    /// <summary>Material glyph U+F899.</summary>
    public IconDescriptor Skeleton => Create(0xF899);
    /// <summary>Material glyph U+F543.</summary>
    public IconDescriptor Skillet => Create(0xF543);
    /// <summary>Material glyph U+F544.</summary>
    public IconDescriptor SkilletCooktop => Create(0xF544);
    /// <summary>Material glyph U+E044.</summary>
    public IconDescriptor SkipNext => Create(0xE044);
    /// <summary>Material glyph U+E045.</summary>
    public IconDescriptor SkipPrevious => Create(0xE045);
    /// <summary>Material glyph U+F89A.</summary>
    public IconDescriptor Skull => Create(0xF89A);
    /// <summary>Material glyph U+F370.</summary>
    public IconDescriptor SkullList => Create(0xF370);
    /// <summary>Material glyph U+F4AB.</summary>
    public IconDescriptor SlabSerif => Create(0xF4AB);
    /// <summary>Material glyph U+E512.</summary>
    public IconDescriptor Sledding => Create(0xE512);
    /// <summary>Material glyph U+E213.</summary>
    public IconDescriptor Sleep => Create(0xE213);
    /// <summary>Material glyph U+F6B7.</summary>
    public IconDescriptor SleepScore => Create(0xF6B7);
    /// <summary>Material glyph U+F822.</summary>
    public IconDescriptor SlideLibrary => Create(0xF822);
    /// <summary>Material glyph U+E9E3.</summary>
    public IconDescriptor Sliders => Create(0xE9E3);
    /// <summary>Material glyph U+E41B.</summary>
    public IconDescriptor Slideshow => Create(0xE41B);
    /// <summary>Material glyph U+E068.</summary>
    public IconDescriptor SlowMotionVideo => Create(0xE068);
    /// <summary>Material glyph U+F1C1.</summary>
    public IconDescriptor SmartButton => Create(0xF1C1);
    /// <summary>Material glyph U+F4A5.</summary>
    public IconDescriptor SmartCardReader => Create(0xF4A5);
    /// <summary>Material glyph U+F4A6.</summary>
    public IconDescriptor SmartCardReaderOff => Create(0xF4A6);
    /// <summary>Material glyph U+F06A.</summary>
    public IconDescriptor SmartDisplay => Create(0xF06A);
    /// <summary>Material glyph U+E844.</summary>
    public IconDescriptor SmartOutlet => Create(0xE844);
    /// <summary>Material glyph U+F06C.</summary>
    public IconDescriptor SmartToy => Create(0xF06C);
    /// <summary>Material glyph U+F74B.</summary>
    public IconDescriptor SmbShare => Create(0xF74B);
    /// <summary>Material glyph U+EB4A.</summary>
    public IconDescriptor SmokeFree => Create(0xEB4A);
    /// <summary>Material glyph U+EB4B.</summary>
    public IconDescriptor SmokingRooms => Create(0xEB4B);
    /// <summary>Material glyph U+E625.</summary>
    public IconDescriptor Sms => Create(0xE625);
    /// <summary>Material glyph U+FFEDE.</summary>
    public IconDescriptor Snail => Create(0xFFEDE);
    /// <summary>Material glyph U+F1C7.</summary>
    public IconDescriptor SnippetFolder => Create(0xF1C7);
    /// <summary>Material glyph U+E046.</summary>
    public IconDescriptor Snooze => Create(0xE046);
    /// <summary>Material glyph U+E513.</summary>
    public IconDescriptor Snowboarding => Create(0xE513);
    /// <summary>Material glyph U+ED5B.</summary>
    public IconDescriptor Snowflake => Create(0xED5B);
    /// <summary>Material glyph U+E80F.</summary>
    public IconDescriptor Snowing => Create(0xE80F);
    /// <summary>Material glyph U+F61C.</summary>
    public IconDescriptor SnowingHeavy => Create(0xF61C);
    /// <summary>Material glyph U+E503.</summary>
    public IconDescriptor Snowmobile => Create(0xE503);
    /// <summary>Material glyph U+E514.</summary>
    public IconDescriptor Snowshoeing => Create(0xE514);
    /// <summary>Material glyph U+F1B2.</summary>
    public IconDescriptor Soap => Create(0xF1B2);
    /// <summary>Material glyph U+EF36.</summary>
    public IconDescriptor Soba => Create(0xEF36);
    /// <summary>Material glyph U+E1CB.</summary>
    public IconDescriptor SocialDistance => Create(0xE1CB);
    /// <summary>Material glyph U+F6A0.</summary>
    public IconDescriptor SocialLeaderboard => Create(0xF6A0);
    /// <summary>Material glyph U+EC0F.</summary>
    public IconDescriptor SolarPower => Create(0xEC0F);
    /// <summary>Material glyph U+EF35.</summary>
    public IconDescriptor SoloDining => Create(0xEF35);
    /// <summary>Material glyph U+E164.</summary>
    public IconDescriptor Sort => Create(0xE164);
    /// <summary>Material glyph U+E053.</summary>
    public IconDescriptor SortByAlpha => Create(0xE053);
    /// <summary>Material glyph U+EBF7.</summary>
    public IconDescriptor Sos => Create(0xEBF7);
    /// <summary>Material glyph U+F149.</summary>
    public IconDescriptor SoundDetectionDogBarking => Create(0xF149);
    /// <summary>Material glyph U+F14A.</summary>
    public IconDescriptor SoundDetectionGlassBreak => Create(0xF14A);
    /// <summary>Material glyph U+F14B.</summary>
    public IconDescriptor SoundDetectionLoudSound => Create(0xF14B);
    /// <summary>Material glyph U+F6B4.</summary>
    public IconDescriptor SoundSampler => Create(0xF6B4);
    /// <summary>Material glyph U+FFF72.</summary>
    public IconDescriptor Soundbar => Create(0xFFF72);
    /// <summary>Material glyph U+E7D3.</summary>
    public IconDescriptor SoupKitchen => Create(0xE7D3);
    /// <summary>Material glyph U+F1C8.</summary>
    public IconDescriptor Source => Create(0xF1C8);
    /// <summary>Material glyph U+E527.</summary>
    public IconDescriptor SourceEnvironment => Create(0xE527);
    /// <summary>Material glyph U+E12D.</summary>
    public IconDescriptor SourceNotes => Create(0xE12D);
    /// <summary>Material glyph U+F1E3.</summary>
    public IconDescriptor South => Create(0xF1E3);
    /// <summary>Material glyph U+E7E4.</summary>
    public IconDescriptor SouthAmerica => Create(0xE7E4);
    /// <summary>Material glyph U+F1E4.</summary>
    public IconDescriptor SouthEast => Create(0xF1E4);
    /// <summary>Material glyph U+F1E5.</summary>
    public IconDescriptor SouthWest => Create(0xF1E5);
    /// <summary>Material glyph U+EB4C.</summary>
    public IconDescriptor Spa => Create(0xEB4C);
    /// <summary>Material glyph U+E256.</summary>
    public IconDescriptor SpaceBar => Create(0xE256);
    /// <summary>Material glyph U+E66B.</summary>
    public IconDescriptor SpaceDashboard => Create(0xE66B);
    /// <summary>Material glyph U+FFF8C.</summary>
    public IconDescriptor SpaceDashboard2 => Create(0xFFF8C);
    /// <summary>Material glyph U+EBEB.</summary>
    public IconDescriptor SpatialAudio => Create(0xEBEB);
    /// <summary>Material glyph U+EBE8.</summary>
    public IconDescriptor SpatialAudioOff => Create(0xEBE8);
    /// <summary>Material glyph U+FFEB6.</summary>
    public IconDescriptor SpatialGallery => Create(0xFFEB6);
    /// <summary>Material glyph U+F4CF.</summary>
    public IconDescriptor SpatialSpeaker => Create(0xF4CF);
    /// <summary>Material glyph U+EBEA.</summary>
    public IconDescriptor SpatialTracking => Create(0xEBEA);
    /// <summary>Material glyph U+E32D.</summary>
    public IconDescriptor Speaker => Create(0xE32D);
    /// <summary>Material glyph U+FFF71.</summary>
    public IconDescriptor Speaker2 => Create(0xFFF71);
    /// <summary>Material glyph U+FFEB7.</summary>
    public IconDescriptor Speaker3 => Create(0xFFEB7);
    /// <summary>Material glyph U+E32E.</summary>
    public IconDescriptor SpeakerGroup => Create(0xE32E);
    /// <summary>Material glyph U+E8CD.</summary>
    public IconDescriptor SpeakerNotes => Create(0xE8CD);
    /// <summary>Material glyph U+E92A.</summary>
    public IconDescriptor SpeakerNotesOff => Create(0xE92A);
    /// <summary>Material glyph U+E0D2.</summary>
    public IconDescriptor SpeakerPhone => Create(0xE0D2);
    /// <summary>Material glyph U+F74A.</summary>
    public IconDescriptor SpecialCharacter => Create(0xF74A);
    /// <summary>Material glyph U+F872.</summary>
    public IconDescriptor SpecificGravity => Create(0xF872);
    /// <summary>Material glyph U+F8A7.</summary>
    public IconDescriptor SpeechToText => Create(0xF8A7);
    /// <summary>Material glyph U+FFEC9.</summary>
    public IconDescriptor SpeechToText2 => Create(0xFFEC9);
    /// <summary>Material glyph U+E9E4.</summary>
    public IconDescriptor Speed => Create(0xE9E4);
    /// <summary>Material glyph U+F4D4.</summary>
    public IconDescriptor Speed025 => Create(0xF4D4);
    /// <summary>Material glyph U+F498.</summary>
    public IconDescriptor Speed02X => Create(0xF498);
    /// <summary>Material glyph U+F4E2.</summary>
    public IconDescriptor Speed05 => Create(0xF4E2);
    /// <summary>Material glyph U+F497.</summary>
    public IconDescriptor Speed05X => Create(0xF497);
    /// <summary>Material glyph U+F4D3.</summary>
    public IconDescriptor Speed075 => Create(0xF4D3);
    /// <summary>Material glyph U+F496.</summary>
    public IconDescriptor Speed07X => Create(0xF496);
    /// <summary>Material glyph U+F4E1.</summary>
    public IconDescriptor Speed12 => Create(0xF4E1);
    /// <summary>Material glyph U+F4D2.</summary>
    public IconDescriptor Speed125 => Create(0xF4D2);
    /// <summary>Material glyph U+F495.</summary>
    public IconDescriptor Speed12X => Create(0xF495);
    /// <summary>Material glyph U+F4E0.</summary>
    public IconDescriptor Speed15 => Create(0xF4E0);
    /// <summary>Material glyph U+F494.</summary>
    public IconDescriptor Speed15X => Create(0xF494);
    /// <summary>Material glyph U+F4D1.</summary>
    public IconDescriptor Speed175 => Create(0xF4D1);
    /// <summary>Material glyph U+F493.</summary>
    public IconDescriptor Speed17X => Create(0xF493);
    /// <summary>Material glyph U+FFF38.</summary>
    public IconDescriptor Speed2 => Create(0xFFF38);
    /// <summary>Material glyph U+F4EB.</summary>
    public IconDescriptor Speed2X => Create(0xF4EB);
    /// <summary>Material glyph U+FFF37.</summary>
    public IconDescriptor Speed3 => Create(0xFFF37);
    /// <summary>Material glyph U+FFF36.</summary>
    public IconDescriptor Speed4 => Create(0xFFF36);
    /// <summary>Material glyph U+FFE94.</summary>
    public IconDescriptor Speed4Progress => Create(0xFFE94);
    /// <summary>Material glyph U+F470.</summary>
    public IconDescriptor SpeedCamera => Create(0xF470);
    /// <summary>Material glyph U+E8CE.</summary>
    public IconDescriptor Spellcheck => Create(0xE8CE);
    /// <summary>Material glyph U+F3BF.</summary>
    public IconDescriptor SplitScene => Create(0xF3BF);
    /// <summary>Material glyph U+FFEF7.</summary>
    public IconDescriptor SplitScene2 => Create(0xFFEF7);
    /// <summary>Material glyph U+F2FF.</summary>
    public IconDescriptor SplitSceneDown => Create(0xF2FF);
    /// <summary>Material glyph U+F2FE.</summary>
    public IconDescriptor SplitSceneLeft => Create(0xF2FE);
    /// <summary>Material glyph U+F2FD.</summary>
    public IconDescriptor SplitSceneRight => Create(0xF2FD);
    /// <summary>Material glyph U+F2FC.</summary>
    public IconDescriptor SplitSceneUp => Create(0xF2FC);
    /// <summary>Material glyph U+F06D.</summary>
    public IconDescriptor Splitscreen => Create(0xF06D);
    /// <summary>Material glyph U+F4FD.</summary>
    public IconDescriptor SplitscreenAdd => Create(0xF4FD);
    /// <summary>Material glyph U+F676.</summary>
    public IconDescriptor SplitscreenBottom => Create(0xF676);
    /// <summary>Material glyph U+F459.</summary>
    public IconDescriptor SplitscreenLandscape => Create(0xF459);
    /// <summary>Material glyph U+FFFBA.</summary>
    public IconDescriptor SplitscreenLandscapeAdd => Create(0xFFFBA);
    /// <summary>Material glyph U+F675.</summary>
    public IconDescriptor SplitscreenLeft => Create(0xF675);
    /// <summary>Material glyph U+F458.</summary>
    public IconDescriptor SplitscreenPortrait => Create(0xF458);
    /// <summary>Material glyph U+F674.</summary>
    public IconDescriptor SplitscreenRight => Create(0xF674);
    /// <summary>Material glyph U+F673.</summary>
    public IconDescriptor SplitscreenTop => Create(0xF673);
    /// <summary>Material glyph U+F4FC.</summary>
    public IconDescriptor SplitscreenVerticalAdd => Create(0xF4FC);
    /// <summary>Material glyph U+F6DB.</summary>
    public IconDescriptor Spo2 => Create(0xF6DB);
    /// <summary>Material glyph U+E9A7.</summary>
    public IconDescriptor Spoke => Create(0xE9A7);
    /// <summary>Material glyph U+EA30.</summary>
    public IconDescriptor Sports => Create(0xEA30);
    /// <summary>Material glyph U+EFB8.</summary>
    public IconDescriptor SportsAndOutdoors => Create(0xEFB8);
    /// <summary>Material glyph U+F1F3.</summary>
    public IconDescriptor SportsBar => Create(0xF1F3);
    /// <summary>Material glyph U+EA51.</summary>
    public IconDescriptor SportsBaseball => Create(0xEA51);
    /// <summary>Material glyph U+EA26.</summary>
    public IconDescriptor SportsBasketball => Create(0xEA26);
    /// <summary>Material glyph U+EA27.</summary>
    public IconDescriptor SportsCricket => Create(0xEA27);
    /// <summary>Material glyph U+EA28.</summary>
    public IconDescriptor SportsEsports => Create(0xEA28);
    /// <summary>Material glyph U+EA29.</summary>
    public IconDescriptor SportsFootball => Create(0xEA29);
    /// <summary>Material glyph U+EA2A.</summary>
    public IconDescriptor SportsGolf => Create(0xEA2A);
    /// <summary>Material glyph U+EBC4.</summary>
    public IconDescriptor SportsGymnastics => Create(0xEBC4);
    /// <summary>Material glyph U+EA33.</summary>
    public IconDescriptor SportsHandball => Create(0xEA33);
    /// <summary>Material glyph U+EA2B.</summary>
    public IconDescriptor SportsHockey => Create(0xEA2B);
    /// <summary>Material glyph U+EA34.</summary>
    public IconDescriptor SportsKabaddi => Create(0xEA34);
    /// <summary>Material glyph U+EAE9.</summary>
    public IconDescriptor SportsMartialArts => Create(0xEAE9);
    /// <summary>Material glyph U+EA2C.</summary>
    public IconDescriptor SportsMma => Create(0xEA2C);
    /// <summary>Material glyph U+EA2D.</summary>
    public IconDescriptor SportsMotorsports => Create(0xEA2D);
    /// <summary>Material glyph U+EA2E.</summary>
    public IconDescriptor SportsRugby => Create(0xEA2E);
    /// <summary>Material glyph U+F06E.</summary>
    public IconDescriptor SportsScore => Create(0xF06E);
    /// <summary>Material glyph U+EA2F.</summary>
    public IconDescriptor SportsSoccer => Create(0xEA2F);
    /// <summary>Material glyph U+EA32.</summary>
    public IconDescriptor SportsTennis => Create(0xEA32);
    /// <summary>Material glyph U+EA31.</summary>
    public IconDescriptor SportsVolleyball => Create(0xEA31);
    /// <summary>Material glyph U+E29A.</summary>
    public IconDescriptor Sprinkler => Create(0xE29A);
    /// <summary>Material glyph U+F81F.</summary>
    public IconDescriptor Sprint => Create(0xF81F);
    /// <summary>Material glyph U+FFF95.</summary>
    public IconDescriptor Sql => Create(0xFFF95);
    /// <summary>Material glyph U+EB36.</summary>
    public IconDescriptor Square => Create(0xEB36);
    /// <summary>Material glyph U+EEC7.</summary>
    public IconDescriptor SquareCircle => Create(0xEEC7);
    /// <summary>Material glyph U+F3B3.</summary>
    public IconDescriptor SquareDot => Create(0xF3B3);
    /// <summary>Material glyph U+EA49.</summary>
    public IconDescriptor SquareFoot => Create(0xEA49);
    /// <summary>Material glyph U+EB66.</summary>
    public IconDescriptor SsidChart => Create(0xEB66);
    /// <summary>Material glyph U+F609.</summary>
    public IconDescriptor Stack => Create(0xF609);
    /// <summary>Material glyph U+F359.</summary>
    public IconDescriptor StackGroup => Create(0xF359);
    /// <summary>Material glyph U+F41C.</summary>
    public IconDescriptor StackHexagon => Create(0xF41C);
    /// <summary>Material glyph U+F608.</summary>
    public IconDescriptor StackOff => Create(0xF608);
    /// <summary>Material glyph U+F607.</summary>
    public IconDescriptor StackStar => Create(0xF607);
    /// <summary>Material glyph U+E9E6.</summary>
    public IconDescriptor StackedBarChart => Create(0xE9E6);
    /// <summary>Material glyph U+E6C7.</summary>
    public IconDescriptor StackedEmail => Create(0xE6C7);
    /// <summary>Material glyph U+E6C9.</summary>
    public IconDescriptor StackedInbox => Create(0xE6C9);
    /// <summary>Material glyph U+F22B.</summary>
    public IconDescriptor StackedLineChart => Create(0xF22B);
    /// <summary>Material glyph U+F500.</summary>
    public IconDescriptor Stacks => Create(0xF500);
    /// <summary>Material glyph U+F135.</summary>
    public IconDescriptor StadiaController => Create(0xF135);
    /// <summary>Material glyph U+EB90.</summary>
    public IconDescriptor Stadium => Create(0xEB90);
    /// <summary>Material glyph U+F1A9.</summary>
    public IconDescriptor Stairs => Create(0xF1A9);
    /// <summary>Material glyph U+F46C.</summary>
    public IconDescriptor Stairs2 => Create(0xF46C);
    /// <summary>Material glyph U+E839.</summary>
    public IconDescriptor StarHalf => Create(0xE839);
    /// <summary>Material glyph U+F0EC.</summary>
    public IconDescriptor StarRate => Create(0xF0EC);
    /// <summary>Material glyph U+EC45.</summary>
    public IconDescriptor StarRateHalf => Create(0xEC45);
    /// <summary>Material glyph U+F31D.</summary>
    public IconDescriptor StarShine => Create(0xF31D);
    /// <summary>Material glyph U+E8D0.</summary>
    public IconDescriptor Stars => Create(0xE8D0);
    /// <summary>Material glyph U+F31C.</summary>
    public IconDescriptor Stars2 => Create(0xF31C);
    /// <summary>Material glyph U+E089.</summary>
    public IconDescriptor Start => Create(0xE089);
    /// <summary>Material glyph U+E697.</summary>
    public IconDescriptor Stat0 => Create(0xE697);
    /// <summary>Material glyph U+E698.</summary>
    public IconDescriptor Stat1 => Create(0xE698);
    /// <summary>Material glyph U+E699.</summary>
    public IconDescriptor Stat2 => Create(0xE699);
    /// <summary>Material glyph U+E69A.</summary>
    public IconDescriptor Stat3 => Create(0xE69A);
    /// <summary>Material glyph U+E69B.</summary>
    public IconDescriptor StatMinus1 => Create(0xE69B);
    /// <summary>Material glyph U+E69C.</summary>
    public IconDescriptor StatMinus2 => Create(0xE69C);
    /// <summary>Material glyph U+E69D.</summary>
    public IconDescriptor StatMinus3 => Create(0xE69D);
    /// <summary>Material glyph U+FFEBD.</summary>
    public IconDescriptor SteeringWheelCool => Create(0xFFEBD);
    /// <summary>Material glyph U+F32B.</summary>
    public IconDescriptor SteeringWheelHeat => Create(0xF32B);
    /// <summary>Material glyph U+F6FE.</summary>
    public IconDescriptor Step => Create(0xF6FE);
    /// <summary>Material glyph U+F701.</summary>
    public IconDescriptor StepInto => Create(0xF701);
    /// <summary>Material glyph U+F700.</summary>
    public IconDescriptor StepOut => Create(0xF700);
    /// <summary>Material glyph U+F6FF.</summary>
    public IconDescriptor StepOver => Create(0xF6FF);
    /// <summary>Material glyph U+E9E7.</summary>
    public IconDescriptor Steppers => Create(0xE9E7);
    /// <summary>Material glyph U+F6DA.</summary>
    public IconDescriptor Steps => Create(0xF6DA);
    /// <summary>Material glyph U+F805.</summary>
    public IconDescriptor Stethoscope => Create(0xF805);
    /// <summary>Material glyph U+F807.</summary>
    public IconDescriptor StethoscopeArrow => Create(0xF807);
    /// <summary>Material glyph U+F806.</summary>
    public IconDescriptor StethoscopeCheck => Create(0xF806);
    /// <summary>Material glyph U+E707.</summary>
    public IconDescriptor Sticker => Create(0xE707);
    /// <summary>Material glyph U+EEC2.</summary>
    public IconDescriptor StickerAdd => Create(0xEEC2);
    /// <summary>Material glyph U+E9E8.</summary>
    public IconDescriptor StickyNote => Create(0xE9E8);
    /// <summary>Material glyph U+F1FC.</summary>
    public IconDescriptor StickyNote2 => Create(0xF1FC);
    /// <summary>Material glyph U+F570.</summary>
    public IconDescriptor StockMedia => Create(0xF570);
    /// <summary>Material glyph U+F545.</summary>
    public IconDescriptor Stockpot => Create(0xF545);
    /// <summary>Material glyph U+E047.</summary>
    public IconDescriptor Stop => Create(0xE047);
    /// <summary>Material glyph U+EF71.</summary>
    public IconDescriptor StopCircle => Create(0xEF71);
    /// <summary>Material glyph U+E0E3.</summary>
    public IconDescriptor StopScreenShare => Create(0xE0E3);
    /// <summary>Material glyph U+E1DB.</summary>
    public IconDescriptor Storage => Create(0xE1DB);
    /// <summary>Material glyph U+E8D1.</summary>
    public IconDescriptor Store => Create(0xE8D1);
    /// <summary>Material glyph U+EA12.</summary>
    public IconDescriptor Storefront => Create(0xEA12);
    /// <summary>Material glyph U+F070.</summary>
    public IconDescriptor Storm => Create(0xF070);
    /// <summary>Material glyph U+EB95.</summary>
    public IconDescriptor Straight => Create(0xEB95);
    /// <summary>Material glyph U+E41C.</summary>
    public IconDescriptor Straighten => Create(0xE41C);
    /// <summary>Material glyph U+F5DF.</summary>
    public IconDescriptor Strategy => Create(0xF5DF);
    /// <summary>Material glyph U+E9E9.</summary>
    public IconDescriptor Stream => Create(0xE9E9);
    /// <summary>Material glyph U+E56E.</summary>
    public IconDescriptor Streetview => Create(0xE56E);
    /// <summary>Material glyph U+F6D9.</summary>
    public IconDescriptor StressManagement => Create(0xF6D9);
    /// <summary>Material glyph U+E257.</summary>
    public IconDescriptor StrikethroughS => Create(0xE257);
    /// <summary>Material glyph U+F749.</summary>
    public IconDescriptor StrokeFull => Create(0xF749);
    /// <summary>Material glyph U+F748.</summary>
    public IconDescriptor StrokePartial => Create(0xF748);
    /// <summary>Material glyph U+F1AE.</summary>
    public IconDescriptor Stroller => Create(0xF1AE);
    /// <summary>Material glyph U+E41D.</summary>
    public IconDescriptor Style => Create(0xE41D);
    /// <summary>Material glyph U+E273.</summary>
    public IconDescriptor Styler => Create(0xE273);
    /// <summary>Material glyph U+F604.</summary>
    public IconDescriptor Stylus => Create(0xF604);
    /// <summary>Material glyph U+F366.</summary>
    public IconDescriptor StylusBrush => Create(0xF366);
    /// <summary>Material glyph U+F365.</summary>
    public IconDescriptor StylusFountainPen => Create(0xF365);
    /// <summary>Material glyph U+F364.</summary>
    public IconDescriptor StylusHighlighter => Create(0xF364);
    /// <summary>Material glyph U+F747.</summary>
    public IconDescriptor StylusLaserPointer => Create(0xF747);
    /// <summary>Material glyph U+F603.</summary>
    public IconDescriptor StylusNote => Create(0xF603);
    /// <summary>Material glyph U+F363.</summary>
    public IconDescriptor StylusPen => Create(0xF363);
    /// <summary>Material glyph U+F362.</summary>
    public IconDescriptor StylusPencil => Create(0xF362);
    /// <summary>Material glyph U+E5D9.</summary>
    public IconDescriptor SubdirectoryArrowLeft => Create(0xE5D9);
    /// <summary>Material glyph U+E5DA.</summary>
    public IconDescriptor SubdirectoryArrowRight => Create(0xE5DA);
    /// <summary>Material glyph U+E9EA.</summary>
    public IconDescriptor Subheader => Create(0xE9EA);
    /// <summary>Material glyph U+E8D2.</summary>
    public IconDescriptor Subject => Create(0xE8D2);
    /// <summary>Material glyph U+F111.</summary>
    public IconDescriptor Subscript => Create(0xF111);
    /// <summary>Material glyph U+E064.</summary>
    public IconDescriptor Subscriptions => Create(0xE064);
    /// <summary>Material glyph U+E048.</summary>
    public IconDescriptor Subtitles => Create(0xE048);
    /// <summary>Material glyph U+F355.</summary>
    public IconDescriptor SubtitlesGear => Create(0xF355);
    /// <summary>Material glyph U+EF72.</summary>
    public IconDescriptor SubtitlesOff => Create(0xEF72);
    /// <summary>Material glyph U+E56F.</summary>
    public IconDescriptor Subway => Create(0xE56F);
    /// <summary>Material glyph U+F287.</summary>
    public IconDescriptor SubwayWalk => Create(0xF287);
    /// <summary>Material glyph U+FFF70.</summary>
    public IconDescriptor Subwoofer => Create(0xFFF70);
    /// <summary>Material glyph U+F071.</summary>
    public IconDescriptor Summarize => Create(0xF071);
    /// <summary>Material glyph U+E81A.</summary>
    public IconDescriptor Sunny => Create(0xE81A);
    /// <summary>Material glyph U+E819.</summary>
    public IconDescriptor SunnySnowing => Create(0xE819);
    /// <summary>Material glyph U+F112.</summary>
    public IconDescriptor Superscript => Create(0xF112);
    /// <summary>Material glyph U+E939.</summary>
    public IconDescriptor SupervisedUserCircle => Create(0xE939);
    /// <summary>Material glyph U+F60E.</summary>
    public IconDescriptor SupervisedUserCircleOff => Create(0xF60E);
    /// <summary>Material glyph U+E8D3.</summary>
    public IconDescriptor SupervisorAccount => Create(0xE8D3);
    /// <summary>Material glyph U+EF73.</summary>
    public IconDescriptor Support => Create(0xEF73);
    /// <summary>Material glyph U+F0E2.</summary>
    public IconDescriptor SupportAgent => Create(0xF0E2);
    /// <summary>Material glyph U+E515.</summary>
    public IconDescriptor Surfing => Create(0xE515);
    /// <summary>Material glyph U+E131.</summary>
    public IconDescriptor Surgical => Create(0xE131);
    /// <summary>Material glyph U+E049.</summary>
    public IconDescriptor SurroundSound => Create(0xE049);
    /// <summary>Material glyph U+E0D7.</summary>
    public IconDescriptor SwapCalls => Create(0xE0D7);
    /// <summary>Material glyph U+E69E.</summary>
    public IconDescriptor SwapDrivingApps => Create(0xE69E);
    /// <summary>Material glyph U+E69F.</summary>
    public IconDescriptor SwapDrivingAppsWheel => Create(0xE69F);
    /// <summary>Material glyph U+E8D4.</summary>
    public IconDescriptor SwapHoriz => Create(0xE8D4);
    /// <summary>Material glyph U+E933.</summary>
    public IconDescriptor SwapHorizontalCircle => Create(0xE933);
    /// <summary>Material glyph U+E8D6.</summary>
    public IconDescriptor SwapVerticalCircle => Create(0xE8D6);
    /// <summary>Material glyph U+E6AC.</summary>
    public IconDescriptor Sweep => Create(0xE6AC);
    /// <summary>Material glyph U+E9EC.</summary>
    public IconDescriptor Swipe => Create(0xE9EC);
    /// <summary>Material glyph U+EB53.</summary>
    public IconDescriptor SwipeDown => Create(0xEB53);
    /// <summary>Material glyph U+EB30.</summary>
    public IconDescriptor SwipeDownAlt => Create(0xEB30);
    /// <summary>Material glyph U+EB59.</summary>
    public IconDescriptor SwipeLeft => Create(0xEB59);
    /// <summary>Material glyph U+FFF94.</summary>
    public IconDescriptor SwipeLeft2 => Create(0xFFF94);
    /// <summary>Material glyph U+EB33.</summary>
    public IconDescriptor SwipeLeftAlt => Create(0xEB33);
    /// <summary>Material glyph U+EB52.</summary>
    public IconDescriptor SwipeRight => Create(0xEB52);
    /// <summary>Material glyph U+FFF93.</summary>
    public IconDescriptor SwipeRight2 => Create(0xFFF93);
    /// <summary>Material glyph U+EB56.</summary>
    public IconDescriptor SwipeRightAlt => Create(0xEB56);
    /// <summary>Material glyph U+EB2E.</summary>
    public IconDescriptor SwipeUp => Create(0xEB2E);
    /// <summary>Material glyph U+EB35.</summary>
    public IconDescriptor SwipeUpAlt => Create(0xEB35);
    /// <summary>Material glyph U+EB51.</summary>
    public IconDescriptor SwipeVertical => Create(0xEB51);
    /// <summary>Material glyph U+E1F4.</summary>
    public IconDescriptor Switch => Create(0xE1F4);
    /// <summary>Material glyph U+F6FD.</summary>
    public IconDescriptor SwitchAccess => Create(0xF6FD);
    /// <summary>Material glyph U+F506.</summary>
    public IconDescriptor SwitchAccess2 => Create(0xF506);
    /// <summary>Material glyph U+F34D.</summary>
    public IconDescriptor SwitchAccess3 => Create(0xF34D);
    /// <summary>Material glyph U+E7E1.</summary>
    public IconDescriptor SwitchAccessShortcut => Create(0xE7E1);
    /// <summary>Material glyph U+E7E2.</summary>
    public IconDescriptor SwitchAccessShortcutAdd => Create(0xE7E2);
    /// <summary>Material glyph U+E9ED.</summary>
    public IconDescriptor SwitchAccount => Create(0xE9ED);
    /// <summary>Material glyph U+E41E.</summary>
    public IconDescriptor SwitchCamera => Create(0xE41E);
    /// <summary>Material glyph U+F1D1.</summary>
    public IconDescriptor SwitchLeft => Create(0xF1D1);
    /// <summary>Material glyph U+FFF6F.</summary>
    public IconDescriptor SwitchOff => Create(0xFFF6F);
    /// <summary>Material glyph U+F1D2.</summary>
    public IconDescriptor SwitchRight => Create(0xF1D2);
    /// <summary>Material glyph U+E41F.</summary>
    public IconDescriptor SwitchVideo => Create(0xE41F);
    /// <summary>Material glyph U+E733.</summary>
    public IconDescriptor Switches => Create(0xE733);
    /// <summary>Material glyph U+F5DE.</summary>
    public IconDescriptor SwordRose => Create(0xF5DE);
    /// <summary>Material glyph U+F889.</summary>
    public IconDescriptor Swords => Create(0xF889);
    /// <summary>Material glyph U+E132.</summary>
    public IconDescriptor Symptoms => Create(0xE132);
    /// <summary>Material glyph U+EAB0.</summary>
    public IconDescriptor Synagogue => Create(0xEAB0);
    /// <summary>Material glyph U+E627.</summary>
    public IconDescriptor Sync => Create(0xE627);
    /// <summary>Material glyph U+EA18.</summary>
    public IconDescriptor SyncAlt => Create(0xEA18);
    /// <summary>Material glyph U+F37C.</summary>
    public IconDescriptor SyncArrowDown => Create(0xF37C);
    /// <summary>Material glyph U+F37B.</summary>
    public IconDescriptor SyncArrowUp => Create(0xF37B);
    /// <summary>Material glyph U+F41A.</summary>
    public IconDescriptor SyncDesktop => Create(0xF41A);
    /// <summary>Material glyph U+E628.</summary>
    public IconDescriptor SyncDisabled => Create(0xE628);
    /// <summary>Material glyph U+EAEE.</summary>
    public IconDescriptor SyncLock => Create(0xEAEE);
    /// <summary>Material glyph U+E629.</summary>
    public IconDescriptor SyncProblem => Create(0xE629);
    /// <summary>Material glyph U+F820.</summary>
    public IconDescriptor SyncSavedLocally => Create(0xF820);
    /// <summary>Material glyph U+F264.</summary>
    public IconDescriptor SyncSavedLocallyOff => Create(0xF264);
    /// <summary>Material glyph U+E133.</summary>
    public IconDescriptor Syringe => Create(0xE133);
    /// <summary>Material glyph U+E8D7.</summary>
    public IconDescriptor SystemUpdateAlt => Create(0xE8D7);
    /// <summary>Material glyph U+E8D8.</summary>
    public IconDescriptor Tab => Create(0xE8D8);
    /// <summary>Material glyph U+F745.</summary>
    public IconDescriptor TabClose => Create(0xF745);
    /// <summary>Material glyph U+F3D0.</summary>
    public IconDescriptor TabCloseInactive => Create(0xF3D0);
    /// <summary>Material glyph U+F746.</summary>
    public IconDescriptor TabCloseRight => Create(0xF746);
    /// <summary>Material glyph U+F744.</summary>
    public IconDescriptor TabDuplicate => Create(0xF744);
    /// <summary>Material glyph U+F743.</summary>
    public IconDescriptor TabGroup => Create(0xF743);
    /// <summary>Material glyph U+F43B.</summary>
    public IconDescriptor TabInactive => Create(0xF43B);
    /// <summary>Material glyph U+F742.</summary>
    public IconDescriptor TabMove => Create(0xF742);
    /// <summary>Material glyph U+F741.</summary>
    public IconDescriptor TabNewRight => Create(0xF741);
    /// <summary>Material glyph U+F740.</summary>
    public IconDescriptor TabRecent => Create(0xF740);
    /// <summary>Material glyph U+F2F2.</summary>
    public IconDescriptor TabSearch => Create(0xF2F2);
    /// <summary>Material glyph U+E8D9.</summary>
    public IconDescriptor TabUnselected => Create(0xE8D9);
    /// <summary>Material glyph U+F191.</summary>
    public IconDescriptor Table => Create(0xF191);
    /// <summary>Material glyph U+EAD2.</summary>
    public IconDescriptor TableBar => Create(0xEAD2);
    /// <summary>Material glyph U+E265.</summary>
    public IconDescriptor TableChart => Create(0xE265);
    /// <summary>Material glyph U+F6EF.</summary>
    public IconDescriptor TableChartView => Create(0xF6EF);
    /// <summary>Material glyph U+F3C7.</summary>
    public IconDescriptor TableConvert => Create(0xF3C7);
    /// <summary>Material glyph U+F3C6.</summary>
    public IconDescriptor TableEdit => Create(0xF3C6);
    /// <summary>Material glyph U+F466.</summary>
    public IconDescriptor TableEye => Create(0xF466);
    /// <summary>Material glyph U+E1F2.</summary>
    public IconDescriptor TableLamp => Create(0xE1F2);
    /// <summary>Material glyph U+F299.</summary>
    public IconDescriptor TableLarge => Create(0xF299);
    /// <summary>Material glyph U+EAC6.</summary>
    public IconDescriptor TableRestaurant => Create(0xEAC6);
    /// <summary>Material glyph U+F101.</summary>
    public IconDescriptor TableRows => Create(0xF101);
    /// <summary>Material glyph U+F73F.</summary>
    public IconDescriptor TableRowsNarrow => Create(0xF73F);
    /// <summary>Material glyph U+EF2C.</summary>
    public IconDescriptor TableSign => Create(0xEF2C);
    /// <summary>Material glyph U+F1BE.</summary>
    public IconDescriptor TableView => Create(0xF1BE);
    /// <summary>Material glyph U+E32F.</summary>
    public IconDescriptor Tablet => Create(0xE32F);
    /// <summary>Material glyph U+E330.</summary>
    public IconDescriptor TabletAndroid => Create(0xE330);
    /// <summary>Material glyph U+F44D.</summary>
    public IconDescriptor TabletCamera => Create(0xF44D);
    /// <summary>Material glyph U+E331.</summary>
    public IconDescriptor TabletMac => Create(0xE331);
    /// <summary>Material glyph U+E9EE.</summary>
    public IconDescriptor Tabs => Create(0xE9EE);
    /// <summary>Material glyph U+F564.</summary>
    public IconDescriptor Tactic => Create(0xF564);
    /// <summary>Material glyph U+E9EF.</summary>
    public IconDescriptor Tag => Create(0xE9EF);
    /// <summary>Material glyph U+EA74.</summary>
    public IconDescriptor TakeoutDining => Create(0xEA74);
    /// <summary>Material glyph U+EF34.</summary>
    public IconDescriptor TakeoutDining2 => Create(0xEF34);
    /// <summary>Material glyph U+E82E.</summary>
    public IconDescriptor TamperDetectionOff => Create(0xE82E);
    /// <summary>Material glyph U+F8C8.</summary>
    public IconDescriptor TamperDetectionOn => Create(0xF8C8);
    /// <summary>Material glyph U+F1E9.</summary>
    public IconDescriptor Tapas => Create(0xF1E9);
    /// <summary>Material glyph U+E719.</summary>
    public IconDescriptor Target => Create(0xE719);
    /// <summary>Material glyph U+FFEB3.</summary>
    public IconDescriptor TargetCheck => Create(0xFFEB3);
    /// <summary>Material glyph U+F075.</summary>
    public IconDescriptor Task => Create(0xF075);
    /// <summary>Material glyph U+E2E6.</summary>
    public IconDescriptor TaskAlt => Create(0xE2E6);
    /// <summary>Material glyph U+EF33.</summary>
    public IconDescriptor TatamiSeat => Create(0xEF33);
    /// <summary>Material glyph U+F69F.</summary>
    public IconDescriptor Taunt => Create(0xF69F);
    /// <summary>Material glyph U+EF74.</summary>
    public IconDescriptor TaxiAlert => Create(0xEF74);
    /// <summary>Material glyph U+E013.</summary>
    public IconDescriptor TeamDashboard => Create(0xE013);
    /// <summary>Material glyph U+F8C9.</summary>
    public IconDescriptor TempPreferencesCustom => Create(0xF8C9);
    /// <summary>Material glyph U+F8CA.</summary>
    public IconDescriptor TempPreferencesEco => Create(0xF8CA);
    /// <summary>Material glyph U+EAB3.</summary>
    public IconDescriptor TempleBuddhist => Create(0xEAB3);
    /// <summary>Material glyph U+EAAF.</summary>
    public IconDescriptor TempleHindu => Create(0xEAAF);
    /// <summary>Material glyph U+F0E3.</summary>
    public IconDescriptor Tenancy => Create(0xF0E3);
    /// <summary>Material glyph U+EB8E.</summary>
    public IconDescriptor Terminal => Create(0xEB8E);
    /// <summary>Material glyph U+FFF8E.</summary>
    public IconDescriptor Terminal2 => Create(0xFFF8E);
    /// <summary>Material glyph U+FFED3.</summary>
    public IconDescriptor TerminalAdd => Create(0xFFED3);
    /// <summary>Material glyph U+E728.</summary>
    public IconDescriptor TextAd => Create(0xE728);
    /// <summary>Material glyph U+FFF92.</summary>
    public IconDescriptor TextAdOff => Create(0xFFF92);
    /// <summary>Material glyph U+F3C5.</summary>
    public IconDescriptor TextCompare => Create(0xF3C5);
    /// <summary>Material glyph U+EADD.</summary>
    public IconDescriptor TextDecrease => Create(0xEADD);
    /// <summary>Material glyph U+E262.</summary>
    public IconDescriptor TextFields => Create(0xE262);
    /// <summary>Material glyph U+E9F1.</summary>
    public IconDescriptor TextFieldsAlt => Create(0xE9F1);
    /// <summary>Material glyph U+E165.</summary>
    public IconDescriptor TextFormat => Create(0xE165);
    /// <summary>Material glyph U+EAE2.</summary>
    public IconDescriptor TextIncrease => Create(0xEAE2);
    /// <summary>Material glyph U+E93A.</summary>
    public IconDescriptor TextRotateUp => Create(0xE93A);
    /// <summary>Material glyph U+E93B.</summary>
    public IconDescriptor TextRotateVertical => Create(0xE93B);
    /// <summary>Material glyph U+E93C.</summary>
    public IconDescriptor TextRotationAngledown => Create(0xE93C);
    /// <summary>Material glyph U+E93D.</summary>
    public IconDescriptor TextRotationAngleup => Create(0xE93D);
    /// <summary>Material glyph U+E93E.</summary>
    public IconDescriptor TextRotationDown => Create(0xE93E);
    /// <summary>Material glyph U+E93F.</summary>
    public IconDescriptor TextRotationNone => Create(0xE93F);
    /// <summary>Material glyph U+F73E.</summary>
    public IconDescriptor TextSelectEnd => Create(0xF73E);
    /// <summary>Material glyph U+F73D.</summary>
    public IconDescriptor TextSelectJumpToBeginning => Create(0xF73D);
    /// <summary>Material glyph U+F73C.</summary>
    public IconDescriptor TextSelectJumpToEnd => Create(0xF73C);
    /// <summary>Material glyph U+F73B.</summary>
    public IconDescriptor TextSelectMoveBackCharacter => Create(0xF73B);
    /// <summary>Material glyph U+F73A.</summary>
    public IconDescriptor TextSelectMoveBackWord => Create(0xF73A);
    /// <summary>Material glyph U+F739.</summary>
    public IconDescriptor TextSelectMoveDown => Create(0xF739);
    /// <summary>Material glyph U+F738.</summary>
    public IconDescriptor TextSelectMoveForwardCharacter => Create(0xF738);
    /// <summary>Material glyph U+F737.</summary>
    public IconDescriptor TextSelectMoveForwardWord => Create(0xF737);
    /// <summary>Material glyph U+F736.</summary>
    public IconDescriptor TextSelectMoveUp => Create(0xF736);
    /// <summary>Material glyph U+F735.</summary>
    public IconDescriptor TextSelectStart => Create(0xF735);
    /// <summary>Material glyph U+F1C6.</summary>
    public IconDescriptor TextSnippet => Create(0xF1C6);
    /// <summary>Material glyph U+F1BC.</summary>
    public IconDescriptor TextToSpeech => Create(0xF1BC);
    /// <summary>Material glyph U+F49E.</summary>
    public IconDescriptor TextUp => Create(0xF49E);
    /// <summary>Material glyph U+E421.</summary>
    public IconDescriptor Texture => Create(0xE421);
    /// <summary>Material glyph U+F57C.</summary>
    public IconDescriptor TextureAdd => Create(0xF57C);
    /// <summary>Material glyph U+F57B.</summary>
    public IconDescriptor TextureMinus => Create(0xF57B);
    /// <summary>Material glyph U+EA66.</summary>
    public IconDescriptor TheaterComedy => Create(0xEA66);
    /// <summary>Material glyph U+E846.</summary>
    public IconDescriptor Thermometer => Create(0xE846);
    /// <summary>Material glyph U+F582.</summary>
    public IconDescriptor ThermometerAdd => Create(0xF582);
    /// <summary>Material glyph U+FFFFB.</summary>
    public IconDescriptor ThermometerAlert => Create(0xFFFFB);
    /// <summary>Material glyph U+F6D8.</summary>
    public IconDescriptor ThermometerGain => Create(0xF6D8);
    /// <summary>Material glyph U+F6D7.</summary>
    public IconDescriptor ThermometerLoss => Create(0xF6D7);
    /// <summary>Material glyph U+F581.</summary>
    public IconDescriptor ThermometerMinus => Create(0xF581);
    /// <summary>Material glyph U+F076.</summary>
    public IconDescriptor Thermostat => Create(0xF076);
    /// <summary>Material glyph U+F37A.</summary>
    public IconDescriptor ThermostatArrowDown => Create(0xF37A);
    /// <summary>Material glyph U+F379.</summary>
    public IconDescriptor ThermostatArrowUp => Create(0xF379);
    /// <summary>Material glyph U+F077.</summary>
    public IconDescriptor ThermostatAuto => Create(0xF077);
    /// <summary>Material glyph U+F178.</summary>
    public IconDescriptor ThermostatCarbon => Create(0xF178);
    /// <summary>Material glyph U+EB2A.</summary>
    public IconDescriptor ThingsToDo => Create(0xEB2A);
    /// <summary>Material glyph U+F4F9.</summary>
    public IconDescriptor ThreadUnread => Create(0xF4F9);
    /// <summary>Material glyph U+EAED.</summary>
    public IconDescriptor ThreatIntelligence => Create(0xEAED);
    /// <summary>Material glyph U+F578.</summary>
    public IconDescriptor ThumbDown => Create(0xF578);
    /// <summary>Material glyph U+F577.</summary>
    public IconDescriptor ThumbUp => Create(0xF577);
    /// <summary>Material glyph U+F734.</summary>
    public IconDescriptor ThumbnailBar => Create(0xF734);
    /// <summary>Material glyph U+EEFC.</summary>
    public IconDescriptor ThumbsUpDouble => Create(0xEEFC);
    /// <summary>Material glyph U+E8DD.</summary>
    public IconDescriptor ThumbsUpDown => Create(0xE8DD);
    /// <summary>Material glyph U+EBDB.</summary>
    public IconDescriptor Thunderstorm => Create(0xEBDB);
    /// <summary>Material glyph U+F89B.</summary>
    public IconDescriptor Tibia => Create(0xF89B);
    /// <summary>Material glyph U+F89C.</summary>
    public IconDescriptor TibiaAlt => Create(0xF89C);
    /// <summary>Material glyph U+F3C3.</summary>
    public IconDescriptor TileLarge => Create(0xF3C3);
    /// <summary>Material glyph U+F3C2.</summary>
    public IconDescriptor TileMedium => Create(0xF3C2);
    /// <summary>Material glyph U+F3C1.</summary>
    public IconDescriptor TileSmall => Create(0xF3C1);
    /// <summary>Material glyph U+FFF26.</summary>
    public IconDescriptor TiltArrowDown => Create(0xFFF26);
    /// <summary>Material glyph U+FFF25.</summary>
    public IconDescriptor TiltArrowUp => Create(0xFFF25);
    /// <summary>Material glyph U+F0E4.</summary>
    public IconDescriptor TimeAuto => Create(0xF0E4);
    /// <summary>Material glyph U+E422.</summary>
    public IconDescriptor Timelapse => Create(0xE422);
    /// <summary>Material glyph U+E922.</summary>
    public IconDescriptor Timeline => Create(0xE922);
    /// <summary>Material glyph U+E425.</summary>
    public IconDescriptor Timer => Create(0xE425);
    /// <summary>Material glyph U+F2AF.</summary>
    public IconDescriptor Timer1 => Create(0xF2AF);
    /// <summary>Material glyph U+E423.</summary>
    public IconDescriptor Timer10 => Create(0xE423);
    /// <summary>Material glyph U+EFBF.</summary>
    public IconDescriptor Timer10Alt1 => Create(0xEFBF);
    /// <summary>Material glyph U+F07A.</summary>
    public IconDescriptor Timer10Select => Create(0xF07A);
    /// <summary>Material glyph U+F2AE.</summary>
    public IconDescriptor Timer2 => Create(0xF2AE);
    /// <summary>Material glyph U+E424.</summary>
    public IconDescriptor Timer3 => Create(0xE424);
    /// <summary>Material glyph U+EFC0.</summary>
    public IconDescriptor Timer3Alt1 => Create(0xEFC0);
    /// <summary>Material glyph U+F07B.</summary>
    public IconDescriptor Timer3Select => Create(0xF07B);
    /// <summary>Material glyph U+F4B1.</summary>
    public IconDescriptor Timer5 => Create(0xF4B1);
    /// <summary>Material glyph U+F4B2.</summary>
    public IconDescriptor Timer5Shutter => Create(0xF4B2);
    /// <summary>Material glyph U+F378.</summary>
    public IconDescriptor TimerArrowDown => Create(0xF378);
    /// <summary>Material glyph U+F377.</summary>
    public IconDescriptor TimerArrowUp => Create(0xF377);
    /// <summary>Material glyph U+E426.</summary>
    public IconDescriptor TimerOff => Create(0xE426);
    /// <summary>Material glyph U+F4BB.</summary>
    public IconDescriptor TimerPause => Create(0xF4BB);
    /// <summary>Material glyph U+F4BA.</summary>
    public IconDescriptor TimerPlay => Create(0xF4BA);
    /// <summary>Material glyph U+E79A.</summary>
    public IconDescriptor TipsAndUpdates => Create(0xE79A);
    /// <summary>Material glyph U+EBC8.</summary>
    public IconDescriptor TireRepair => Create(0xEBC8);
    /// <summary>Material glyph U+E264.</summary>
    public IconDescriptor Title => Create(0xE264);
    /// <summary>Material glyph U+F489.</summary>
    public IconDescriptor Titlecase => Create(0xF489);
    /// <summary>Material glyph U+EFC1.</summary>
    public IconDescriptor Toast => Create(0xEFC1);
    /// <summary>Material glyph U+E8DE.</summary>
    public IconDescriptor Toc => Create(0xE8DE);
    /// <summary>Material glyph U+E8DF.</summary>
    public IconDescriptor Today => Create(0xE8DF);
    /// <summary>Material glyph U+E9F5.</summary>
    public IconDescriptor ToggleOff => Create(0xE9F5);
    /// <summary>Material glyph U+E9F6.</summary>
    public IconDescriptor ToggleOn => Create(0xE9F6);
    /// <summary>Material glyph U+EA25.</summary>
    public IconDescriptor Token => Create(0xEA25);
    /// <summary>Material glyph U+E8E0.</summary>
    public IconDescriptor Toll => Create(0xE8E0);
    /// <summary>Material glyph U+E427.</summary>
    public IconDescriptor Tonality => Create(0xE427);
    /// <summary>Material glyph U+F2B4.</summary>
    public IconDescriptor Tonality2 => Create(0xF2B4);
    /// <summary>Material glyph U+E9F7.</summary>
    public IconDescriptor Toolbar => Create(0xE9F7);
    /// <summary>Material glyph U+F8CB.</summary>
    public IconDescriptor ToolsFlatHead => Create(0xF8CB);
    /// <summary>Material glyph U+E2AB.</summary>
    public IconDescriptor ToolsInstallationKit => Create(0xE2AB);
    /// <summary>Material glyph U+E2CB.</summary>
    public IconDescriptor ToolsLadder => Create(0xE2CB);
    /// <summary>Material glyph U+E77B.</summary>
    public IconDescriptor ToolsLevel => Create(0xE77B);
    /// <summary>Material glyph U+F8CC.</summary>
    public IconDescriptor ToolsPhillips => Create(0xF8CC);
    /// <summary>Material glyph U+E2AA.</summary>
    public IconDescriptor ToolsPliersWireStripper => Create(0xE2AA);
    /// <summary>Material glyph U+E1E9.</summary>
    public IconDescriptor ToolsPowerDrill => Create(0xE1E9);
    /// <summary>Material glyph U+E9F8.</summary>
    public IconDescriptor Tooltip => Create(0xE9F8);
    /// <summary>Material glyph U+F3ED.</summary>
    public IconDescriptor Tooltip2 => Create(0xF3ED);
    /// <summary>Material glyph U+F733.</summary>
    public IconDescriptor TopPanelClose => Create(0xF733);
    /// <summary>Material glyph U+F732.</summary>
    public IconDescriptor TopPanelOpen => Create(0xF732);
    /// <summary>Material glyph U+E199.</summary>
    public IconDescriptor Tornado => Create(0xE199);
    /// <summary>Material glyph U+F877.</summary>
    public IconDescriptor TotalDissolvedSolids => Create(0xF877);
    /// <summary>Material glyph U+E913.</summary>
    public IconDescriptor TouchApp => Create(0xE913);
    /// <summary>Material glyph U+F38B.</summary>
    public IconDescriptor TouchDouble => Create(0xF38B);
    /// <summary>Material glyph U+FFF35.</summary>
    public IconDescriptor TouchDouble2 => Create(0xFFF35);
    /// <summary>Material glyph U+F38A.</summary>
    public IconDescriptor TouchLong => Create(0xF38A);
    /// <summary>Material glyph U+F389.</summary>
    public IconDescriptor TouchTriple => Create(0xF389);
    /// <summary>Material glyph U+F687.</summary>
    public IconDescriptor TouchpadMouse => Create(0xF687);
    /// <summary>Material glyph U+F4E6.</summary>
    public IconDescriptor TouchpadMouseOff => Create(0xF4E6);
    /// <summary>Material glyph U+EF75.</summary>
    public IconDescriptor Tour => Create(0xEF75);
    /// <summary>Material glyph U+E332.</summary>
    public IconDescriptor Toys => Create(0xE332);
    /// <summary>Material glyph U+EFC2.</summary>
    public IconDescriptor ToysAndGames => Create(0xEFC2);
    /// <summary>Material glyph U+F887.</summary>
    public IconDescriptor ToysFan => Create(0xF887);
    /// <summary>Material glyph U+E8E1.</summary>
    public IconDescriptor TrackChanges => Create(0xE8E1);
    /// <summary>Material glyph U+F4C7.</summary>
    public IconDescriptor TrackpadInput => Create(0xF4C7);
    /// <summary>Material glyph U+F409.</summary>
    public IconDescriptor TrackpadInput2 => Create(0xF409);
    /// <summary>Material glyph U+F408.</summary>
    public IconDescriptor TrackpadInput3 => Create(0xF408);
    /// <summary>Material glyph U+E565.</summary>
    public IconDescriptor Traffic => Create(0xE565);
    /// <summary>Material glyph U+F46F.</summary>
    public IconDescriptor TrafficJam => Create(0xF46F);
    /// <summary>Material glyph U+EB5E.</summary>
    public IconDescriptor TrailLength => Create(0xEB5E);
    /// <summary>Material glyph U+EB63.</summary>
    public IconDescriptor TrailLengthMedium => Create(0xEB63);
    /// <summary>Material glyph U+EB6D.</summary>
    public IconDescriptor TrailLengthShort => Create(0xEB6D);
    /// <summary>Material glyph U+E570.</summary>
    public IconDescriptor Train => Create(0xE570);
    /// <summary>Material glyph U+E571.</summary>
    public IconDescriptor Tram => Create(0xE571);
    /// <summary>Material glyph U+F8EC.</summary>
    public IconDescriptor Transcribe => Create(0xF8EC);
    /// <summary>Material glyph U+E572.</summary>
    public IconDescriptor TransferWithinAStation => Create(0xE572);
    /// <summary>Material glyph U+E428.</summary>
    public IconDescriptor Transform => Create(0xE428);
    /// <summary>Material glyph U+E58D.</summary>
    public IconDescriptor Transgender => Create(0xE58D);
    /// <summary>Material glyph U+E579.</summary>
    public IconDescriptor TransitEnterexit => Create(0xE579);
    /// <summary>Material glyph U+F3F1.</summary>
    public IconDescriptor TransitTicket => Create(0xF3F1);
    /// <summary>Material glyph U+F50E.</summary>
    public IconDescriptor TransitionChop => Create(0xF50E);
    /// <summary>Material glyph U+F50D.</summary>
    public IconDescriptor TransitionDissolve => Create(0xF50D);
    /// <summary>Material glyph U+F50C.</summary>
    public IconDescriptor TransitionFade => Create(0xF50C);
    /// <summary>Material glyph U+F50B.</summary>
    public IconDescriptor TransitionPush => Create(0xF50B);
    /// <summary>Material glyph U+F50A.</summary>
    public IconDescriptor TransitionSlide => Create(0xF50A);
    /// <summary>Material glyph U+E8E2.</summary>
    public IconDescriptor Translate => Create(0xE8E2);
    /// <summary>Material glyph U+F263.</summary>
    public IconDescriptor TranslateIndic => Create(0xF263);
    /// <summary>Material glyph U+E21D.</summary>
    public IconDescriptor Transportation => Create(0xE21D);
    /// <summary>Material glyph U+E2DB.</summary>
    public IconDescriptor TravelExplore => Create(0xE2DB);
    /// <summary>Material glyph U+EFC3.</summary>
    public IconDescriptor TravelLuggageAndBags => Create(0xEFC3);
    /// <summary>Material glyph U+E8E3.</summary>
    public IconDescriptor TrendingDown => Create(0xE8E3);
    /// <summary>Material glyph U+E8E4.</summary>
    public IconDescriptor TrendingFlat => Create(0xE8E4);
    /// <summary>Material glyph U+E8E5.</summary>
    public IconDescriptor TrendingUp => Create(0xE8E5);
    /// <summary>Material glyph U+EEC6.</summary>
    public IconDescriptor TriangleCircle => Create(0xEEC6);
    /// <summary>Material glyph U+E6FB.</summary>
    public IconDescriptor Trip => Create(0xE6FB);
    /// <summary>Material glyph U+E57B.</summary>
    public IconDescriptor TripOrigin => Create(0xE57B);
    /// <summary>Material glyph U+F86B.</summary>
    public IconDescriptor Trolley => Create(0xF86B);
    /// <summary>Material glyph U+F46E.</summary>
    public IconDescriptor TrolleyCableCar => Create(0xF46E);
    /// <summary>Material glyph U+E1D2.</summary>
    public IconDescriptor Troubleshoot => Create(0xE1D2);
    /// <summary>Material glyph U+EBD8.</summary>
    public IconDescriptor Tsunami => Create(0xEBD8);
    /// <summary>Material glyph U+E6D6.</summary>
    public IconDescriptor Tsv => Create(0xE6D6);
    /// <summary>Material glyph U+F1AA.</summary>
    public IconDescriptor Tty => Create(0xF1AA);
    /// <summary>Material glyph U+E429.</summary>
    public IconDescriptor Tune => Create(0xE429);
    /// <summary>Material glyph U+EBA6.</summary>
    public IconDescriptor TurnLeft => Create(0xEBA6);
    /// <summary>Material glyph U+EBAB.</summary>
    public IconDescriptor TurnRight => Create(0xEBAB);
    /// <summary>Material glyph U+EBA7.</summary>
    public IconDescriptor TurnSharpLeft => Create(0xEBA7);
    /// <summary>Material glyph U+EBAA.</summary>
    public IconDescriptor TurnSharpRight => Create(0xEBAA);
    /// <summary>Material glyph U+EBA4.</summary>
    public IconDescriptor TurnSlightLeft => Create(0xEBA4);
    /// <summary>Material glyph U+EB9A.</summary>
    public IconDescriptor TurnSlightRight => Create(0xEB9A);
    /// <summary>Material glyph U+F3EC.</summary>
    public IconDescriptor TvDisplays => Create(0xF3EC);
    /// <summary>Material glyph U+E830.</summary>
    public IconDescriptor TvGen => Create(0xE830);
    /// <summary>Material glyph U+E1DC.</summary>
    public IconDescriptor TvGuide => Create(0xE1DC);
    /// <summary>Material glyph U+F3EB.</summary>
    public IconDescriptor TvNext => Create(0xF3EB);
    /// <summary>Material glyph U+E647.</summary>
    public IconDescriptor TvOff => Create(0xE647);
    /// <summary>Material glyph U+E1DD.</summary>
    public IconDescriptor TvOptionsEditChannels => Create(0xE1DD);
    /// <summary>Material glyph U+E1DE.</summary>
    public IconDescriptor TvOptionsInputSettings => Create(0xE1DE);
    /// <summary>Material glyph U+F5D9.</summary>
    public IconDescriptor TvRemote => Create(0xF5D9);
    /// <summary>Material glyph U+E71B.</summary>
    public IconDescriptor TvSignin => Create(0xE71B);
    /// <summary>Material glyph U+E785.</summary>
    public IconDescriptor TvWithAssistant => Create(0xE785);
    /// <summary>Material glyph U+F51F.</summary>
    public IconDescriptor TwoPager => Create(0xF51F);
    /// <summary>Material glyph U+F3C4.</summary>
    public IconDescriptor TwoPagerStore => Create(0xF3C4);
    /// <summary>Material glyph U+E9F9.</summary>
    public IconDescriptor TwoWheeler => Create(0xE9F9);
    /// <summary>Material glyph U+F8F0.</summary>
    public IconDescriptor TypeSpecimen => Create(0xF8F0);
    /// <summary>Material glyph U+EBA1.</summary>
    public IconDescriptor UTurnLeft => Create(0xEBA1);
    /// <summary>Material glyph U+EBA2.</summary>
    public IconDescriptor UTurnRight => Create(0xEBA2);
    /// <summary>Material glyph U+EF32.</summary>
    public IconDescriptor Udon => Create(0xEF32);
    /// <summary>Material glyph U+F89D.</summary>
    public IconDescriptor UlnaRadius => Create(0xF89D);
    /// <summary>Material glyph U+F89E.</summary>
    public IconDescriptor UlnaRadiusAlt => Create(0xF89E);
    /// <summary>Material glyph U+F1AD.</summary>
    public IconDescriptor Umbrella => Create(0xF1AD);
    /// <summary>Material glyph U+E169.</summary>
    public IconDescriptor Unarchive => Create(0xE169);
    /// <summary>Material glyph U+EEB1.</summary>
    public IconDescriptor Undereye => Create(0xEEB1);
    /// <summary>Material glyph U+E166.</summary>
    public IconDescriptor Undo => Create(0xE166);
    /// <summary>Material glyph U+E5D6.</summary>
    public IconDescriptor UnfoldLess => Create(0xE5D6);
    /// <summary>Material glyph U+F8CF.</summary>
    public IconDescriptor UnfoldLessDouble => Create(0xF8CF);
    /// <summary>Material glyph U+E5D7.</summary>
    public IconDescriptor UnfoldMore => Create(0xE5D7);
    /// <summary>Material glyph U+F8D0.</summary>
    public IconDescriptor UnfoldMoreDouble => Create(0xF8D0);
    /// <summary>Material glyph U+F731.</summary>
    public IconDescriptor Ungroup => Create(0xF731);
    /// <summary>Material glyph U+E9FA.</summary>
    public IconDescriptor UniversalCurrency => Create(0xE9FA);
    /// <summary>Material glyph U+E734.</summary>
    public IconDescriptor UniversalCurrencyAlt => Create(0xE734);
    /// <summary>Material glyph U+E9FB.</summary>
    public IconDescriptor UniversalLocal => Create(0xE9FB);
    /// <summary>Material glyph U+E6A5.</summary>
    public IconDescriptor Unknown5 => Create(0xE6A5);
    /// <summary>Material glyph U+F804.</summary>
    public IconDescriptor UnknownDocument => Create(0xF804);
    /// <summary>Material glyph U+EABD.</summary>
    public IconDescriptor UnknownMed => Create(0xEABD);
    /// <summary>Material glyph U+EB05.</summary>
    public IconDescriptor Unlicense => Create(0xEB05);
    /// <summary>Material glyph U+F46D.</summary>
    public IconDescriptor UnpavedRoad => Create(0xF46D);
    /// <summary>Material glyph U+F236.</summary>
    public IconDescriptor Unpublished => Create(0xF236);
    /// <summary>Material glyph U+E0EB.</summary>
    public IconDescriptor Unsubscribe => Create(0xE0EB);
    /// <summary>Material glyph U+F07E.</summary>
    public IconDescriptor Upcoming => Create(0xF07E);
    /// <summary>Material glyph U+E923.</summary>
    public IconDescriptor Update => Create(0xE923);
    /// <summary>Material glyph U+E075.</summary>
    public IconDescriptor UpdateDisabled => Create(0xE075);
    /// <summary>Material glyph U+F0FB.</summary>
    public IconDescriptor Upgrade => Create(0xF0FB);
    /// <summary>Material glyph U+F3CF.</summary>
    public IconDescriptor UpiPay => Create(0xF3CF);
    /// <summary>Material glyph U+F521.</summary>
    public IconDescriptor Upload2 => Create(0xF521);
    /// <summary>Material glyph U+E9FC.</summary>
    public IconDescriptor UploadFile => Create(0xE9FC);
    /// <summary>Material glyph U+F488.</summary>
    public IconDescriptor Uppercase => Create(0xF488);
    /// <summary>Material glyph U+E137.</summary>
    public IconDescriptor Urology => Create(0xE137);
    /// <summary>Material glyph U+E1E0.</summary>
    public IconDescriptor Usb => Create(0xE1E0);
    /// <summary>Material glyph U+E4FA.</summary>
    public IconDescriptor UsbOff => Create(0xE4FA);
    /// <summary>Material glyph U+E708.</summary>
    public IconDescriptor UserAttributes => Create(0xE708);
    /// <summary>Material glyph U+E138.</summary>
    public IconDescriptor Vaccines => Create(0xE138);
    /// <summary>Material glyph U+EFC5.</summary>
    public IconDescriptor Vacuum => Create(0xEFC5);
    /// <summary>Material glyph U+FFF6D.</summary>
    public IconDescriptor Vacuum2 => Create(0xFFF6D);
    /// <summary>Material glyph U+FFF6E.</summary>
    public IconDescriptor Vacuum2On => Create(0xFFF6E);
    /// <summary>Material glyph U+E224.</summary>
    public IconDescriptor Valve => Create(0xE224);
    /// <summary>Material glyph U+EBC6.</summary>
    public IconDescriptor VapeFree => Create(0xEBC6);
    /// <summary>Material glyph U+EBCF.</summary>
    public IconDescriptor VapingRooms => Create(0xEBCF);
    /// <summary>Material glyph U+F51E.</summary>
    public IconDescriptor VariableAdd => Create(0xF51E);
    /// <summary>Material glyph U+F51D.</summary>
    public IconDescriptor VariableInsert => Create(0xF51D);
    /// <summary>Material glyph U+F51C.</summary>
    public IconDescriptor VariableRemove => Create(0xF51C);
    /// <summary>Material glyph U+F851.</summary>
    public IconDescriptor Variables => Create(0xF851);
    /// <summary>Material glyph U+E139.</summary>
    public IconDescriptor Ventilator => Create(0xE139);
    /// <summary>Material glyph U+F30E.</summary>
    public IconDescriptor VerifiedOff => Create(0xF30E);
    /// <summary>Material glyph U+E258.</summary>
    public IconDescriptor VerticalAlignBottom => Create(0xE258);
    /// <summary>Material glyph U+E259.</summary>
    public IconDescriptor VerticalAlignCenter => Create(0xE259);
    /// <summary>Material glyph U+E25A.</summary>
    public IconDescriptor VerticalAlignTop => Create(0xE25A);
    /// <summary>Material glyph U+E076.</summary>
    public IconDescriptor VerticalDistribute => Create(0xE076);
    /// <summary>Material glyph U+EC0E.</summary>
    public IconDescriptor VerticalShades => Create(0xEC0E);
    /// <summary>Material glyph U+EC0D.</summary>
    public IconDescriptor VerticalShadesClosed => Create(0xEC0D);
    /// <summary>Material glyph U+E949.</summary>
    public IconDescriptor VerticalSplit => Create(0xE949);
    /// <summary>Material glyph U+E070.</summary>
    public IconDescriptor VideoCall => Create(0xE070);
    /// <summary>Material glyph U+F07F.</summary>
    public IconDescriptor VideoCameraBack => Create(0xF07F);
    /// <summary>Material glyph U+F40C.</summary>
    public IconDescriptor VideoCameraBackAdd => Create(0xF40C);
    /// <summary>Material glyph U+F080.</summary>
    public IconDescriptor VideoCameraFront => Create(0xF080);
    /// <summary>Material glyph U+F83B.</summary>
    public IconDescriptor VideoCameraFrontOff => Create(0xF83B);
    /// <summary>Material glyph U+F8A0.</summary>
    public IconDescriptor VideoChat => Create(0xF8A0);
    /// <summary>Material glyph U+EB87.</summary>
    public IconDescriptor VideoFile => Create(0xEB87);
    /// <summary>Material glyph U+FFF0D.</summary>
    public IconDescriptor VideoFrameCopy => Create(0xFFF0D);
    /// <summary>Material glyph U+FFF0C.</summary>
    public IconDescriptor VideoFrameSave => Create(0xFFF0C);
    /// <summary>Material glyph U+E071.</summary>
    public IconDescriptor VideoLabel => Create(0xE071);
    /// <summary>Material glyph U+E04A.</summary>
    public IconDescriptor VideoLibrary => Create(0xE04A);
    /// <summary>Material glyph U+EFC6.</summary>
    public IconDescriptor VideoSearch => Create(0xEFC6);
    /// <summary>Material glyph U+EA75.</summary>
    public IconDescriptor VideoSettings => Create(0xEA75);
    /// <summary>Material glyph U+F081.</summary>
    public IconDescriptor VideoStable => Create(0xF081);
    /// <summary>Material glyph U+FFFD3.</summary>
    public IconDescriptor VideoTemplate => Create(0xFFFD3);
    /// <summary>Material glyph U+E04B.</summary>
    public IconDescriptor Videocam => Create(0xE04B);
    /// <summary>Material glyph U+F390.</summary>
    public IconDescriptor VideocamAlert => Create(0xF390);
    /// <summary>Material glyph U+E04C.</summary>
    public IconDescriptor VideocamOff => Create(0xE04C);
    /// <summary>Material glyph U+E338.</summary>
    public IconDescriptor VideogameAsset => Create(0xE338);
    /// <summary>Material glyph U+E500.</summary>
    public IconDescriptor VideogameAssetOff => Create(0xE500);
    /// <summary>Material glyph U+E8E9.</summary>
    public IconDescriptor ViewAgenda => Create(0xE8E9);
    /// <summary>Material glyph U+F376.</summary>
    public IconDescriptor ViewApps => Create(0xF376);
    /// <summary>Material glyph U+E8EA.</summary>
    public IconDescriptor ViewArray => Create(0xE8EA);
    /// <summary>Material glyph U+E8EB.</summary>
    public IconDescriptor ViewCarousel => Create(0xE8EB);
    /// <summary>Material glyph U+E8EC.</summary>
    public IconDescriptor ViewColumn => Create(0xE8EC);
    /// <summary>Material glyph U+F847.</summary>
    public IconDescriptor ViewColumn2 => Create(0xF847);
    /// <summary>Material glyph U+E42A.</summary>
    public IconDescriptor ViewComfy => Create(0xE42A);
    /// <summary>Material glyph U+EB73.</summary>
    public IconDescriptor ViewComfyAlt => Create(0xEB73);
    /// <summary>Material glyph U+E42B.</summary>
    public IconDescriptor ViewCompact => Create(0xE42B);
    /// <summary>Material glyph U+EB74.</summary>
    public IconDescriptor ViewCompactAlt => Create(0xEB74);
    /// <summary>Material glyph U+EB75.</summary>
    public IconDescriptor ViewCozy => Create(0xEB75);
    /// <summary>Material glyph U+E8ED.</summary>
    public IconDescriptor ViewDay => Create(0xE8ED);
    /// <summary>Material glyph U+E8EE.</summary>
    public IconDescriptor ViewHeadline => Create(0xE8EE);
    /// <summary>Material glyph U+EFC9.</summary>
    public IconDescriptor ViewInAr => Create(0xEFC9);
    /// <summary>Material glyph U+F61B.</summary>
    public IconDescriptor ViewInArOff => Create(0xF61B);
    /// <summary>Material glyph U+EB7F.</summary>
    public IconDescriptor ViewKanban => Create(0xEB7F);
    /// <summary>Material glyph U+E8EF.</summary>
    public IconDescriptor ViewList => Create(0xE8EF);
    /// <summary>Material glyph U+E8F0.</summary>
    public IconDescriptor ViewModule => Create(0xE8F0);
    /// <summary>Material glyph U+F432.</summary>
    public IconDescriptor ViewObjectTrack => Create(0xF432);
    /// <summary>Material glyph U+E8F1.</summary>
    public IconDescriptor ViewQuilt => Create(0xE8F1);
    /// <summary>Material glyph U+F4C2.</summary>
    public IconDescriptor ViewRealSize => Create(0xF4C2);
    /// <summary>Material glyph U+F114.</summary>
    public IconDescriptor ViewSidebar => Create(0xF114);
    /// <summary>Material glyph U+E8F2.</summary>
    public IconDescriptor ViewStream => Create(0xE8F2);
    /// <summary>Material glyph U+EB85.</summary>
    public IconDescriptor ViewTimeline => Create(0xEB85);
    /// <summary>Material glyph U+E8F3.</summary>
    public IconDescriptor ViewWeek => Create(0xE8F3);
    /// <summary>Material glyph U+E435.</summary>
    public IconDescriptor Vignette => Create(0xE435);
    /// <summary>Material glyph U+F2B3.</summary>
    public IconDescriptor Vignette2 => Create(0xF2B3);
    /// <summary>Material glyph U+E586.</summary>
    public IconDescriptor Villa => Create(0xE586);
    /// <summary>Material glyph U+F653.</summary>
    public IconDescriptor VisibilityLock => Create(0xF653);
    /// <summary>Material glyph U+E8F5.</summary>
    public IconDescriptor VisibilityOff => Create(0xE8F5);
    /// <summary>Material glyph U+E650.</summary>
    public IconDescriptor VitalSigns => Create(0xE650);
    /// <summary>Material glyph U+E13B.</summary>
    public IconDescriptor Vitals => Create(0xE13B);
    /// <summary>Material glyph U+F4AA.</summary>
    public IconDescriptor Vo2Max => Create(0xF4AA);
    /// <summary>Material glyph U+E62E.</summary>
    public IconDescriptor VoiceChat => Create(0xE62E);
    /// <summary>Material glyph U+EEBE.</summary>
    public IconDescriptor VoiceChatOff => Create(0xEEBE);
    /// <summary>Material glyph U+E94A.</summary>
    public IconDescriptor VoiceOverOff => Create(0xE94A);
    /// <summary>Material glyph U+F58A.</summary>
    public IconDescriptor VoiceSelection => Create(0xF58A);
    /// <summary>Material glyph U+F42C.</summary>
    public IconDescriptor VoiceSelectionOff => Create(0xF42C);
    /// <summary>Material glyph U+E0D9.</summary>
    public IconDescriptor Voicemail => Create(0xE0D9);
    /// <summary>Material glyph U+F352.</summary>
    public IconDescriptor Voicemail2 => Create(0xF352);
    /// <summary>Material glyph U+EBDA.</summary>
    public IconDescriptor Volcano => Create(0xEBDA);
    /// <summary>Material glyph U+E04D.</summary>
    public IconDescriptor VolumeDown => Create(0xE04D);
    /// <summary>Material glyph U+E79C.</summary>
    public IconDescriptor VolumeDownAlt => Create(0xE79C);
    /// <summary>Material glyph U+E04E.</summary>
    public IconDescriptor VolumeMute => Create(0xE04E);
    /// <summary>Material glyph U+E04F.</summary>
    public IconDescriptor VolumeOff => Create(0xE04F);
    /// <summary>Material glyph U+E050.</summary>
    public IconDescriptor VolumeUp => Create(0xE050);
    /// <summary>Material glyph U+EA70.</summary>
    public IconDescriptor VolunteerActivism => Create(0xEA70);
    /// <summary>Material glyph U+F852.</summary>
    public IconDescriptor VotingChip => Create(0xF852);
    /// <summary>Material glyph U+E0DA.</summary>
    public IconDescriptor VpnKey => Create(0xE0DA);
    /// <summary>Material glyph U+F6CC.</summary>
    public IconDescriptor VpnKeyAlert => Create(0xF6CC);
    /// <summary>Material glyph U+EB7A.</summary>
    public IconDescriptor VpnKeyOff => Create(0xEB7A);
    /// <summary>Material glyph U+E62F.</summary>
    public IconDescriptor VpnLock => Create(0xE62F);
    /// <summary>Material glyph U+F350.</summary>
    public IconDescriptor VpnLock2 => Create(0xF350);
    /// <summary>Material glyph U+EFCA.</summary>
    public IconDescriptor Vr180Create2D => Create(0xEFCA);
    /// <summary>Material glyph U+F571.</summary>
    public IconDescriptor Vr180Create2DOff => Create(0xF571);
    /// <summary>Material glyph U+F082.</summary>
    public IconDescriptor Vrpano => Create(0xF082);
    /// <summary>Material glyph U+FFF01.</summary>
    public IconDescriptor WalkBike => Create(0xFFF01);
    /// <summary>Material glyph U+EFCB.</summary>
    public IconDescriptor WallArt => Create(0xEFCB);
    /// <summary>Material glyph U+E2B4.</summary>
    public IconDescriptor WallLamp => Create(0xE2B4);
    /// <summary>Material glyph U+F8FF.</summary>
    public IconDescriptor Wallet => Create(0xF8FF);
    /// <summary>Material glyph U+E1BC.</summary>
    public IconDescriptor Wallpaper => Create(0xE1BC);
    /// <summary>Material glyph U+F672.</summary>
    public IconDescriptor WallpaperSlideshow => Create(0xF672);
    /// <summary>Material glyph U+F31F.</summary>
    public IconDescriptor WandShine => Create(0xF31F);
    /// <summary>Material glyph U+F31E.</summary>
    public IconDescriptor WandStars => Create(0xF31E);
    /// <summary>Material glyph U+E13C.</summary>
    public IconDescriptor Ward => Create(0xE13C);
    /// <summary>Material glyph U+EBB8.</summary>
    public IconDescriptor Warehouse => Create(0xEBB8);
    /// <summary>Material glyph U+F7AD.</summary>
    public IconDescriptor WarningOff => Create(0xF7AD);
    /// <summary>Material glyph U+F1B1.</summary>
    public IconDescriptor Wash => Create(0xF1B1);
    /// <summary>Material glyph U+F280.</summary>
    public IconDescriptor Washoku => Create(0xF280);
    /// <summary>Material glyph U+E334.</summary>
    public IconDescriptor Watch => Create(0xE334);
    /// <summary>Material glyph U+FFFD1.</summary>
    public IconDescriptor WatchAlert => Create(0xFFFD1);
    /// <summary>Material glyph U+F2CA.</summary>
    public IconDescriptor WatchArrow => Create(0xF2CA);
    /// <summary>Material glyph U+FFFCF.</summary>
    public IconDescriptor WatchArrowDown => Create(0xFFFCF);
    /// <summary>Material glyph U+FFF20.</summary>
    public IconDescriptor WatchButton => Create(0xFFF20);
    /// <summary>Material glyph U+F6AA.</summary>
    public IconDescriptor WatchButtonPress => Create(0xF6AA);
    /// <summary>Material glyph U+F468.</summary>
    public IconDescriptor WatchCheck => Create(0xF468);
    /// <summary>Material glyph U+EEE9.</summary>
    public IconDescriptor WatchLock => Create(0xEEE9);
    /// <summary>Material glyph U+EAE3.</summary>
    public IconDescriptor WatchOff => Create(0xEAE3);
    /// <summary>Material glyph U+F6AE.</summary>
    public IconDescriptor WatchScreentime => Create(0xF6AE);
    /// <summary>Material glyph U+F467.</summary>
    public IconDescriptor WatchVibration => Create(0xF467);
    /// <summary>Material glyph U+F6A9.</summary>
    public IconDescriptor WatchWake => Create(0xF6A9);
    /// <summary>Material glyph U+F084.</summary>
    public IconDescriptor Water => Create(0xF084);
    /// <summary>Material glyph U+F69D.</summary>
    public IconDescriptor WaterBottle => Create(0xF69D);
    /// <summary>Material glyph U+F69E.</summary>
    public IconDescriptor WaterBottleLarge => Create(0xF69E);
    /// <summary>Material glyph U+F203.</summary>
    public IconDescriptor WaterDamage => Create(0xF203);
    /// <summary>Material glyph U+F870.</summary>
    public IconDescriptor WaterDo => Create(0xF870);
    /// <summary>Material glyph U+E798.</summary>
    public IconDescriptor WaterDrop => Create(0xE798);
    /// <summary>Material glyph U+FFFA5.</summary>
    public IconDescriptor WaterDrops => Create(0xFFFA5);
    /// <summary>Material glyph U+F875.</summary>
    public IconDescriptor WaterEc => Create(0xF875);
    /// <summary>Material glyph U+F6D6.</summary>
    public IconDescriptor WaterFull => Create(0xF6D6);
    /// <summary>Material glyph U+E284.</summary>
    public IconDescriptor WaterHeater => Create(0xE284);
    /// <summary>Material glyph U+F6AD.</summary>
    public IconDescriptor WaterLock => Create(0xF6AD);
    /// <summary>Material glyph U+F6D5.</summary>
    public IconDescriptor WaterLoss => Create(0xF6D5);
    /// <summary>Material glyph U+F874.</summary>
    public IconDescriptor WaterLux => Create(0xF874);
    /// <summary>Material glyph U+F6D4.</summary>
    public IconDescriptor WaterMedium => Create(0xF6D4);
    /// <summary>Material glyph U+F878.</summary>
    public IconDescriptor WaterOrp => Create(0xF878);
    /// <summary>Material glyph U+F87A.</summary>
    public IconDescriptor WaterPh => Create(0xF87A);
    /// <summary>Material glyph U+F5D8.</summary>
    public IconDescriptor WaterPump => Create(0xF5D8);
    /// <summary>Material glyph U+F87B.</summary>
    public IconDescriptor WaterVoc => Create(0xF87B);
    /// <summary>Material glyph U+EA00.</summary>
    public IconDescriptor WaterfallChart => Create(0xEA00);
    /// <summary>Material glyph U+E176.</summary>
    public IconDescriptor Waves => Create(0xE176);
    /// <summary>Material glyph U+E766.</summary>
    public IconDescriptor WavingHand => Create(0xE766);
    /// <summary>Material glyph U+E42C.</summary>
    public IconDescriptor WbAuto => Create(0xE42C);
    /// <summary>Material glyph U+E42E.</summary>
    public IconDescriptor WbIncandescent => Create(0xE42E);
    /// <summary>Material glyph U+EA01.</summary>
    public IconDescriptor WbShade => Create(0xEA01);
    /// <summary>Material glyph U+E430.</summary>
    public IconDescriptor WbSunny => Create(0xE430);
    /// <summary>Material glyph U+E1C6.</summary>
    public IconDescriptor WbTwilight => Create(0xE1C6);
    /// <summary>Material glyph U+FFF1F.</summary>
    public IconDescriptor WbTwilight2 => Create(0xFFF1F);
    /// <summary>Material glyph U+E63D.</summary>
    public IconDescriptor Wc => Create(0xE63D);
    /// <summary>Material glyph U+F67F.</summary>
    public IconDescriptor WeatherHail => Create(0xF67F);
    /// <summary>Material glyph U+F60B.</summary>
    public IconDescriptor WeatherMix => Create(0xF60B);
    /// <summary>Material glyph U+E2CD.</summary>
    public IconDescriptor WeatherSnowy => Create(0xE2CD);
    /// <summary>Material glyph U+E66A.</summary>
    public IconDescriptor Web => Create(0xE66A);
    /// <summary>Material glyph U+E069.</summary>
    public IconDescriptor WebAsset => Create(0xE069);
    /// <summary>Material glyph U+E595.</summary>
    public IconDescriptor WebStories => Create(0xE595);
    /// <summary>Material glyph U+EA03.</summary>
    public IconDescriptor WebTraffic => Create(0xEA03);
    /// <summary>Material glyph U+EB92.</summary>
    public IconDescriptor Webhook => Create(0xEB92);
    /// <summary>Material glyph U+E16B.</summary>
    public IconDescriptor Weekend => Create(0xE16B);
    /// <summary>Material glyph U+E13D.</summary>
    public IconDescriptor Weight => Create(0xE13D);
    /// <summary>Material glyph U+F1E6.</summary>
    public IconDescriptor West => Create(0xF1E6);
    /// <summary>Material glyph U+E80E.</summary>
    public IconDescriptor Whatshot => Create(0xE80E);
    /// <summary>Material glyph U+FFFA4.</summary>
    public IconDescriptor Wheat => Create(0xFFFA4);
    /// <summary>Material glyph U+F1AB.</summary>
    public IconDescriptor WheelchairPickup => Create(0xF1AB);
    /// <summary>Material glyph U+E177.</summary>
    public IconDescriptor WhereToVote => Create(0xE177);
    /// <summary>Material glyph U+F3BA.</summary>
    public IconDescriptor WidgetMedium => Create(0xF3BA);
    /// <summary>Material glyph U+EEB7.</summary>
    public IconDescriptor WidgetMenu => Create(0xEEB7);
    /// <summary>Material glyph U+F3B9.</summary>
    public IconDescriptor WidgetSmall => Create(0xF3B9);
    /// <summary>Material glyph U+F3B8.</summary>
    public IconDescriptor WidgetWidth => Create(0xF3B8);
    /// <summary>Material glyph U+E1BD.</summary>
    public IconDescriptor Widgets => Create(0xE1BD);
    /// <summary>Material glyph U+F730.</summary>
    public IconDescriptor Width => Create(0xF730);
    /// <summary>Material glyph U+F8F5.</summary>
    public IconDescriptor WidthFull => Create(0xF8F5);
    /// <summary>Material glyph U+F8F6.</summary>
    public IconDescriptor WidthNormal => Create(0xF8F6);
    /// <summary>Material glyph U+F8F7.</summary>
    public IconDescriptor WidthWide => Create(0xF8F7);
    /// <summary>Material glyph U+E63E.</summary>
    public IconDescriptor Wifi => Create(0xE63E);
    /// <summary>Material glyph U+E4CA.</summary>
    public IconDescriptor Wifi1Bar => Create(0xE4CA);
    /// <summary>Material glyph U+E4D9.</summary>
    public IconDescriptor Wifi2Bar => Create(0xE4D9);
    /// <summary>Material glyph U+F7A8.</summary>
    public IconDescriptor WifiAdd => Create(0xF7A8);
    /// <summary>Material glyph U+EF77.</summary>
    public IconDescriptor WifiCalling => Create(0xEF77);
    /// <summary>Material glyph U+F0E7.</summary>
    public IconDescriptor WifiCalling1 => Create(0xF0E7);
    /// <summary>Material glyph U+F0F6.</summary>
    public IconDescriptor WifiCalling2 => Create(0xF0F6);
    /// <summary>Material glyph U+F44C.</summary>
    public IconDescriptor WifiCallingBar1 => Create(0xF44C);
    /// <summary>Material glyph U+F44B.</summary>
    public IconDescriptor WifiCallingBar2 => Create(0xF44B);
    /// <summary>Material glyph U+F44A.</summary>
    public IconDescriptor WifiCallingBar3 => Create(0xF44A);
    /// <summary>Material glyph U+EB6A.</summary>
    public IconDescriptor WifiChannel => Create(0xEB6A);
    /// <summary>Material glyph U+FFF34.</summary>
    public IconDescriptor WifiDevice => Create(0xFFF34);
    /// <summary>Material glyph U+EB31.</summary>
    public IconDescriptor WifiFind => Create(0xEB31);
    /// <summary>Material glyph U+F671.</summary>
    public IconDescriptor WifiHome => Create(0xF671);
    /// <summary>Material glyph U+F670.</summary>
    public IconDescriptor WifiNotification => Create(0xF670);
    /// <summary>Material glyph U+E648.</summary>
    public IconDescriptor WifiOff => Create(0xE648);
    /// <summary>Material glyph U+EB6B.</summary>
    public IconDescriptor WifiPassword => Create(0xEB6B);
    /// <summary>Material glyph U+F0FC.</summary>
    public IconDescriptor WifiProtectedSetup => Create(0xF0FC);
    /// <summary>Material glyph U+F7A7.</summary>
    public IconDescriptor WifiProxy => Create(0xF7A7);
    /// <summary>Material glyph U+E1E2.</summary>
    public IconDescriptor WifiTethering => Create(0xE1E2);
    /// <summary>Material glyph U+EAD9.</summary>
    public IconDescriptor WifiTetheringError => Create(0xEAD9);
    /// <summary>Material glyph U+EC0C.</summary>
    public IconDescriptor WindPower => Create(0xEC0C);
    /// <summary>Material glyph U+F088.</summary>
    public IconDescriptor Window => Create(0xF088);
    /// <summary>Material glyph U+E77E.</summary>
    public IconDescriptor WindowClosed => Create(0xE77E);
    /// <summary>Material glyph U+E78C.</summary>
    public IconDescriptor WindowOpen => Create(0xE78C);
    /// <summary>Material glyph U+E2BB.</summary>
    public IconDescriptor WindowSensor => Create(0xE2BB);
    /// <summary>Material glyph U+F248.</summary>
    public IconDescriptor WindshieldDefrostAuto => Create(0xF248);
    /// <summary>Material glyph U+F32A.</summary>
    public IconDescriptor WindshieldDefrostFront => Create(0xF32A);
    /// <summary>Material glyph U+F329.</summary>
    public IconDescriptor WindshieldDefrostRear => Create(0xF329);
    /// <summary>Material glyph U+F328.</summary>
    public IconDescriptor WindshieldHeatFront => Create(0xF328);
    /// <summary>Material glyph U+F1E8.</summary>
    public IconDescriptor WineBar => Create(0xF1E8);
    /// <summary>Material glyph U+E13E.</summary>
    public IconDescriptor Woman => Create(0xE13E);
    /// <summary>Material glyph U+F8E7.</summary>
    public IconDescriptor Woman2 => Create(0xF8E7);
    /// <summary>Material glyph U+E943.</summary>
    public IconDescriptor Work => Create(0xE943);
    /// <summary>Material glyph U+F5F7.</summary>
    public IconDescriptor WorkAlert => Create(0xF5F7);
    /// <summary>Material glyph U+EC09.</summary>
    public IconDescriptor WorkHistory => Create(0xEC09);
    /// <summary>Material glyph U+E942.</summary>
    public IconDescriptor WorkOff => Create(0xE942);
    /// <summary>Material glyph U+F5F8.</summary>
    public IconDescriptor WorkUpdate => Create(0xF5F8);
    /// <summary>Material glyph U+E7AF.</summary>
    public IconDescriptor WorkspacePremium => Create(0xE7AF);
    /// <summary>Material glyph U+EA0F.</summary>
    public IconDescriptor Workspaces => Create(0xEA0F);
    /// <summary>Material glyph U+E13F.</summary>
    public IconDescriptor WoundsInjuries => Create(0xE13F);
    /// <summary>Material glyph U+E25B.</summary>
    public IconDescriptor WrapText => Create(0xE25B);
    /// <summary>Material glyph U+F69C.</summary>
    public IconDescriptor Wrist => Create(0xF69C);
    /// <summary>Material glyph U+EF78.</summary>
    public IconDescriptor WrongLocation => Create(0xEF78);
    /// <summary>Material glyph U+F1C3.</summary>
    public IconDescriptor Wysiwyg => Create(0xF1C3);
    /// <summary>Material glyph U+E349.</summary>
    public IconDescriptor XCircle => Create(0xE349);
    /// <summary>Material glyph U+EEC5.</summary>
    public IconDescriptor YCircle => Create(0xEEC5);
    /// <summary>Material glyph U+EF31.</summary>
    public IconDescriptor Yakitori => Create(0xEF31);
    /// <summary>Material glyph U+F089.</summary>
    public IconDescriptor Yard => Create(0xF089);
    /// <summary>Material glyph U+F27F.</summary>
    public IconDescriptor Yoshoku => Create(0xF27F);
    /// <summary>Material glyph U+EB2B.</summary>
    public IconDescriptor YourTrips => Create(0xEB2B);
    /// <summary>Material glyph U+F85A.</summary>
    public IconDescriptor YoutubeActivity => Create(0xF85A);
    /// <summary>Material glyph U+E8FA.</summary>
    public IconDescriptor YoutubeSearchedFor => Create(0xE8FA);
    /// <summary>Material glyph U+E781.</summary>
    public IconDescriptor ZonePersonAlert => Create(0xE781);
    /// <summary>Material glyph U+E77A.</summary>
    public IconDescriptor ZonePersonIdle => Create(0xE77A);
    /// <summary>Material glyph U+E788.</summary>
    public IconDescriptor ZonePersonUrgent => Create(0xE788);
    /// <summary>Material glyph U+E8FF.</summary>
    public IconDescriptor ZoomIn => Create(0xE8FF);
    /// <summary>Material glyph U+EB2D.</summary>
    public IconDescriptor ZoomInMap => Create(0xEB2D);
    /// <summary>Material glyph U+E900.</summary>
    public IconDescriptor ZoomOut => Create(0xE900);
    /// <summary>Material glyph U+E56B.</summary>
    public IconDescriptor ZoomOutMap => Create(0xE56B);
}
