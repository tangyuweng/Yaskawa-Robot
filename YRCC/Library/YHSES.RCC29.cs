using System;
using System.Linq;
using YRCC.Packet;

namespace YRCC
{
    partial class YHSES
    {

        /// <summary>
        /// [RCC29] 讀取機器人位置資料 (0x307)
        /// </summary>
        /// <param name="number"></param>
        /// <param name="count"></param>
        /// <param name="config"></param>
        /// <param name="err_code"></param>
        /// <returns></returns>
        public int ReadMultiplePosData(ushort number, ushort count, ref Posistion[] config, out ushort err_code)
        {
            try
            {
                if (count > 9)
                {
                    throw new ArgumentOutOfRangeException(nameof(count), "Count must be less than or equal to 9.");
                }

                byte [] countBytes = BitConverter.GetBytes((int)count);
                var req = new PacketReq(PacketHeader.HEADER_DIVISION_ROBOT_CONTROL, 0,
                    0x307, number, 0, 0x33,
                    countBytes, 4);
                var ans = Transmit(req.ToBytes(), PORT_ROBOT_CONTROL);
                err_code = ans.added_status;
                if (ans.status == ERROR_SUCCESS)
                {
                    if (ans.data.Length > 4)
                    {
                        int dataCount = BitConverter.ToInt32(ans.data, 0);

                        // 每個位置資料的大小是固定的 (13個32位元整數 = 52位元組)
                        const int positionSize = 52;

                        // 計算實際收到的位置資料數量
                        int positionCount = (ans.data.Length - 4) / positionSize;
                        config = new Posistion [positionCount];

                        for (int i = 0; i < positionCount; i++)
                        {
                            // 為每個位置配置新的物件
                            config [i] = new Posistion();

                            // 計算此位置資料的起始位置
                            int offset = 4 + i * positionSize;

                            // 解析位置資料
                            config [i].DataType = BitConverter.ToUInt32(ans.data, offset);
                            config [i].Figure = BitConverter.ToUInt32(ans.data, offset + 4);
                            config [i].ToolNumber = BitConverter.ToUInt32(ans.data, offset + 8);
                            config [i].UserCoordNumber = BitConverter.ToUInt32(ans.data, offset + 12);
                            config [i].ExtendedType = BitConverter.ToUInt32(ans.data, offset + 16);
                            config [i].AxisData.Axis_1 = BitConverter.ToInt32(ans.data, offset + 20);
                            config [i].AxisData.Axis_2 = BitConverter.ToInt32(ans.data, offset + 24);
                            config [i].AxisData.Axis_3 = BitConverter.ToInt32(ans.data, offset + 28);
                            config [i].AxisData.Axis_4 = BitConverter.ToInt32(ans.data, offset + 32);
                            config [i].AxisData.Axis_5 = BitConverter.ToInt32(ans.data, offset + 36);
                            config [i].AxisData.Axis_6 = BitConverter.ToInt32(ans.data, offset + 40);
                            config [i].AxisData.Axis_7 = BitConverter.ToInt32(ans.data, offset + 44);
                            config [i].AxisData.Axis_8 = BitConverter.ToInt32(ans.data, offset + 48);
                        }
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
        /// [RCC29] 寫入機器人位置資料 (0x307)
        /// </summary>
        /// <param name="number"></param>
        /// <param name="config"></param>
        /// <param name="err_code"></param>
        /// <returns></returns>
        public int WriteMultiplePosData(ushort number, Posistion[] config, out ushort err_code)
        {
            try
            {
                if (config.Length > 9)
                {
                    throw new ArgumentOutOfRangeException(nameof(config), "Config length must be less than or equal to 9.");
                }

                byte [] countBytes = BitConverter.GetBytes(config.Length);
                byte [] dataBytes = new byte [0];
                foreach (var pos in config)
                {
                    byte [] posBytes = ParsePositionDataBytes(pos);
                    byte [] newDataBytes = new byte [dataBytes.Length + posBytes.Length];
                    Array.Copy(dataBytes, 0, newDataBytes, 0, dataBytes.Length);
                    Array.Copy(posBytes, 0, newDataBytes, dataBytes.Length, posBytes.Length);
                    dataBytes = newDataBytes;
                }

                byte [] requestData = new byte [countBytes.Length + dataBytes.Length];
                Array.Copy(countBytes, 0, requestData, 0, countBytes.Length);
                Array.Copy(dataBytes, 0, requestData, countBytes.Length, dataBytes.Length);

                var req = new PacketReq(PacketHeader.HEADER_DIVISION_ROBOT_CONTROL, 0,
                    0x307, number, 0, 0x34,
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
