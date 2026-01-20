using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace MCProtocolUdpLib
{
    public enum enumPlcDataType { Binary = 0 , ASCII};
    public enum enumControlMode { Query = 0, Write}

    public class ClS_MCProtocolUdpLib
    {
        private IPEndPoint ipep;
        private UdpClient uc;

        public enumPlcDataType PlcDataType;

        public string LocalIp, PlcIp;
        public int LocalPort, PlcPort;

        public ISendStruct SendData;
        //public IReceiveStruct ReceiveData;
        public bool IsConnected;
        public bool IsShowErrorMessage;

        private object cmdObj;

        public int Sleep = 15;

        public const string DEVICE_CODE_BINARY_D = "A8"; // D 暫存器(Binary 代碼)
        public const string DEVICE_CODE_BINARY_M = "90"; // M 繼電器(Binary 代碼)
        public const string DEVICE_CODE_ASCII_D = "D*";   // D 暫存器(ASCII 代碼)
        public const string DEVICE_CODE_ASCII_M = "M*";  // M 繼電器(ASCII 代碼)

        public const string BATCH_READ_IN_WORD_UNITS  = "0401";
        public const string BATCH_WRITE_IN_WORD_UNITS = "1401";
        public ClS_MCProtocolUdpLib()
        {
            SendData = new ISendStruct();
            cmdObj = new object();
            //ReceiveData = new IReceiveStruct();

            PlcDataType = enumPlcDataType.Binary;

            LocalIp = "192.168.3.10";
            PlcIp = "192.168.3.10";
            LocalPort = 6000;
            PlcPort = 6000;

            IsConnected = false;
            IsShowErrorMessage = false;
        }
        //public IReceiveStruct ShallowCopy()
        //{
        //    return (IReceiveStruct)this.MemberwiseClone();
        //}

        //public IReceiveStruct DeepCopy(IReceiveStruct receiveStruct)
        //{
        //    IReceiveStruct other = (IReceiveStruct)this.MemberwiseClone();

        //    other.Subheader = receiveStruct.Subheader;
        //    other.NetworkNo = receiveStruct.NetworkNo;
        //    other.PCNo = receiveStruct.PCNo;
        //    other.RequestDestinationModuleIONo = receiveStruct.RequestDestinationModuleIONo;
        //    other.RequestDestinationModuleStationNo = receiveStruct.RequestDestinationModuleStationNo;
        //    other.RequestDataLength = receiveStruct.RequestDataLength;
        //    other.ErrorCode = receiveStruct.ErrorCode;
        //    other.Data = receiveStruct.Data;
        //    other.mData = receiveStruct.mData;

        //    //other.IdInfo = new IdInfo(IdInfo.IdNumber);
        //    //other.Name = String.Copy(Name);
        //    return other;
        //}
        public bool Connect()
        {
            try
            {
                ipep = new IPEndPoint(IPAddress.Parse(PlcIp.Trim()), PlcPort);
                uc = new UdpClient(new IPEndPoint(IPAddress.Parse(LocalIp.Trim()), LocalPort));
                uc.Client.ReceiveTimeout = 3000;
                IsConnected = true;
            }
            catch (Exception ex)
            {
                IsConnected = false;

                if (IsShowErrorMessage)
                    MessageBox.Show(ex.Message);

                return false;
            }
            return true;
        }

        public bool Close()
        {
            try{
                if (uc == null) return false;

                uc.Close();
                IsConnected = false;
            }
            catch(Exception ex){
                if (IsShowErrorMessage)
                    MessageBox.Show(ex.Message);

                return false;
            }
            return true;
         }

        /// <summary>
        /// 設定要請求資料或寫入資料
        /// </summary>
        /// <param name="mode"></param>
        public void SetControlMode(enumControlMode mode)
        {
            if (mode.Equals(enumControlMode.Query)){
                SendData.WriteData.strValue = string.Empty;
                SendData.WriteData.Length = 0;
            }
            else {
                
            }
        }

        public string ReadWordD(int deviceNumber)//, int numberOfDevicePoints)
        {
            lock (cmdObj)
            {
                System.Threading.Thread.Sleep(Sleep); // 避免太頻繁讀寫 PLC
                                                      //string[] Data;

                SendData.Command.strValue = BATCH_READ_IN_WORD_UNITS;
                SendData.Command.Length = 4;

                SendData.DeviceNumber.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? deviceNumber.ToString("X") : deviceNumber.ToString();
                SendData.DeviceNumber.strValue = SendData.DeviceNumber.strValue.PadLeft(6, '0');
                SendData.DeviceNumber.Length = 6;

                SendData.DeviceCode.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? DEVICE_CODE_BINARY_D : DEVICE_CODE_ASCII_D;
                SendData.DeviceCode.Length = 2;

                SendData.NumberOfDevicePoints.strValue = "0001";// numberOfDevicePoints.ToString("X").PadLeft(4, '0');
                SendData.NumberOfDevicePoints.Length = 4;

                SendData.WriteData.strValue = string.Empty;
                SendData.WriteData.Length = 0;

                Send(SendData);
                Recive(out IReceiveStruct RcvData);

                //Data = new string[RcvData.Data.Count];

                //// 16進制字串=>Int=>10進制字串
                //for (int i = 0; i < RcvData.Data.Count; i++)
                //    Data[i] = Convert.ToInt32(RcvData.Data[i].strValue,16).ToString();

                return Convert.ToInt32(RcvData.Data[0].strValue, 16).ToString();// Data;
            }
        }
        public bool WriteWordD(int deviceNumber, int value)
        {
            lock (cmdObj)
            {
                try
                {
                    System.Threading.Thread.Sleep(Sleep); // 避免太頻繁讀寫 PLC
                    string[] Data;

                    SendData.Command.strValue = BATCH_WRITE_IN_WORD_UNITS;
                    SendData.Command.Length = 4;

                    SendData.DeviceNumber.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? deviceNumber.ToString("X") : deviceNumber.ToString();
                    SendData.DeviceNumber.strValue = SendData.DeviceNumber.strValue.PadLeft(6, '0');
                    SendData.DeviceNumber.Length = 6;

                    SendData.DeviceCode.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? DEVICE_CODE_BINARY_D : DEVICE_CODE_ASCII_D;
                    SendData.DeviceCode.Length = 2;

                    SendData.NumberOfDevicePoints.strValue = "0001";
                    SendData.NumberOfDevicePoints.Length = 4;

                    SendData.WriteData.strValue = value.ToString("X").PadLeft(4, '0');
                    SendData.WriteData.Length = 4;
                    SendData.WriteData.SbReverse = true;

                    Send(SendData);
                    //Recive(out IReceiveStruct RcvData);

                }
                catch
                {

                }
                return true;
            }
        }

        private ushort WORDValueM;
        public bool ReadBitM(int relayNo)
        {
            lock (cmdObj)
            {
                System.Threading.Thread.Sleep(Sleep); // 避免太頻繁讀寫 PLC
                try
                {
                    // 批量讀取 M Relay （WORD 長度）
                    SendData.Command.strValue = BATCH_READ_IN_WORD_UNITS;
                    SendData.Command.Length = 4;

                    // M Relay 位址
                    SendData.DeviceNumber.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? relayNo.ToString("X") : relayNo.ToString();
                    SendData.DeviceNumber.strValue = SendData.DeviceNumber.strValue.PadLeft(6, '0');
                    SendData.DeviceNumber.Length = 6;

                    // 指定讀取 M Relay
                    SendData.DeviceCode.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? DEVICE_CODE_BINARY_M : DEVICE_CODE_ASCII_M;
                    SendData.DeviceCode.Length = 2;

                    // 讀取 1 個 WORD 長度
                    SendData.NumberOfDevicePoints.strValue = "0001";
                    SendData.NumberOfDevicePoints.Length = 4;

                    SendData.WriteData.strValue = string.Empty;
                    SendData.WriteData.Length = 0;

                    Send(SendData);
                    Recive(out IReceiveStruct RcvData);

                    //if (RcvData.Data.Count.Equals(0)) return false; // 異常

                    WORDValueM = Convert.ToUInt16(RcvData.Data[0].strValue, 16);
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); return false; }

                return Convert.ToBoolean(WORDValueM & 1);
            }
        }
        public bool WriteBitM(int relayNo, bool truefalse)
        {
            lock (cmdObj)
            {
                if (!IsConnected) return false;

                System.Threading.Thread.Sleep(Sleep); // 避免太頻繁讀寫 PLC

                // 先讀取 M 
                SendData.Command.strValue = BATCH_READ_IN_WORD_UNITS;
                SendData.Command.Length = 4;

                SendData.DeviceNumber.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? relayNo.ToString("X") : relayNo.ToString();
                SendData.DeviceNumber.strValue = SendData.DeviceNumber.strValue.PadLeft(6, '0');
                SendData.DeviceNumber.Length = 6;

                SendData.DeviceCode.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? DEVICE_CODE_BINARY_M : DEVICE_CODE_ASCII_M;
                SendData.DeviceCode.Length = 2;

                SendData.NumberOfDevicePoints.strValue = "0001";
                SendData.NumberOfDevicePoints.Length = 4;

                SendData.WriteData.strValue = string.Empty;
                SendData.WriteData.Length = 0;

                Send(SendData);
                Recive(out IReceiveStruct RcvData);


                // 寫入 M
                SendData.Command.strValue = BATCH_WRITE_IN_WORD_UNITS;
                SendData.Command.Length = 4;

                SendData.DeviceNumber.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? relayNo.ToString("X") : relayNo.ToString();
                SendData.DeviceNumber.strValue = SendData.DeviceNumber.strValue.PadLeft(6, '0');
                SendData.DeviceNumber.Length = 6;

                SendData.DeviceCode.strValue = (PlcDataType.Equals(enumPlcDataType.Binary)) ? DEVICE_CODE_BINARY_M : DEVICE_CODE_ASCII_M;
                SendData.DeviceCode.Length = 2;

                SendData.NumberOfDevicePoints.strValue = "0001";
                SendData.NumberOfDevicePoints.Length = 4;

                ushort C_M_State = Convert.ToUInt16(RcvData.Data[0].strValue, 16); // 目前的 M Relay 2 個 byte 的狀態
                ushort Operator = (truefalse) ? Convert.ToUInt16("0001", 16) : Convert.ToUInt16("FFFE", 16);

                string Cmd;
                if (truefalse)
                    Cmd = (C_M_State | Operator).ToString("X").PadLeft(4, '0');
                else
                    Cmd = (C_M_State & Operator).ToString("X").PadLeft(4, '0');


                SendData.WriteData.strValue = Cmd;
                SendData.WriteData.Length = 4;

                Send(SendData);
                Recive(out RcvData);

                return true;
            }
        }
        public bool Send(ISendStruct sendStruct)
        {
            try{
                if (uc == null) { 
                    if(IsShowErrorMessage)
                        MessageBox.Show("未開啟連線"); 

                    return false; 
                }

                //ReceiveData.Reset();

                //組合命令字串
                string strCmd = sendStruct.GetCmdStr(PlcDataType);

                // 16 進制 string 轉 byte

                byte[] byteCmd = String2Byte(strCmd, PlcDataType);

                // 傳送資料
                uc.Send(byteCmd, byteCmd.Length, ipep);
            }
            catch(Exception ex){
                MessageBox.Show(ex.Message);return false;
            }
            return true;
        }

        public bool Recive(out IReceiveStruct ReceiveData)
        {
            try
            {
                if (uc == null) { ReceiveData = null; return false; }

                //if (ReceiveData == null){
                //ReceiveData = new IReceiveStruct();
                //}
                ReceiveData = new IReceiveStruct();

                ReceiveData.Reset();

                // 接收回傳資料（塞線程）
                byte[] binaryData = uc.Receive(ref ipep);


        string recivHexStr = byte2String(binaryData, PlcDataType);


        // lsb+msb => msb+lsb
        if (PlcDataType.Equals(enumPlcDataType.Binary))
        {
          
          int subIdxStart = 0;
          for (int i = 0; i < ReceiveData.mData.Length; i++)
          {
            ReceiveData.mData[i].strValue = recivHexStr.Substring(subIdxStart, ReceiveData.mData[i].Length);
            subIdxStart += ReceiveData.mData[i].Length;
          }

          // 截取後面的資料
          string dataStr = recivHexStr.Substring(subIdxStart, recivHexStr.Length - subIdxStart);
          int dataStrNum = 4;
          for (int i = 0; i < dataStr.Length; i += dataStrNum)
          {
            ReceiveData.Data.Add(new IData(dataStr.Substring(i, dataStrNum), dataStrNum, true));
          }

          string lsb, msb;
          // 項目類 sb 反轉
          for (int i = 0; i < ReceiveData.mData.Length; i++)
          {
            if (ReceiveData.mData[i].SbReverse && ReceiveData.mData[i].Length.Equals(4))
            {
              lsb = ReceiveData.mData[i].strValue.Substring(0, 2);
              msb = ReceiveData.mData[i].strValue.Substring(2, 2);
              ReceiveData.mData[i].strValue = msb + lsb;
            }
          }

          // 數據類 sb 反轉
          for (int i = 0; i < ReceiveData.Data.Count; i++)
          {
            if (ReceiveData.Data[i].SbReverse && ReceiveData.Data[i].Length.Equals(4))
            {
              lsb = ReceiveData.Data[i].strValue.Substring(0, 2);
              msb = ReceiveData.Data[i].strValue.Substring(2, 2);
              ReceiveData.Data[i].strValue = msb + lsb;
            }
                }
              }
              else
              {//if (PlcDataType.Equals(enumPlcDataType.ASCII)) { 
               // 回傳 ASCII Code 格式有問題 目前先只讀後面4碼（需再改）
                  string data = recivHexStr.Substring(recivHexStr.Length - 4, 4);
          ReceiveData.Data.Clear();
          ReceiveData.Data.Add(new IData(data,4,false));
              }
            }
            catch(Exception ex) {

                if (IsShowErrorMessage)
                    MessageBox.Show(ex.Message);
                ReceiveData = null;
                return false; }

            return true;
           // return (IReceiveStruct)ReceiveData.Clone();
        }

        private byte[] String2Byte(string str, enumPlcDataType type)
        {
            byte[] b;
            if (type.Equals(enumPlcDataType.Binary)){
              b = new byte[str.Length / 2];
              for (int idx = 0; idx < str.Length; idx += 2)
                b[idx / 2] = (byte)Convert.ToByte(str.Substring(idx, 2), 16);
            }
            else{ //if (type.Equals(enumPlcDataType.ASCII)){
            b = Encoding.ASCII.GetBytes(str);
            }

            return b;
        }

        private string byte2String(byte[] bin, enumPlcDataType type)
        {
            StringBuilder result = new StringBuilder(string.Empty);
            string str;
            if (type.Equals(enumPlcDataType.Binary))
            {
              for (int j = 0; j < bin.Length; j++)
              {
                str = Convert.ToString(bin[j], 16).ToUpper(); // 將二進制 byte 轉為 16進制 string 表示
                str = str.PadLeft(2, '0'); // 每個二進制 byte 轉為 16 進制 string 後，為兩個字元表示。(若是 0 需補足 = "00")
                                           //result += str;
                result.Append(str);
              }
            }
            else// if (type.Equals(enumPlcDataType.ASCII))
            {
            result.Append(Encoding.ASCII.GetString(bin));
        //for(int i=0; i< bin.Length; i++)
        //{
        //  int asciicode = (int)(bin[i]);
        //  result.Append(Convert.ToString(asciicode));
        //}

          }
              return result.ToString();
            }
        }

    public class IData
    {
        public string strValue;
        public int Length;
        public bool SbReverse;
        public IData(string value, int length, bool sbReverse)
        {
            strValue = value;
            Length = length;
            SbReverse = sbReverse;
        }
    }

    public class ISendStruct
    {
        public IData Subheader = new IData("5000", 4, false);
        public IData NetworkNo = new IData("00", 2, false);
        public IData PCNo = new IData("FF", 2, false);
        public IData RequestDestinationModuleIONo = new IData("03FF", 4, true);
        public IData RequestDestinationModuleStationNo = new IData("00", 2, true);
        public IData RequestDataLength = new IData("000C", 4, true);
        public IData MonitoringTimer = new IData("0001", 4, true);
        public IData Command = new IData("0401", 4, true);
        public IData Subcommand = new IData("0000", 4, true);
        public IData DeviceNumber = new IData("000000", 6, true);
        public IData DeviceCode = new IData("A8", 2, false);
        public IData NumberOfDevicePoints = new IData("0000", 4, true);

        public IData WriteData = new IData(string.Empty, 0, true);

        public IData[] mData;

        public ISendStruct()
        {
            mData = new IData[] {
                Subheader //0
            , NetworkNo //1
            , PCNo //2
            , RequestDestinationModuleIONo //3
            , RequestDestinationModuleStationNo //4
            , RequestDataLength //5
            , MonitoringTimer //6
            , Command //7
            , Subcommand //8
            , DeviceNumber //9
            , DeviceCode //10
            , NumberOfDevicePoints //11
            , WriteData
            };
        }

        public string GetCmdStr(enumPlcDataType plcDataType)
        {
            string str = string.Empty;

            // 複制 mData 到 mData2
            IData[] mData2 = new IData[mData.Length];
            for (int i = 0; i < mData.Length; i++){
                mData2[i] = new IData(mData[i].strValue, mData[i].Length, mData[i].SbReverse);
            }

            // 計算 [請求資料長度]
            int _CmdCount = 0; // 從第6項:監視計時器開始算資料長度
            for (int i = 6; i < mData2.Length; i++){
              _CmdCount += mData2[i].Length; // 字串長度
            }

            if (plcDataType.Equals(enumPlcDataType.Binary))
            {               
                // 2個字元 = 1byte
                _CmdCount = _CmdCount / 2;
                mData2[5].strValue = _CmdCount.ToString("X").PadLeft(4, '0'); //RequestDataLength.strValue = _CmdCount.ToString("X").PadLeft(4, '0');

                // binary 格式，反轉 lsb msb
                string lsb, lsb2, msb;
                for (int i = 0; i < mData2.Length; i++)
                {
                    // 4組數字
                    if (mData2[i].SbReverse && mData2[i].Length.Equals(4)){
                        msb = mData2[i].strValue.Substring(0, 2);
                        lsb = mData2[i].strValue.Substring(2, 2);
                        mData2[i].strValue = lsb + msb;
                    }
                    // 6組數字
                    else if (mData2[i].SbReverse && mData2[i].Length.Equals(6)){
                        msb = mData2[i].strValue.Substring(0, 2);
                        lsb2 = mData2[i].strValue.Substring(2, 2);
                        lsb = mData2[i].strValue.Substring(4, 2);
                        mData2[i].strValue = lsb + lsb2 + msb;
                    }
                }

                for (int i = 0; i < mData2.Length; i++)
                  str += mData2[i].strValue.Trim();
            }
            else //if (enumPlcDataType.ASCII)
            {
                // 2個字元 = 1byte
                //_CmdCount = _CmdCount / 2;
                mData2[5].strValue = _CmdCount.ToString("X").PadLeft(4, '0'); // [請求資料長度]

                // 把第9項 [暫存器位址 ]和第10項 [暫存器代碼] 對調
                string item9 = mData2[9].strValue;
                string item10 = mData2[10].strValue;

                mData2[9].strValue= item10;
                mData2[10].strValue = item9;

                for (int i = 0; i < mData2.Length; i++)
                          str += mData2[i].strValue.Trim();
            }

            return str;
        }
    }

    public class IReceiveStruct:ICloneable
    {
        public IData Subheader = new IData("D000", 4, false);
        public IData NetworkNo = new IData("00", 2, false);
        public IData PCNo = new IData("FF", 2, false);
        public IData RequestDestinationModuleIONo = new IData("FF03", 4, true);
        public IData RequestDestinationModuleStationNo = new IData("00", 2, true);
        public IData RequestDataLength = new IData("0600", 4, true);
        public IData ErrorCode = new IData("0000", 4, true);
        public List<IData> Data;
        public IData[] mData;

        public IReceiveStruct()
        {
            mData = new IData[]{
                Subheader
                , NetworkNo
                , PCNo
                , RequestDestinationModuleIONo
                , RequestDestinationModuleStationNo
                , RequestDataLength
                , ErrorCode
            };

            Data = new List<IData>();
            Data.Clear();
        }
        public object Clone()
        {
            //建立物件的淺層複製
            return this.MemberwiseClone();
        }

        public void Reset()
        {
            Subheader.strValue = string.Empty;
            NetworkNo.strValue = string.Empty;
            PCNo.strValue = string.Empty;
            RequestDestinationModuleIONo.strValue = string.Empty;
            RequestDestinationModuleStationNo.strValue = string.Empty;
            RequestDataLength.strValue = string.Empty;
            ErrorCode.strValue = string.Empty;
            Data.Clear();
        }
    }
}
