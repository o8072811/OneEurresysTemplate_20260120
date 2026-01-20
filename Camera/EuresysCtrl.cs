using System;
using System.Windows.Forms;
using System.Collections.Generic;
using HalconDotNet;
using Euresys.MultiCam;

//using OneEuresysTemplate;


namespace OneEuresysTemplate
{


    public class EuresysGrabber
    {

        public delegate void GoLow();
        public event GoLow DoGoLow;

        public delegate void Dlg_PLC_SEND_Signal();
        public event Dlg_PLC_SEND_Signal _PLC_SEND_Signal;

        public delegate void Dlg_Disp_GRABTime(int time);
        public event Dlg_Disp_GRABTime _Disp_GRABTime;

        public delegate void Dlg_LOG_GRAB_Step(string step);
        public event Dlg_LOG_GRAB_Step _LOG_GRAB_Step;

        private UInt32 _channel;
        private UInt32 _currentSurface;
        private int _driverIndex;
        private string _deviceName;
        private MC.CALLBACK _multiCamCallback;
        private string _camfilePath = @"D:\Ivan\RMSL8K76CL.cam";
        private string _spectrum;



        private HObject _srcImage;
        private int _imgWidth;
        private int _imgHeight;

        HTuple hv_GRAB_T1 = new HTuple(), hv_GRAB_T2 = new HTuple(), hv_GRAB_T = new HTuple();

        public event EventHandler CameraFrameReadyForDisplay;

        public HObject SrcImage { get { return _srcImage; } }
        public int ImageWidth { get { return _imgWidth; } }
        public int ImageHeight { get { return _imgHeight; } }



        public EuresysGrabber()
        {

            OpenDriver();
        }

        private void OpenDriver()
        {

            try
            {
                MC.OpenDriver();

            }
            catch (Euresys.MultiCamException ex)
            {

                MessageBox.Show(ex.Message);

            }


        }


        public void CloseDriver()
        {
            MC.CloseDriver();
        }



        public bool ScanGrabber(out List<string> deviceNames)
        {

            int boardCount = 0;

            MC.GetParam(MC.CONFIGURATION, McParams.MC_BoardCount, out boardCount);

            deviceNames = new List<string>();

            if (boardCount > 0)
            {


                for (uint i = 0; i < boardCount; i++)
                {
                    string boardName = string.Empty;
                    int driverIndex = 0;

                    MC.GetParam(MC.BOARD + i, McParams.MC_BoardName, out boardName);
                    MC.GetParam(MC.BOARD + i, McParams.MC_DriverIndex, out driverIndex);

                    // Get the Board Information
                    string msg = string.Format("{0}: Borad Name : {1} , Driver Index: {2}", i, boardName, driverIndex);
                    deviceNames.Add(boardName);
                }

                return true;
            }
            else
            {
                MessageBox.Show("No Board Found! ");
                return false;
            }




        }


        public bool OpenGrabber(int driverIndex, string camFilePath)
        {

            try
            {

                MC.Create("CHANNEL", out _channel);
                MC.SetParam(_channel, McParams.MC_DriverIndex, driverIndex);
                MC.SetParam(_channel, "Connector", "M");

                MC.SetParam(_channel, McParams.MC_CamFile, camFilePath);

                MC.GetParam(_channel, McParams.MC_ImageSizeX, out _imgWidth);
                MC.GetParam(_channel, McParams.MC_ImageSizeY, out _imgHeight);

                // Register the callback function
                _multiCamCallback = new MC.CALLBACK(MultiCamCallback);
                MC.RegisterCallback(_channel, _multiCamCallback, _channel);

                // Enable the signals corresponding to the callback functions
                MC.SetParam(_channel, MC.SignalEnable + MC.SIG_ANY, "ON");

                //MC.SetParam(_channel, MC.SignalEnable + MC.SIG_SURFACE_PROCESSING, "ON");
                //MC.SetParam(_channel, MC.SignalEnable + MC.SIG_ACQUISITION_FAILURE, "ON");
                //MC.SetParam(_channel, MC.SignalEnable + MC.SIG_GOLOW, "ON");


                // Prepare the channel in order to minimize the acquisition sequence startup latency
                MC.SetParam(_channel, McParams.MC_ChannelState, "READY");

                return true;
            }
            catch (Euresys.MultiCamException ex)
            {

                MessageBox.Show(ex.Message);
                return false;
            }


        }



        public void Live()
        {

            String channelState;
            MC.GetParam(_channel, McParams.MC_ChannelState, out channelState);
            if (channelState != "ACTIVE")
            {
                MC.SetParam(_channel, McParams.MC_ChannelState, "ACTIVE");
            }

        }


