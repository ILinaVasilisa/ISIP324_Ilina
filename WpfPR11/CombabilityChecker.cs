using System.Collections.Generic;
using System.Linq;

namespace WpfPR11
{
    public static class CompatibilityChecker
    {
        public static List<string> Check(List<basepart_> parts)
        {
            var errors = new List<string>();

            var cpuPart = parts.FirstOrDefault(p => p.parttypeid == 1);
            var gpuPart = parts.FirstOrDefault(p => p.parttypeid == 2);
            var ramPart = parts.FirstOrDefault(p => p.parttypeid == 3);
            var mbPart = parts.FirstOrDefault(p => p.parttypeid == 4);
            var casePart = parts.FirstOrDefault(p => p.parttypeid == 5);
            var psuPart = parts.FirstOrDefault(p => p.parttypeid == 6);
            var coolerPart = parts.FirstOrDefault(p => p.parttypeid == 7);

            if (cpuPart != null && mbPart != null)
            {
                var cpuSocket = cpuPart.cpu_?.socketid;
                var mbSocket = mbPart.motherboard_?.socketid;

                if (cpuSocket != null && mbSocket != null && cpuSocket != mbSocket)
                    errors.Add("Сокет процессора не совпадает с сокетом материнской платы!");
            }

            if (cpuPart != null && coolerPart != null)
            {
                var cpuSocket = cpuPart.cpu_?.socketid;
                var coolerSockets = coolerPart.processorcooler_?.socketprocessorcooler_;

                if (cpuSocket != null && coolerSockets != null)
                {
                    bool coolerOk = coolerSockets.Any(s => s.socketid == cpuSocket);
                    if (!coolerOk) errors.Add("Кулер не поддерживает сокет процессора!");
                }
            }

            if (mbPart != null && casePart != null)
            {
                var mbFormFactor = mbPart.motherboard_?.formfactorid;
                var caseFormFactors = casePart.case_?.boardformfactorcase_;

                if (mbFormFactor != null && caseFormFactors != null)
                {
                    bool caseOk = caseFormFactors.Any(b => b.formfactorid == mbFormFactor);
                    if (!caseOk) errors.Add("Корпус не поддерживает форм-фактор материнской платы!");
                }
            }

            if (ramPart != null && mbPart != null)
            {
                var ramType = ramPart.ram_?.memorytypeid;
                var mbType = mbPart.motherboard_?.memorytypeid;

                if (ramType != null && mbType != null && ramType != mbType)
                    errors.Add("Тип памяти (DDR) не совпадает с материнской платой!");
            }

            if (psuPart != null && gpuPart != null)
            {
                var psuPower = psuPart.powersupply_?.power;
                var gpuPower = gpuPart.gpu_?.recommendpower;

                if (psuPower != null && gpuPower != null && psuPower < gpuPower)
                    errors.Add($"Мощности БП ({psuPower} Вт) недостаточно! Нужно минимум {gpuPower} Вт.");
            }

            return errors;
        }
    }
}