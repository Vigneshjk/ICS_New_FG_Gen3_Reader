using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _2CQR
{
    public class dpH
    {
        public enum dpE
        {
            dpLabCol = 1,
            dpButIss = 6, dpButRet = 11, dpButLibAcc = 16, dpButRene = 21, dpButBokD = 26, dpButTag = 31, dpButRep = 36, dpButSess=41, dpButCatalog = 46, dpButSet = 51,

            dpLab1PPC = 56, dpLab1Pin = 61, dpBut1Bak = 66,
            dpLab2PPB = 71, dpLab2HedRw = 76, dpBut2Bak = 81, dpBut2Con = 86, dpLab2Scn = 91,
            dpTab2Hed1 = 96, dpTab2Hed2 = 101, dpTab2Hed3 = 106, dpTab2Hed4 = 111, dpTab2Hed5 = 116, dpTab2Con = 121,
            dpErrNoBks = 126,

            dpLab3HedI = 131, dpLab3HedR = 136,
            dpLab3HedRw = 141, dpLab3HedPD = 146, dpTab3Hed1 = 151,
            dpTab3Hed2 = 156, dpTab3Hed3 = 161, dpTab3Hed4 = 166, dpTab3Hed5 = 171, dpTab3Hed6 = 176, dpTab3Hed7 = 181, dbTab3Hed8 = 186, dpTab3Hed9 = 191, dpTab3Con = 196,
            dpTab3ResIS = 201, dpTab3ResIF = 206, dpTab3ResON = 211, dpTab3ResOY = 216, 
            dpBut3Prt = 221, dpBut3PrtPD = 226, dpBut3RetHome = 231, dpPatFineLab = 236,
            dpErrNotIss = 241, dpErrNotRet = 246, dpErrSrvNtRes = 251, dpErrBkODu = 256, dpErrNoBksRw = 261,
            dpLab3Info = 266,

            dpLabPHed = 271, dpButPBak = 276,

            dpLabHepHed = 281,

            dpLabEHed = 286, dpButEHme = 291,

            dpPrinSerDown = 296,
            dpPrinChkOut = 301, dpPrinChkIn = 306, dpPrinRnw = 311, dpPrinAcc =316,

            dpWelcme = 321, dpStuNam = 326, dpStuDep = 331, dpCrgItmCnt = 336, dpTmeLeft = 341, dpSecLeft = 346,

            dpErrNtValPatn = 351,
            dpNoRFTB = 356,
            dpNoRFLb = 361,
            dpButPayRep =366,
            dpButPayviacash =371,
            dpButPayviaQR =376,
            dpTab3AccFine =381,
            dpTab3AccFineCB =386,
            dpPatOtherBooksFine = 391,
        }

        public enum dpC
        {
            dpHedConf1 = 1, dpHedConf2 = 6, dpHedConf3 = 11, dpHedConf4 = 16, dpHedPos = 21,
            dpWarn1 = 26, dpRedCom = 31, dpEMCom = 36, dpFontAdd = 41, dpColSuc = 46, dpColFail = 51,
            dpColOp1 = 56, dpColOp2 = 61, dpColOp3 = 66, dpColOp4 = 71, dpColOp5 = 76, dpColOp6 = 81,
            dpColOp7 = 86, dpColOp8 = 91, dpColOp9 = 96, dpColOp10 = 101, dpColOp11 = 106, dpColOp12 = 111,
            dpColOp13 = 116, dpColOp14 = 121, dpColOp15 = 126, dpColOp16 = 131, dpColOp17 = 136, dpColOp18 = 141,
            dpColOp19 = 146, dpColOp20 = 151, dpColOp21 = 156, dpColOp22 = 161, dpColOp23 = 166, dpColOp24 = 171,
            dpButClos = 176, dpButServ = 181, dpButAdv = 186, dpWarn2 = 191,

            dpImgFor = 196, dpForOp1 = 201, dpForOp2 = 206, dpForOp3 = 211,
            dpVidFor = 216, dpVidOp1 = 221,
            dpButShap = 226, dpShapOp1 = 231, dpShapOp2 = 236,
            dpTabAlgn = 241, dpTabAlOp1 = 246, dpTabAlOp2 = 251,
            dpScnScrn = 256, dpScnScrnOp1 = 261, dpScnScrnOp2 = 266,
            dpSerIniTim = 271, dpSerOnTim = 276, dpWaitEachPg = 281, dpWaitRes = 286,
            dpMin = 291, dpSec = 296, dpMax = 301, dpCurLoc = 306,dpAissInt = 311,dpIntPC = 316,
            
            dpPrint = 321, dpPrintI = 326, dpPrintO = 331, dpPrintN = 336,
            dpPrnButVis = 341, dpPrnButY = 346, dpPrnButN = 351, 
            dpPin = 356, dpPinY = 361, dpPintN = 366,
            dpBack = 371, dpBackY = 376, dpBackN = 381,
            dpFine = 386, dpFineY = 391, dpFineN = 396,
            dpSound = 401, dpSoundY = 406, dpSoundN = 411,
            dpRenewal = 416, dpRenewalA = 421,dpRenewalM = 426,
            dpIDRet = 431, dpIDRetY = 436, dpIDRetN = 441,
            dpEmmode = 446, dpemmodey = 451, dpemmoden = 456, dppeoplec = 461,
            dpSensor = 466, dpSensorY = 471, dpSensorN = 476,
            dpIDTexVis = 481, dpIDTexVisy = 486, dpidtexvisn = 491,
            dpChargeCntVis = 496, dpChargeCntVisY = 501, dpChargeCntVisN = 506,
            dpRegionLang = 516, dpRegionLangDef = 521, dpRegionLangTam = 526,



        }
    }
}
