namespace ComputerInventory
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Devices
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Devices()
        {
            TransferHistory = new HashSet<TransferHistory>();
        }

        [Key]
        public int DeviceID { get; set; }

        [Required]
        [StringLength(50)]
        public string InventoryNumber { get; set; }

        [Required]
        [StringLength(100)]
        public string SerialNumber { get; set; }

        [Required]
        [StringLength(200)]
        public string DeviceName { get; set; }

        public int? TypeID { get; set; }

        [StringLength(100)]
        public string Model { get; set; }

        [Column(TypeName = "date")]
        public DateTime? PurchaseDate { get; set; }

        public decimal? Price { get; set; }

        public int? StatusID { get; set; }

        public int? CurrentEmployeeID { get; set; }

        [StringLength(500)]
        public string Notes { get; set; }

        public virtual Employees Employees { get; set; }

        public virtual DeviceStatuses DeviceStatuses { get; set; }

        public virtual DeviceTypes DeviceTypes { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<TransferHistory> TransferHistory { get; set; }
    }
}