        public void Stop()
        {
            if (_channel != 0)
                MC.SetParam(_channel, McParams.MC_ChannelState, "IDLE");


        }

        bool GRAB_Start = true;
        private void MultiCamCallback(ref MC.SIGNALINFO signalInfo)
        {
            switch (signalInfo.Signal)
            {
                case MC.SIG_SURFACE_PROCESSING:
                    ProcessingCallback(signalInfo);
                    GRAB_Start = true;
                    break;
                case MC.SIG_ACQUISITION_FAILURE:
                    AcqFailureCallback(signalInfo);
                    break;
                case MC.SIG_START_EXPOSURE:
                    // 軟體顯示 [檢測中]
                    GoLowCallback(signalInfo);

                    if (GRAB_Start){
                        hv_GRAB_T1.Dispose();
                        HOperatorSet.CountSeconds(out hv_GRAB_T1);
                        GRAB_Start = false;
                        LOG_GRAB_Step("GRAB_START");
                    }
                    break;
                    //default:
                    //  throw new Euresys.MultiCamException("Unknown signal");
            }
        }

        private void ProcessingCallback(MC.SIGNALINFO signalInfo)
        {
            UInt32 currentChannel = (UInt32)signalInfo.Context;

            _currentSurface = signalInfo.SignalInfo;

            try
            {
                // Update the image with the acquired image buffer data 
                Int32 bufferPitch;
                IntPtr bufferAddress;

                MC.GetParam(currentChannel, McParams.MC_ImageSizeX, out _imgWidth);
                MC.GetParam(currentChannel, McParams.MC_ImageSizeY, out _imgHeight);
                MC.GetParam(currentChannel, McParams.MC_BufferPitch, out bufferPitch);
                MC.GetParam(_currentSurface, McParams.MC_SurfaceAddr, out bufferAddress);
                MC.GetParam(currentChannel, McParams.MC_Spectrum, out _spectrum);


                // Get buffer info
                if (_spectrum == "BW")
                {
                    HOperatorSet.GenImage1(out _srcImage, "byte", _imgWidth, _imgHeight, bufferAddress);
                }
                else if (_spectrum == "COLOR")
                {

                }


                hv_GRAB_T2.Dispose();
                HOperatorSet.CountSeconds(out hv_GRAB_T2);
                Disp_GRABTime((int)((hv_GRAB_T2.D - hv_GRAB_T1.D) * 1000));
                LOG_GRAB_Step("GRAB_END");

                RaiseEventFrameCaptured(EventArgs.Empty);

                // Retrieve the frame rate
                Double frameRate_Hz;
                MC.GetParam(_channel, "PerSecond_Fr", out frameRate_Hz);

                // Retrieve the channel state
                String channelState;
                MC.GetParam(_channel, "ChannelState", out channelState);


                string msg = String.Format("Frame Rate: {0:f2}, Channel State: {1}", frameRate_Hz, channelState);
            }
            catch(HalconException hex)
            {
                PLC_SEND_NG_Signal();
            }
            catch (Euresys.MultiCamException exc)
            {
                PLC_SEND_NG_Signal();
                //MessageBox.Show(exc.Message, "MultiCam Exception");
            }
            catch (System.Exception exc)
            {
                PLC_SEND_NG_Signal();
                //MessageBox.Show(exc.Message, "System Exception");
            }

        }

        private void AcqFailureCallback(MC.SIGNALINFO signalInfo)
        {

            UInt32 currentChannel = (UInt32)signalInfo.Context;


            try
            {
                // Display frame rate and channel state
                string msg = String.Format("Acquisition Failure, Channel State: IDLE");

                //UpdateText(lbl_GrabberStatus, msg);


            }
            catch (System.Exception exc)
            {
                MessageBox.Show(exc.Message, "System Exception");
            }

        }

        private void GoLowCallback(MC.SIGNALINFO signalInfo)
        {
            DoGoLow?.Invoke();
        }
        //
        private void PLC_SEND_NG_Signal()
        {
            _PLC_SEND_Signal?.Invoke();
        }
        private void Disp_GRABTime(int Time)
        {
            _Disp_GRABTime?.Invoke(Time);
        }
        private void LOG_GRAB_Step(string step)
        {
            _LOG_GRAB_Step?.Invoke(step);
        }
        protected virtual void RaiseEventFrameCaptured(EventArgs e)
        {
            EventHandler handler = CameraFrameReadyForDisplay;
            if (handler != null)
            {
                handler.Invoke(this, e);
            }
        }


        public void SoftTrig()
        {

            if (_channel != 0)
            {
                // Send software trigger to the master channel
                MC.SetParam(_channel, McParams.MC_ForceTrig, McParams.MC_ForceTrig_TRIG);

            }
        }

    }
}
