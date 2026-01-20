using System;
using R4SmartClass;

namespace OneEuresysTemplate
{

    // 定義一個 Liciense Key 的類

    public class RockeyProcessor
    {
        //retcode form Rocky()
        ushort ret;

        //password for Rockey
        private readonly ushort pw1 = 27697;
        private readonly ushort pw2 = 25452;

        //parameters for Rockey()
        private ushort _Rp1 = 0;
        private ushort _Rp2 = 0;
        private ushort _Rp3 = 0;
        private ushort _Rp4 = 0;
        private uint _Rlp1 = 0;
        private uint _Rlp2 = 0;
        private byte[] _Rbuffer = new byte[1000];
        private ushort[] _Rhandle = new ushort[32];

        private bool isActive = false;
        private int rockeyAmount;
        private string errorMsg;
        private string[] idNumber = new string[1];


        public bool IsActive { get { return isActive; } }
        public int RockeyAmount { get { return rockeyAmount; } }
        public string ErrorMsg { get { return errorMsg; } }
        public string[] IDNumber { get { return idNumber; } }

        //Define Function Code for Rockey()
        const ushort RFind = 1;
        const ushort RFindNext = 2;
        const ushort ROpen = 3;
        const ushort RClose = 4;
        const ushort RRead = 5;

        private readonly Rockey4S myRockey;

        public RockeyProcessor()
        {

            this.myRockey = new Rockey4S();
        }

        public void OpenRockeys()
        {
            //passwords
            _Rp1 = pw1;
            _Rp2 = pw2;

            ret = myRockey.Rockey(RFind, ref _Rhandle[0], ref _Rlp1, ref _Rlp2, ref _Rp1, ref _Rp2, ref _Rp3, ref _Rp4, _Rbuffer);
            if (ret != 0)
            {
                errorMsg = "Error : Can not find Rockey key";
                isActive = false;
                throw new Exception(errorMsg);
            
            }
            else
            {
                idNumber[0] = _Rlp1.ToString("X") + "\r\n";
            }

            ret = myRockey.Rockey(ROpen, ref _Rhandle[0], ref _Rlp1, ref _Rlp2, ref _Rp1, ref _Rp2, ref _Rp3, ref _Rp4, _Rbuffer);
            if (ret != 0)
            {
                errorMsg = "Error : Can not open Rockey key";
                isActive = false;
                throw new Exception(errorMsg);
                
            }

            //found one Rockey
            rockeyAmount = 1;

            //find next one
            while (ret == 0)
            {
                ret = myRockey.Rockey(RFindNext, ref _Rhandle[0], ref _Rlp1, ref _Rlp2, ref _Rp1, ref _Rp2, ref _Rp3, ref _Rp4, _Rbuffer);
                if (ret != 0)
                {
                    break;
                }

                //return id number
                else
                {
                    idNumber[rockeyAmount] = _Rlp1.ToString("X") + "\r\n";
                    isActive = true;
                }

                ret = myRockey.Rockey(ROpen, ref _Rhandle[0], ref _Rlp1, ref _Rlp2, ref _Rp1, ref _Rp2, ref _Rp3, ref _Rp4, _Rbuffer);
                if (ret != 0)
                {
                    break;
                }
                rockeyAmount += 1;
            }
            isActive = true;
            return ;
        }

        public void CloseRockeys()
        {
            for (int i = 0; i < rockeyAmount; i++)
            {
                ret = myRockey.Rockey(RClose, ref _Rhandle[0], ref _Rlp1, ref _Rlp2, ref _Rp1, ref _Rp2, ref _Rp3, ref _Rp4, _Rbuffer);
                if (ret != 0)
                {
                    errorMsg = "RY_CLOSE error";
                    isActive = false;
                    break;
                }
                isActive = true;
            }
            return;
        }


       

        //read specific Rockey Memory
        public string ReadMemory(int id)
        {
            string strTmp = string.Empty;
            string[] strAryTmp = new string[rockeyAmount];

            if (rockeyAmount == 0)
            {
                errorMsg = "Error : Please Open Rockey first";
                isActive = false;
                throw new Exception(errorMsg);
            }
            else if (id > rockeyAmount)
            {
                errorMsg = "Error : Input Rockey Id should less than Key Amount";
                isActive = false;
                throw new Exception(errorMsg);
            }
            else
            {
                for (int i = 0; i < rockeyAmount; i++)
                {
                    _Rp1 = 500; //offset
                    _Rp2 = 100; //length

                    ret = myRockey.Rockey(RRead, ref _Rhandle[0], ref _Rlp1, ref _Rlp2, ref _Rp1, ref _Rp2, ref _Rp3, ref _Rp4, _Rbuffer);
                    if (ret != 0)
                    {
                        errorMsg = "Erorr: Can not Read the Key";
                        isActive = false;
                        throw new Exception(errorMsg);
                    }
                    else
                    {
                        for (int k = 0; k < _Rp2; k++)
                        {
                            if (_Rbuffer[k] == 0)
                            {
                                break;
                            }
                            strAryTmp[i] += Convert.ToChar(_Rbuffer[k]);
                        }
                        strTmp += strAryTmp[i] + "\r\n";
                    }
                }
                isActive = true;
                return strAryTmp[id];
            }
        }


        private string[] ReadMemory()
        {
            string readMsgTmp = string.Empty;
            string[] strTmp = new string[rockeyAmount];

            if (rockeyAmount == 0)
            {
                errorMsg = "try RY_OPEN first";
                isActive = false;
                return strTmp;
            }
            else
            {
                for (int i = 0; i < rockeyAmount; i++)
                {
                    _Rp1 = 0; //offset
                    _Rp2 = 100; //length
                    ret = myRockey.Rockey(RRead, ref _Rhandle[0], ref _Rlp1, ref _Rlp2, ref _Rp1, ref _Rp2, ref _Rp3, ref _Rp4, _Rbuffer);
                    if (ret != 0)
                    {
                        errorMsg = "RY_READ error";
                        isActive = false;
                        return strTmp;
                    }
                    else
                    {
                        for (int k = 0; k < _Rp2; k++)
                        {
                            if (_Rbuffer[k] == 0)
                            {
                                break;
                            }
                            strTmp[i] += Convert.ToChar(_Rbuffer[k]);
                        }
                        readMsgTmp += strTmp[i] + "\r\n";
                    }
                }
                isActive = true;
                return strTmp;
            }
        }
    }
}
