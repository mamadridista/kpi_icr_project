

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace kpi_icr_project.models
{
    [Table("kpi_icr", Schema = "public")]
    public class KpiIcr
    {
        [Key]
        [Column("ID")]
        public int? Id { get; set; }

        [Column("element")]
        [StringLength(20)]
        public string? Element { get; set; } = string.Empty;

        [Column("KPI_Name")]
        [StringLength(50)]
        public string? KpiName { get; set; } = string.Empty;

        [Column("CR_Day")]
        public DateTime? CrDay { get; set; }

        [Column("rolling_mean")]
        public double? RollingMean { get; set; }

        [Column("rolling_std")]
        public double? RollingStd { get; set; }

        [Column("sigma")]
        public double? Sigma { get; set; }

        [Column("day_1")] public double? Day1 { get; set; }
        [Column("day_2")] public double? Day2 { get; set; }
        [Column("day_3")] public double? Day3 { get; set; }
        [Column("day_4")] public double? Day4 { get; set; }
        [Column("day_5")] public double? Day5 { get; set; }
        [Column("day_6")] public double? Day6 { get; set; }
        [Column("day_7")] public double? Day7 { get; set; }
        [Column("day_8")] public double? Day8 { get; set; }
        [Column("day_9")] public double? Day9 { get; set; }
        [Column("day_10")] public double? Day10 { get; set; }
        [Column("day_11")] public double? Day11 { get; set; }
        [Column("day_12")] public double? Day12 { get; set; }
        [Column("day_13")] public double? Day13 { get; set; }
        [Column("day_14")] public double? Day14 { get; set; }
        [Column("day_15")] public double? Day15 { get; set; }
        [Column("day_16")] public double? Day16 { get; set; }
        [Column("day_17")] public double? Day17 { get; set; }
        [Column("day_18")] public double? Day18 { get; set; }
        [Column("day_19")] public double? Day19 { get; set; }
        [Column("day_20")] public double? Day20 { get; set; }
        [Column("day_21")] public double? Day21 { get; set; }
        [Column("day_22")] public double? Day22 { get; set; }
        [Column("day_23")] public double? Day23 { get; set; }
        [Column("day_24")] public double? Day24 { get; set; }
        [Column("day_25")] public double? Day25 { get; set; }
        [Column("day_26")] public double? Day26 { get; set; }
        [Column("day_27")] public double? Day27 { get; set; }
        [Column("day_28")] public double? Day28 { get; set; }
        [Column("day_29")] public double? Day29 { get; set; }
        [Column("day_30")] public double? Day30 { get; set; }
        [Column("day_31")] public double? Day31 { get; set; }

        [Column("CR_Day_KPI_Value")]
        public double? CrDayKpiValue { get; set; }

        [Column("next_day_1_current_value")]
        public double? NextDay1CurrentValue { get; set; }

        [Column("next_day_2_current_value")]
        public double? NextDay2CurrentValue { get; set; }

        [Column("next_day_3_current_value")]
        public double? NextDay3CurrentValue { get; set; }

        [Column("site")]
        [StringLength(10)]
        public string? Site { get; set; } = string.Empty;

        [Column("Region")]
        [StringLength(10)]
        public string? Region { get; set; } = string.Empty;

        [Column("auto22_submittime")]
        public DateTime? Auto22SubmitTime { get; set; }

        [Column("fo_crid")]
        [StringLength(100)]
        public string? FoCrid { get; set; } = string.Empty;

        [Column("fo_product")]
        [StringLength(50)]
        public string? FoProduct { get; set; } = string.Empty;

        [Column("isserviceaffected")]
        public bool? IsServiceAffected { get; set; }

        [Column("changetype")]
        [StringLength(50)]
        public string? ChangeType { get; set; } = string.Empty;

        [Column("technology")]
        [StringLength(50)]
        public string? Technology { get; set; } = string.Empty;

        [Column("date")]
        public DateOnly? Date { get; set; }
    }
}