using System;
using System.Linq;
using YRCC.Packet;

namespace YRCC
{
    partial class YHSES
    {

        /// <summary>
        /// [RCC27] 讀取多位元組資料 (0x302)
        /// </summary>
        /// <param name="number">起始變數編號</param>
        /// <param name="count">要讀取的變數數量，必須為2的倍數</param>
        /// <param name="data">讀取的資料結果</param>
        /// <param name="err_code">錯誤碼</param>
        /// <returns>狀態碼</returns>
        public int ReadMultipleByteData(ushort number, ushort count, ref byte [] data, out ushort err_code)
        {
            try
            {
                if (count % 2 != 0)
                {
                    throw new ArgumentException("Count must be a multiple of 2");
                }
                 
                byte [] countBytes = BitConverter.GetBytes((int)count);

                var req = new PacketReq(PacketHeader.HEADER_DIVISION_ROBOT_CONTROL, 0,
                    0x302, number, 0, 0x33,
                    countBytes, 4);

                var ans = Transmit(req.ToBytes(), PORT_ROBOT_CONTROL);
                err_code = ans.added_status;

                if (ans.status == ERROR_SUCCESS && ans.data != null && ans.data.Length > 0)
                {
                    // 第一個 int32 是數量，之後是變數數據
                    if (ans.data.Length > 4)
                    {
                        int dataCount = BitConverter.ToInt32(ans.data, 0);
                        int dataSize = ans.data.Length - 4;
                        data = new byte [dataSize];
                        Array.Copy(ans.data, 4, data, 0, dataSize);
                    }
                    else
                    {
                        // 如果只有數量沒有數據，返回空數組
                        data = new byte [0];
                    }
                }
                return ans.status;
            }
            catch (Exception)
            {
                throw;
            }
        }

        /// <summary>
        /// [RCC27] 寫入多個位元組資料 (0x302)
        /// </summary>
        /// <param name="number"></param>
        /// <param name="data"></param>
        /// <param name="err_code"></param>
        /// <returns></returns>
        public int WriteMultipleByteData(ushort number, byte[] data, out ushort err_code)
        {
            try
            {
                if (data.Length % 2 != 0)
                {
                    throw new ArgumentException("Data length must be a multiple of 2");
                }

                byte [] countBytes;
                int count = data.Length;   
                countBytes = BitConverter.GetBytes(count);
                byte [] requestData = new byte [countBytes.Length + data.Length];
                Array.Copy(countBytes, 0, requestData, 0, countBytes.Length);
                Array.Copy(data, 0, requestData, countBytes.Length, data.Length);

                var req = new PacketReq(PacketHeader.HEADER_DIVISION_ROBOT_CONTROL, 0,
                    0x302, number, 0, 0x34,
                    requestData, (ushort)requestData.Length);
                var ans = Transmit(req.ToBytes(), PORT_ROBOT_CONTROL);
                err_code = ans.added_status;
                return ans.status;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
