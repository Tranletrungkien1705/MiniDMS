// Auto-generated from ApiWave7..19*Controller.cs & Services DTOs
export const CATALOG_REGISTRY = [
  {
    "id": "auto-mapvin",
    "wave": "W7",
    "group": "Kho xe, XNK & Kế hoạch",
    "code": "AutoMapVin",
    "title": "Ghép VIN tự động (Auto_MapVIN)",
    "path": "/auto-mapvin",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "ATMVNo",
        "label": "ATMVNo",
        "type": "text"
      },
      {
        "name": "ATMVType",
        "label": "ATMVType",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CreateDTimeFrom",
        "label": "CreateDTimeFrom",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "atmvNo",
        "label": "Số lệnh MapVIN",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "atmvType",
        "label": "Loại MapVIN",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "myIdxSeq",
        "label": "Số thứ tự lượt",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Thời điểm tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "processDTime",
        "label": "Thời điểm xử lý",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã hệ thống",
        "type": "number",
        "readOnly": true
      }
    ]
  },
  {
    "id": "business-plans",
    "wave": "W7",
    "group": "Kho xe, XNK & Kế hoạch",
    "code": "BplBusinessPlan",
    "title": "Kế hoạch kinh doanh năm (BPL_BusinessPlan)",
    "path": "/business-plans",
    "keyParam": "businessPlanCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve1",
      "approve2"
    ],
    "filters": [
      {
        "name": "BusinessPlanCode",
        "label": "BusinessPlanCode",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "YearPlan",
        "label": "YearPlan",
        "type": "text"
      },
      {
        "name": "BusinessPlanStatus",
        "label": "BusinessPlanStatus",
        "type": "text"
      },
      {
        "name": "Version",
        "label": "Version",
        "type": "text"
      },
      {
        "name": "TimesPlan",
        "label": "TimesPlan",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "businessPlanCode",
        "csName": "BusinessPlanCode",
        "label": "BusinessPlanCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": "VS058"
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "yearPlan",
        "csName": "YearPlan",
        "label": "YearPlan",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "areaNameDealer",
        "csName": "AreaNameDealer",
        "label": "AreaNameDealer",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "htcStaffInCharge",
        "csName": "HTCStaffInCharge",
        "label": "HTCStaffInCharge",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "contracts-oversea",
    "wave": "W7",
    "group": "Kho xe, XNK & Kế hoạch",
    "code": "ContractsOversea",
    "title": "ContractsOversea",
    "path": "/contracts-oversea",
    "keyParam": "contractNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "ContractNo",
        "label": "ContractNo",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "contractNo",
        "csName": "ContractNo",
        "label": "Số hợp đồng ngoại",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo HĐ",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "contractType",
        "label": "Loại hợp đồng",
        "type": "text",
        "readOnly": true,
        "defaultVal": "CBU / CKD Nhập khẩu"
      },
      {
        "name": "tradeTerm",
        "label": "Điều kiện Incoterms",
        "type": "text",
        "readOnly": true,
        "defaultVal": "CIF Hải Phòng / Cái Mép"
      },
      {
        "name": "currencyCode",
        "label": "Tiền tệ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "USD"
      },
      {
        "name": "id",
        "label": "ID bản ghi",
        "type": "number",
        "readOnly": true
      }
    ]
  },
  {
    "id": "lcs",
    "wave": "W7",
    "group": "Kho xe, XNK & Kế hoạch",
    "code": "CalcFnExpPmDc",
    "title": "Bảng tính CPTC & CKTT",
    "path": "/lcs",
    "keyParam": "lcNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "LCNo",
        "label": "LCNo",
        "type": "text"
      },
      {
        "name": "ContractNo",
        "label": "ContractNo",
        "type": "text"
      },
      {
        "name": "BankName",
        "label": "BankName",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "lcNo",
        "csName": "LCNo",
        "label": "Số L/C",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "contractNo",
        "csName": "ContractNo",
        "label": "Số hợp đồng ngoại",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "bankName",
        "csName": "BankName",
        "label": "Tên ngân hàng",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày mở L/C",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "lcStatus",
        "label": "Trạng thái L/C",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hiệu lực"
      },
      {
        "name": "currencyCode",
        "label": "Loại tiền",
        "type": "text",
        "readOnly": true,
        "defaultVal": "USD"
      },
      {
        "name": "id",
        "label": "ID L/C",
        "type": "number",
        "readOnly": true
      }
    ]
  },
  {
    "id": "packing-lists",
    "wave": "W7",
    "group": "Kho xe, XNK & Kế hoạch",
    "code": "CtPackingList",
    "title": "Packing List (CT_PackingList)",
    "path": "/packing-lists",
    "keyParam": "packingListNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "PackingListNo",
        "label": "PackingListNo",
        "type": "text"
      },
      {
        "name": "LCNo",
        "label": "LCNo",
        "type": "text"
      },
      {
        "name": "ContractNo",
        "label": "ContractNo",
        "type": "text"
      },
      {
        "name": "PortCode",
        "label": "PortCode",
        "type": "text"
      },
      {
        "name": "PLType",
        "label": "PLType",
        "type": "text"
      },
      {
        "name": "PLStatus",
        "label": "PLStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "packingListNo",
        "csName": "PackingListNo",
        "label": "PackingListNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "lcNo",
        "csName": "LCNo",
        "label": "LCNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "portCode",
        "csName": "PortCode",
        "label": "PortCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "shippingDateStart",
        "csName": "ShippingDateStart",
        "label": "ShippingDateStart",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "shippingDateEndExpected",
        "csName": "ShippingDateEndExpected",
        "label": "ShippingDateEndExpected",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "plType",
        "csName": "PLType",
        "label": "PLType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "tkhqs",
    "wave": "W7",
    "group": "Kho xe, XNK & Kế hoạch",
    "code": "CtTkhq",
    "title": "Tờ khai hải quan (CT_TKHQ)",
    "path": "/tkhqs",
    "keyParam": "declarationNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "DeclarationNo",
        "label": "DeclarationNo",
        "type": "text"
      },
      {
        "name": "PortCode",
        "label": "PortCode",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "OpenDateFrom",
        "label": "OpenDateFrom",
        "type": "date"
      },
      {
        "name": "OpenDateTo",
        "label": "OpenDateTo",
        "type": "date"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "declarationNo",
        "csName": "DeclarationNo",
        "label": "Số tờ khai hải quan",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "portCode",
        "csName": "PortCode",
        "label": "Mã cảng",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "openDate",
        "csName": "OpenDate",
        "label": "Ngày mở tờ khai",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "taxPaymentDate",
        "label": "Ngày nộp thuế NK",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo TKHQ",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "customsChannel",
        "label": "Luồng phân loại",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Luồng Xanh / Vàng"
      }
    ]
  },
  {
    "id": "bank-bill-minutes",
    "wave": "W7",
    "group": "Kho xe, XNK & Kế hoạch",
    "code": "CarBankBillMinutes",
    "title": "Biên bản bàn giao hối phiếu (Car_BankBillMinutes)",
    "path": "/bank-bill-minutes",
    "keyParam": "bankBillMnNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "BankBillMnNo",
        "label": "BankBillMnNo",
        "type": "text"
      },
      {
        "name": "BankCode",
        "label": "BankCode",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "GuaranteeNo",
        "label": "GuaranteeNo",
        "type": "text"
      },
      {
        "name": "BankBillDateFrom",
        "label": "BankBillDateFrom",
        "type": "date"
      },
      {
        "name": "BankBillDateTo",
        "label": "BankBillDateTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "bankBillMnNo",
        "csName": "BankBillMnNo",
        "label": "BankBillMnNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bankBillDate",
        "csName": "BankBillDate",
        "label": "BankBillDate",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bankCode",
        "csName": "BankCode",
        "label": "BankCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bankBillReciveDate",
        "csName": "BankBillReciveDate",
        "label": "BankBillReciveDate",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "car-cancels",
    "wave": "W7",
    "group": "Kho xe, XNK & Kế hoạch",
    "code": "CarCancel",
    "title": "Quản lý Hủy xe (Car_Car)",
    "path": "/car-cancels",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "SOCode",
        "label": "SOCode",
        "type": "text"
      },
      {
        "name": "CarCancelType",
        "label": "CarCancelType",
        "type": "text"
      },
      {
        "name": "FlagEarlyCancel",
        "label": "FlagEarlyCancel",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "carId",
        "csName": "CarId",
        "label": "Mã xe CarID",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "carCancelType",
        "csName": "CarCancelType",
        "label": "Loại hủy xe",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "carCancelRemark",
        "csName": "CarCancelRemark",
        "label": "Lý do hủy xe",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "soCode",
        "label": "Số đơn hàng SOR",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "modelCode",
        "label": "Mã dòng xe",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "specCode",
        "label": "Mã Spec",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "colorCode",
        "label": "Mã màu",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "vin",
        "label": "Số VIN",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "carCancelDate",
        "label": "Ngày hủy xe",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "carCancelBy",
        "label": "Người hủy xe",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "flagEarlyCancel",
        "label": "Hủy xe sớm",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "flagActive",
        "label": "Cờ hiệu lực",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "calc-fn-exp-pm-dc",
    "wave": "W8",
    "group": "Hồ sơ xe, Giá & Vận chuyển",
    "code": "CalcFnExpPmDc",
    "title": "Bảng tính CPTC & CKTT",
    "path": "/calc-fn-exp-pm-dc",
    "keyParam": "caNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "CreateDTimeFrom",
        "label": "CreateDTimeFrom",
        "type": "date"
      },
      {
        "name": "CreateDTimeTo",
        "label": "CreateDTimeTo",
        "type": "date"
      },
      {
        "name": "CaNo",
        "label": "CaNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "caNo",
        "csName": "CaNo",
        "label": "CaNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "caName",
        "csName": "CAName",
        "label": "CAName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "termFrom",
        "csName": "TermFrom",
        "label": "TermFrom",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "termTo",
        "csName": "TermTo",
        "label": "TermTo",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "termPrevFrom",
        "csName": "TermPrevFrom",
        "label": "TermPrevFrom",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "termPrevTo",
        "csName": "TermPrevTo",
        "label": "TermPrevTo",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "fnExpPercent",
        "csName": "FnExpPercent",
        "label": "FnExpPercent",
        "type": "number",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtDsTCGPercent",
        "csName": "PmtDsTCGPercent",
        "label": "PmtDsTCGPercent",
        "type": "number",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagisHTC",
        "csName": "FlagisHTC",
        "label": "FlagisHTC",
        "type": "text",
        "required": true,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "car-doc-req-tcg",
    "wave": "W8",
    "group": "Hồ sơ xe, Giá & Vận chuyển",
    "code": "CarDocReqTcgList",
    "title": "Đề nghị giấy tờ TCG",
    "path": "/car-doc-req-tcg",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "DRTCGListCode",
        "label": "DRTCGListCode",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "DRTCGListStatus",
        "label": "DRTCGListStatus",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "drtcgListCode",
        "csName": "DRTCGListCode",
        "label": "Mã bảng kê giấy tờ TCG",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "drtcgListStatus",
        "label": "Trạng thái đề nghị",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "typeCRR",
        "label": "Loại đề nghị CRR",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate1",
        "label": "Ngày duyệt Cấp 1",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy1",
        "label": "Người duyệt Cấp 1",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate2",
        "label": "Ngày duyệt Cấp 2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy2",
        "label": "Người duyệt Cấp 2",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "car-invoice-lists",
    "wave": "W8",
    "group": "Hồ sơ xe, Giá & Vận chuyển",
    "code": "CarInvoiceList",
    "title": "Bảng kê hóa đơn xe",
    "path": "/car-invoice-lists",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "InvoiceListCode",
        "label": "InvoiceListCode",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "InvoiceNo",
        "label": "InvoiceNo",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "invoiceListCode",
        "csName": "InvoiceListCode",
        "label": "Mã bảng kê hóa đơn",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày lập bảng kê",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người lập",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "invoiceScope",
        "label": "Phạm vi hóa đơn",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hóa đơn VAT Xe phân phối"
      },
      {
        "name": "dataSource",
        "label": "Nguồn dữ liệu",
        "type": "text",
        "readOnly": true,
        "defaultVal": "DMS + Hóa đơn HTC"
      },
      {
        "name": "id",
        "label": "Mã hệ thống",
        "type": "number",
        "readOnly": true
      }
    ]
  },
  {
    "id": "car-test-cars",
    "wave": "W8",
    "group": "Hồ sơ xe, Giá & Vận chuyển",
    "code": "CarTestCar",
    "title": "Xe lái thử (Car_TestCar)",
    "path": "/car-test-cars",
    "keyParam": "testCarCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "reject"
    ],
    "filters": [
      {
        "name": "TestCarCode",
        "label": "TestCarCode",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "ApprovedDateFrom",
        "label": "ApprovedDateFrom",
        "type": "date"
      },
      {
        "name": "ApprovedDateTo",
        "label": "ApprovedDateTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "testCarCode",
        "csName": "TestCarCode",
        "label": "Mã phiếu xe lái thử",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "md_DealerName",
        "csName": "MD_DealerName",
        "label": "Tên Đại lý",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "testCarStatus",
        "label": "Trạng thái phiếu",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày đề nghị",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate",
        "label": "Ngày duyệt",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy",
        "label": "Người duyệt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "finishedDate",
        "label": "Ngày hoàn tất",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "car-transport-minutes",
    "wave": "W8",
    "group": "Hồ sơ xe, Giá & Vận chuyển",
    "code": "CarTransportMinutes",
    "title": "Biên bản bàn giao xe (BBBG)",
    "path": "/car-transport-minutes",
    "keyParam": "transportMinutesNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "TransportMinutesNo",
        "label": "TransportMinutesNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "SOCode",
        "label": "SOCode",
        "type": "text"
      },
      {
        "name": "DlrCtrNo",
        "label": "DlrCtrNo",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "transportMinutesNo",
        "csName": "TransportMinutesNo",
        "label": "Số biên bản bàn giao (BBBG)",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "transportMinutesDate",
        "csName": "TransportMinutesDate",
        "label": "Ngày lập BBBG",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "transportMinutesStatus",
        "label": "Trạng thái BBBG",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "dlTransportMinutesStatus",
        "label": "TT ĐL Xác nhận",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "htcTransportMinutesStatus",
        "label": "TT HTV Xác nhận",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "dlCreatedBy",
        "label": "ĐL tạo phiếu",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "dlCreatedDateTime",
        "label": "Ngày ĐL tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "dlApprBy",
        "label": "ĐL duyệt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "htcAppr1By",
        "label": "HTV duyệt 1",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "htcAppr2By",
        "label": "HTV duyệt 2",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "fileName",
        "label": "Tệp biên bản ký",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "car-upd-price",
    "wave": "W8",
    "group": "Hồ sơ xe, Giá & Vận chuyển",
    "code": "CarUpdPrice",
    "title": "Cập nhật giá xe (CarUpdPrice)",
    "path": "/car-upd-price",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "SOCode",
        "label": "SOCode",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "DlrCtrNo",
        "label": "DlrCtrNo",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "carId",
        "csName": "CarId",
        "label": "Mã xe CarID",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "unitPriceActualNew",
        "csName": "UnitPriceActualNew",
        "label": "Đơn giá thực tế mới (VNĐ)",
        "type": "number",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "checkTestCar",
        "csName": "CheckTestCar",
        "label": "Kiểm tra xe lái thử",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "soCode",
        "label": "Số đơn hàng SOR",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "modelCode",
        "label": "Mã dòng xe",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "specCode",
        "label": "Mã Spec",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "vin",
        "label": "Số VIN",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "unitPriceInit",
        "label": "Đơn giá ban đầu",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "unitPriceActual",
        "label": "Đơn giá thực tế HT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "approvedDate",
        "label": "Ngày duyệt ĐH",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "car-vin-profiles",
    "wave": "W8",
    "group": "Hồ sơ xe, Giá & Vận chuyển",
    "code": "CarVinProfile",
    "title": "Hồ sơ VIN (CarVINProfile)",
    "path": "/car-vin-profiles",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "DeclarationNo",
        "label": "DeclarationNo",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "MortageEndDateFrom",
        "label": "MortageEndDateFrom",
        "type": "date"
      },
      {
        "name": "MortageEndDateTo",
        "label": "MortageEndDateTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "vin",
        "label": "Số khung VIN",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "ccCarId",
        "label": "Mã xe CarID",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "modelCode",
        "label": "Mã Model",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "ccDealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "ccUnitPriceActual",
        "label": "Giá bán thực tế",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "ctplDeclarationNo",
        "label": "Số TKHQ",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "cqNo",
        "label": "Số giấy CNCL (CQ)",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "coNo",
        "label": "Số C/O",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "mortageBankCode",
        "label": "Ngân hàng thế chấp",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "mortageStartDate",
        "label": "Ngày nhận cầm cố",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "mortageEndDate",
        "label": "Ngày hết hạn thế chấp",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "invoiceNoFactory",
        "label": "Số HĐ Nhà máy",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "flagDocReq",
        "label": "Đã Y/C giấy tờ",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "config-mapvin-car-input",
    "wave": "W8",
    "group": "Hồ sơ xe, Giá & Vận chuyển",
    "code": "ConfigMapvinCarInput",
    "title": "ConfigMapvinCarInput",
    "path": "/config-mapvin-car-input",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "cfgATMVIpCode",
        "csName": "CfgATMVIpCode",
        "label": "Mã cấu hình MapVIN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "Mã dòng xe",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "effDateStart",
        "csName": "EffDateStart",
        "label": "Ngày bắt đầu hiệu lực",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "effDateEnd",
        "label": "Ngày hết hiệu lực",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo cấu hình",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-grt-claims",
    "wave": "W9",
    "group": "PDI, Bảo lãnh & Thu hồi xe",
    "code": "PmtGrtClaim",
    "title": "Đòi thanh toán bảo lãnh (Pmt_GrtClaim)",
    "path": "/pmt-grt-claims",
    "keyParam": "grtClaimNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve",
      "cancel",
      "reject"
    ],
    "filters": [
      {
        "name": "GrtClaimNo",
        "label": "GrtClaimNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "SignDateFrom",
        "label": "SignDateFrom",
        "type": "date"
      },
      {
        "name": "SignDateTo",
        "label": "SignDateTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "grtClaimNo",
        "csName": "GrtClaimNo",
        "label": "GrtClaimNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagisHTC",
        "csName": "FlagisHTC",
        "label": "FlagisHTC",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "grtClaimTypeCode",
        "csName": "GrtClaimTypeCode",
        "label": "GrtClaimTypeCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "pmt-grt-claim-exts",
    "wave": "W9",
    "group": "PDI, Bảo lãnh & Thu hồi xe",
    "code": "PmtGrtClaimExt",
    "title": "Gia hạn bảo lãnh (Pmt_GrtClaimExt)",
    "path": "/pmt-grt-claim-exts",
    "keyParam": "grtClaimExtNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve",
      "cancel"
    ],
    "filters": [
      {
        "name": "GrtClaimExtNo",
        "label": "GrtClaimExtNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CreatedDateTimeFrom",
        "label": "CreatedDateTimeFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTimeTo",
        "label": "CreatedDateTimeTo",
        "type": "date"
      },
      {
        "name": "SignDateTimeFrom",
        "label": "SignDateTimeFrom",
        "type": "date"
      },
      {
        "name": "SignDateTimeTo",
        "label": "SignDateTimeTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "grtClaimExtNo",
        "csName": "GrtClaimExtNo",
        "label": "GrtClaimExtNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "md_DealerName",
        "csName": "MD_DealerName",
        "label": "MD_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "numberOfGuaranteeExt",
        "csName": "NumberOfGuaranteeExt",
        "label": "NumberOfGuaranteeExt",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagisHTC",
        "csName": "FlagisHTC",
        "label": "FlagisHTC",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "req-payment-discounts",
    "wave": "W9",
    "group": "PDI, Bảo lãnh & Thu hồi xe",
    "code": "ReqPaymentDiscount",
    "title": "Thanh toán chiết khấu (Req_PaymentDiscount)",
    "path": "/req-payment-discounts",
    "keyParam": "paymentDiscountNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "PaymentDiscountNo",
        "label": "PaymentDiscountNo",
        "type": "text"
      },
      {
        "name": "CreateDTimeFrom",
        "label": "CreateDTimeFrom",
        "type": "date"
      },
      {
        "name": "CreateDTimeTo",
        "label": "CreateDTimeTo",
        "type": "date"
      },
      {
        "name": "HTCApprDTimeFrom",
        "label": "HTCApprDTimeFrom",
        "type": "date"
      },
      {
        "name": "HTCApprDTimeTo",
        "label": "HTCApprDTimeTo",
        "type": "date"
      },
      {
        "name": "DlrSignStatus",
        "label": "DlrSignStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentDiscountNo",
        "csName": "PaymentDiscountNo",
        "label": "PaymentDiscountNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "companyName",
        "csName": "CompanyName",
        "label": "CompanyName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "discountPercent",
        "csName": "DiscountPercent",
        "label": "DiscountPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "penaltyPercent",
        "csName": "PenaltyPercent",
        "label": "PenaltyPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dateEndFrom",
        "csName": "DateEndFrom",
        "label": "DateEndFrom",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dateEndTo",
        "csName": "DateEndTo",
        "label": "DateEndTo",
        "type": "date",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "sto-car-retrieves",
    "wave": "W9",
    "group": "PDI, Bảo lãnh & Thu hồi xe",
    "code": "StoCarRetrieve",
    "title": "Lệnh thu hồi xe (Sto_CarRetrieve)",
    "path": "/sto-car-retrieves",
    "keyParam": "retrieveOrderNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": false,
    "hasExport": true,
    "actions": [
      "approve"
    ],
    "filters": [
      {
        "name": "RetrieveOrderNo",
        "label": "RetrieveOrderNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "retrieveOrderNo",
        "csName": "RetrieveOrderNo",
        "label": "Số lệnh thu hồi xe",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "md_DealerName",
        "csName": "md_DealerName",
        "label": "Tên Đại lý",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "retrieveStatus",
        "label": "Trạng thái thu hồi",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày lập lệnh",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người lập",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate",
        "label": "Ngày duyệt",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy",
        "label": "Người duyệt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "sto-cb-reqs",
    "wave": "W9",
    "group": "PDI, Bảo lãnh & Thu hồi xe",
    "code": "StoCBReq",
    "title": "Yêu cầu đóng thùng (Sto_CBReq)",
    "path": "/sto-cb-reqs",
    "keyParam": "cbReqNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": false,
    "hasExport": true,
    "actions": [
      "approve"
    ],
    "filters": [
      {
        "name": "CBReqNo",
        "label": "CBReqNo",
        "type": "text"
      },
      {
        "name": "CBReqStatus",
        "label": "CBReqStatus",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "StorageCodeTo",
        "label": "StorageCodeTo",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "cbReqNo",
        "csName": "CBReqNo",
        "label": "Số YC đóng thùng",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "cbReqStatus",
        "label": "Trạng thái YC đóng thùng",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày yêu cầu",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate",
        "label": "Ngày duyệt",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy",
        "label": "Người duyệt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "sto-storage-rearranges",
    "wave": "W9",
    "group": "PDI, Bảo lãnh & Thu hồi xe",
    "code": "StoStorageRearrange",
    "title": "Điều chuyển kho (Sto_StorageRearrange)",
    "path": "/sto-storage-rearranges",
    "keyParam": "storageRearrangeNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": false,
    "hasExport": true,
    "actions": [
      "approve1",
      "approve2"
    ],
    "filters": [
      {
        "name": "StorageRearrangeNo",
        "label": "StorageRearrangeNo",
        "type": "text"
      },
      {
        "name": "RearrangeStatus",
        "label": "RearrangeStatus",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "storageRearrangeNo",
        "csName": "StorageRearrangeNo",
        "label": "Số phiếu điều chuyển kho",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "rearrangeStatus",
        "label": "Trạng thái điều chuyển",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo phiếu",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate1",
        "label": "Ngày duyệt 1",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy1",
        "label": "Người duyệt 1",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate2",
        "label": "Ngày duyệt 2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy2",
        "label": "Người duyệt 2",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "dlr-drive-tests",
    "wave": "W9",
    "group": "PDI, Bảo lãnh & Thu hồi xe",
    "code": "DlrDriveTest",
    "title": "Hồ sơ lái thử (Dlr_DriveTest)",
    "path": "/dlr-drive-tests",
    "keyParam": "driveTestCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve"
    ],
    "filters": [
      {
        "name": "DriveTestCode",
        "label": "DriveTestCode",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "DriveDTimeFrom",
        "label": "DriveDTimeFrom",
        "type": "date"
      },
      {
        "name": "DriveDTimeTo",
        "label": "DriveDTimeTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "driveTestCode",
        "csName": "DriveTestCode",
        "label": "DriveTestCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "driverTestGroup",
        "csName": "DriverTestGroup",
        "label": "DriverTestGroup",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "driverTestType",
        "csName": "DriverTestType",
        "label": "DriverTestType",
        "type": "text",
        "required": false,
        "defaultVal": "DEMO"
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "drvTestPlateNo",
        "csName": "DrvTestPlateNo",
        "label": "DrvTestPlateNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "driveDTime",
        "csName": "DriveDTime",
        "label": "DriveDTime",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "customerCode",
        "csName": "CustomerCode",
        "label": "CustomerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "fullName",
        "csName": "FullName",
        "label": "FullName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "PhoneNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "email",
        "csName": "Email",
        "label": "Email",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "driverLicenseNo",
        "csName": "DriverLicenseNo",
        "label": "DriverLicenseNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "idCardNo",
        "csName": "IDCardNo",
        "label": "IDCardNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "gender",
        "csName": "Gender",
        "label": "Gender",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "rangeAgeCode",
        "csName": "RangeAgeCode",
        "label": "RangeAgeCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "address",
        "csName": "Address",
        "label": "Address",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "dlr-pdi-requests",
    "wave": "W9",
    "group": "PDI, Bảo lãnh & Thu hồi xe",
    "code": "DlrPDIRequest",
    "title": "Yêu cầu PDI (Dlr_PDIRequest)",
    "path": "/dlr-pdi-requests",
    "keyParam": "dlrPdiReqNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve"
    ],
    "filters": [
      {
        "name": "DlrPDIReqNo",
        "label": "DlrPDIReqNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "DlrPDIReqStatus",
        "label": "DlrPDIReqStatus",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "dlrPDIReqNo",
        "csName": "DlrPDIReqNo",
        "label": "Số phiếu YC PDI",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagAccessory",
        "csName": "FlagAccessory",
        "label": "Có lắp phụ kiện (1/0)",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dlrPDIReqStatus",
        "label": "Trạng thái PDI",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày yêu cầu PDI",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate",
        "label": "Ngày hoàn tất / duyệt",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy",
        "label": "Người duyệt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "dlr-contract-cancels",
    "wave": "W10",
    "group": "Đại lý, Bảo hiểm & CKS",
    "code": "DlrContractCancel",
    "title": "Đề nghị hủy hợp đồng bán lẻ (Dlr_ContractCancel)",
    "path": "/dlr-contract-cancels",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "ContractCNo",
        "label": "ContractCNo",
        "type": "text"
      },
      {
        "name": "CtrCarId",
        "label": "CtrCarId",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "ApprovedDateFrom",
        "label": "ApprovedDateFrom",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "contractCNo",
        "csName": "ContractCNo",
        "label": "ContractCNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "md_HTCStaffInCharge",
        "csName": "md_HTCStaffInCharge",
        "label": "md_HTCStaffInCharge",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "ma_AreaCode",
        "csName": "ma_AreaCode",
        "label": "ma_AreaCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "ma_AreaName",
        "csName": "ma_AreaName",
        "label": "ma_AreaName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "dlr-ctr-cancel-minutes",
    "wave": "W10",
    "group": "Đại lý, Bảo hiểm & CKS",
    "code": "DlrCtrCancelMinutes",
    "title": "Biên bản hủy hợp đồng đại lý (DMS40_DlrCtr_CancelMinutes)",
    "path": "/dlr-ctr-cancel-minutes",
    "keyParam": "cancelMinutesNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "CancelMinutesNo",
        "label": "CancelMinutesNo",
        "type": "text"
      },
      {
        "name": "DlrCtrNo",
        "label": "DlrCtrNo",
        "type": "text"
      },
      {
        "name": "CreateDTimeFrom",
        "label": "CreateDTimeFrom",
        "type": "date"
      },
      {
        "name": "CreateDTimeTo",
        "label": "CreateDTimeTo",
        "type": "date"
      },
      {
        "name": "DlrSignCcMnStatus",
        "label": "DlrSignCcMnStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "cancelMinutesNo",
        "csName": "CancelMinutesNo",
        "label": "Số biên bản hủy HĐĐL",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dlrCtrNo",
        "csName": "DlrCtrNo",
        "label": "Số Hợp đồng ĐL",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "cancelMinutesStatus",
        "label": "Trạng thái biên bản",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "dlrSignCcMnStatus",
        "label": "ĐL ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "htcSignCcMnStatus",
        "label": "HTV ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo biên bản",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "dlrApprDTime",
        "label": "Ngày ĐL duyệt",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "htcAppr2DTime",
        "label": "Ngày HTV duyệt 2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "fileName",
        "label": "Tệp thỏa thuận ký",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "dlr-cas",
    "wave": "W10",
    "group": "Đại lý, Bảo hiểm & CKS",
    "code": "DlrCA",
    "title": "Chứng thư số CA đại lý (Dlr_CA)",
    "path": "/dlr-cas",
    "keyParam": "autoId",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "autoId",
        "csName": "AutoId",
        "label": "AutoId",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "caIssuer",
        "csName": "CAIssuer",
        "label": "CAIssuer",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "caSubject",
        "csName": "CASubject",
        "label": "CASubject",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "dlr-storage-locals",
    "wave": "W10",
    "group": "Đại lý, Bảo hiểm & CKS",
    "code": "DlrStorageLocal",
    "title": "Kho nội bộ đại lý (Dlr_StorageLocal)",
    "path": "/dlr-storage-locals",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "storageCode",
        "csName": "StorageCode",
        "label": "StorageCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "storageName",
        "csName": "StorageName",
        "label": "StorageName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "dls-dealer-customers",
    "wave": "W10",
    "group": "Đại lý, Bảo hiểm & CKS",
    "code": "DlsDealerCustomer",
    "title": "Khách hàng đại lý (DLS_DealerCustomer)",
    "path": "/dls-dealer-customers",
    "keyParam": "customerCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "CustomerCode",
        "label": "CustomerCode",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "FullName",
        "label": "FullName",
        "type": "text"
      },
      {
        "name": "PhoneNo",
        "label": "PhoneNo",
        "type": "text"
      },
      {
        "name": "IDCardNo",
        "label": "IDCardNo",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "customerCode",
        "csName": "CustomerCode",
        "label": "CustomerCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "fullName",
        "csName": "FullName",
        "label": "FullName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "fullNameEN",
        "csName": "FullNameEN",
        "label": "FullNameEN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "gender",
        "csName": "Gender",
        "label": "Gender",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "address",
        "csName": "Address",
        "label": "Address",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "PhoneNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "taxCode",
        "csName": "TaxCode",
        "label": "TaxCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "provinceName",
        "csName": "ProvinceName",
        "label": "ProvinceName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "districtCode",
        "csName": "DistrictCode",
        "label": "DistrictCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "districtName",
        "csName": "DistrictName",
        "label": "DistrictName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "customerBaseCode",
        "csName": "CustomerBaseCode",
        "label": "CustomerBaseCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "customerBaseName",
        "csName": "CustomerBaseName",
        "label": "CustomerBaseName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dateOfBirth",
        "csName": "DateOfBirth",
        "label": "DateOfBirth",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "email",
        "csName": "Email",
        "label": "Email",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "idCardType",
        "csName": "IDCardType",
        "label": "IDCardType",
        "type": "text",
        "required": false,
        "defaultVal": "CCCD"
      }
    ]
  },
  {
    "id": "sto-rearrange-cbs",
    "wave": "W10",
    "group": "Đại lý, Bảo hiểm & CKS",
    "code": "StoRearrangeCB",
    "title": "Điều chuyển kho đóng thùng (Sto_RearrangeCB)",
    "path": "/sto-rearrange-cbs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [
      "approve",
      "reject"
    ],
    "filters": [
      {
        "name": "StoRearCBNo",
        "label": "StoRearCBNo",
        "type": "text"
      },
      {
        "name": "RearCBStatus",
        "label": "RearCBStatus",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "InspectionDateFrom",
        "label": "InspectionDateFrom",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "stoRearCBNo",
        "csName": "StoRearCBNo",
        "label": "Số phiếu ĐC kho thùng",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "rearCBStatus",
        "label": "Trạng thái ĐC thùng",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate",
        "label": "Ngày duyệt",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy",
        "label": "Người duyệt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "sto-transp-req-dts",
    "wave": "W10",
    "group": "Đại lý, Bảo hiểm & CKS",
    "code": "StoTranspReqDT",
    "title": "Yêu cầu vận tải đóng thùng (Sto_TranspReq_DongThung)",
    "path": "/sto-transp-req-dts",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [
      "approve",
      "reject"
    ],
    "filters": [
      {
        "name": "TranspReqNo",
        "label": "TranspReqNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "TranspReqDtlStatus",
        "label": "TranspReqDtlStatus",
        "type": "text"
      },
      {
        "name": "RefOrdNo",
        "label": "RefOrdNo",
        "type": "text"
      },
      {
        "name": "TransporterCode",
        "label": "TransporterCode",
        "type": "text"
      },
      {
        "name": "TranspReqType",
        "label": "TranspReqType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "transpReqNo",
        "csName": "TranspReqNo",
        "label": "TranspReqNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": "HTCVN"
      },
      {
        "name": "transporterCode",
        "csName": "TransporterCode",
        "label": "TransporterCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "transporterName",
        "csName": "TransporterName",
        "label": "TransporterName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "transportContractNo",
        "csName": "TransportContractNo",
        "label": "TransportContractNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "fDealerCode",
        "csName": "FDealerCode",
        "label": "FDealerCode",
        "type": "text",
        "required": false,
        "defaultVal": "HTCVN"
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "pmt-transport-ins",
    "wave": "W10",
    "group": "Đại lý, Bảo hiểm & CKS",
    "code": "PmtTransportIns",
    "title": "Thanh toán bảo hiểm vận chuyển (Pmt_TransportIns)",
    "path": "/pmt-transport-ins",
    "keyParam": "transportInsNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve1",
      "approve2",
      "cancel"
    ],
    "filters": [
      {
        "name": "TransportInsNo",
        "label": "TransportInsNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "CreateDateTimeFrom",
        "label": "CreateDateTimeFrom",
        "type": "date"
      },
      {
        "name": "CreateDateTimeTo",
        "label": "CreateDateTimeTo",
        "type": "date"
      },
      {
        "name": "PmtMonth",
        "label": "PmtMonth",
        "type": "text"
      },
      {
        "name": "TransportInsStatus",
        "label": "TransportInsStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "transportInsNo",
        "csName": "TransportInsNo",
        "label": "TransportInsNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtMonth",
        "csName": "PmtMonth",
        "label": "PmtMonth",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtMonthView",
        "csName": "PmtMonthView",
        "label": "PmtMonthView",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "VAT",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "dlr-contracts",
    "wave": "W11",
    "group": "Hợp đồng, Hóa đơn TCG & Giải chấp",
    "code": "DlrContract",
    "title": "Hợp đồng bán lẻ (Dlr_Contract)",
    "path": "/dlr-contracts",
    "keyParam": "dlrContractNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve",
      "cancel"
    ],
    "filters": [
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "DlrContractNo",
        "label": "DlrContractNo",
        "type": "text"
      },
      {
        "name": "DlrContractNoUser",
        "label": "DlrContractNoUser",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "FullName",
        "label": "FullName",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "dlrContractNo",
        "csName": "DlrContractNo",
        "label": "DlrContractNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dlrContractNoUser",
        "csName": "DlrContractNoUser",
        "label": "DlrContractNoUser",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "areaNameDealer",
        "csName": "AreaNameDealer",
        "label": "AreaNameDealer",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "salesGroupType",
        "csName": "SalesGroupType",
        "label": "SalesGroupType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "salesType",
        "csName": "SalesType",
        "label": "SalesType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagBanNgang",
        "csName": "FlagBanNgang",
        "label": "FlagBanNgang",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCodeBuyer",
        "csName": "DealerCodeBuyer",
        "label": "DealerCodeBuyer",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "customerCode",
        "csName": "CustomerCode",
        "label": "CustomerCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "fullName",
        "csName": "FullName",
        "label": "FullName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "address",
        "csName": "Address",
        "label": "Address",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "PhoneNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "idCardNo",
        "csName": "IDCardNo",
        "label": "IDCardNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "smCode",
        "csName": "SMCode",
        "label": "SMCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "smName",
        "csName": "SMName",
        "label": "SMName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtType",
        "csName": "PmtType",
        "label": "PmtType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bankCode",
        "csName": "BankCode",
        "label": "BankCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bankName",
        "csName": "BankName",
        "label": "BankName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "dlr-ctr-cancel-bank-mds",
    "wave": "W11",
    "group": "Hợp đồng, Hóa đơn TCG & Giải chấp",
    "code": "DlrCtrCancelBankMD",
    "title": "Hủy HĐ NHBL MĐ (DMS40_DlrCtr_CancelBankMD)",
    "path": "/dlr-ctr-cancel-bank-mds",
    "keyParam": "cancelBankMDNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "bank-approve",
      "bank-reject",
      "approve",
      "reject"
    ],
    "filters": [
      {
        "name": "CancelBankMDNo",
        "label": "CancelBankMDNo",
        "type": "text"
      },
      {
        "name": "CreateDTimeFrom",
        "label": "CreateDTimeFrom",
        "type": "date"
      },
      {
        "name": "CreateDTimeTo",
        "label": "CreateDTimeTo",
        "type": "date"
      },
      {
        "name": "DlrCtrNo",
        "label": "DlrCtrNo",
        "type": "text"
      },
      {
        "name": "BankCodeMD",
        "label": "BankCodeMD",
        "type": "text"
      },
      {
        "name": "CancelBankMDStatus",
        "label": "CancelBankMDStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "cancelBankMDNo",
        "csName": "CancelBankMDNo",
        "label": "CancelBankMDNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dlrCtrNo",
        "csName": "DlrCtrNo",
        "label": "DlrCtrNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "bankCodeMD",
        "csName": "BankCodeMD",
        "label": "BankCodeMD",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mbBankName",
        "csName": "MBBankName",
        "label": "MBBankName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remarkDlr",
        "csName": "RemarkDlr",
        "label": "RemarkDlr",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "ord-performance-invoices",
    "wave": "W11",
    "group": "Hợp đồng, Hóa đơn TCG & Giải chấp",
    "code": "OrdPerformanceInvoice",
    "title": "Performance Invoice (Ord_PerformanceInvoice)",
    "path": "/ord-performance-invoices",
    "keyParam": "refNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "RefNo",
        "label": "RefNo",
        "type": "text"
      },
      {
        "name": "OrderMonth",
        "label": "OrderMonth",
        "type": "text"
      },
      {
        "name": "ProductionMonth",
        "label": "ProductionMonth",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "OrderMonthFrom",
        "label": "OrderMonthFrom",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "refNo",
        "csName": "RefNo",
        "label": "RefNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "orderMonth",
        "csName": "OrderMonth",
        "label": "OrderMonth",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "productionMonth",
        "csName": "ProductionMonth",
        "label": "ProductionMonth",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "expectedMonth",
        "csName": "ExpectedMonth",
        "label": "ExpectedMonth",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagAutoPL",
        "csName": "FlagAutoPL",
        "label": "FlagAutoPL",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "ord-order-plan-htmvs",
    "wave": "W11",
    "group": "Hợp đồng, Hóa đơn TCG & Giải chấp",
    "code": "OrdOrderPlanHTMV",
    "title": "Kế hoạch đặt hàng HTMV (Ord_OrderPlan_HTMV)",
    "path": "/ord-order-plan-htmvs",
    "keyParam": "orderPlanNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "OrderPlanNo",
        "label": "OrderPlanNo",
        "type": "text"
      },
      {
        "name": "FlagIsMonth",
        "label": "FlagIsMonth",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "orderPlanNo",
        "csName": "OrderPlanNo",
        "label": "Số KH đặt hàng HTMV",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "periodDate",
        "csName": "PeriodDate",
        "label": "Kỳ đặt hàng",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagIsMonth",
        "csName": "FlagIsMonth",
        "label": "Kế hoạch tháng (1/0)",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo KH",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "updateDTime",
        "label": "Ngày cập nhật KH",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "updateBy",
        "label": "Người sửa KH",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pdi-vins",
    "wave": "W11",
    "group": "Hợp đồng, Hóa đơn TCG & Giải chấp",
    "code": "PDIVIN",
    "title": "Quản lý PDI VIN (PDI_VIN)",
    "path": "/pdi-vins",
    "keyParam": "vin",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "OrderNoMMSDelivery",
        "label": "OrderNoMMSDelivery",
        "type": "text"
      },
      {
        "name": "OrderNoMMS",
        "label": "OrderNoMMS",
        "type": "text"
      },
      {
        "name": "OrdCategoryTypeMMS",
        "label": "OrdCategoryTypeMMS",
        "type": "text"
      },
      {
        "name": "OrdCategoryTypeMMSDelivery",
        "label": "OrdCategoryTypeMMSDelivery",
        "type": "text"
      },
      {
        "name": "OrdMonthMMSDelivery",
        "label": "OrdMonthMMSDelivery",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "vin",
        "csName": "VIN",
        "label": "VIN",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorCode",
        "csName": "ColorCode",
        "label": "ColorCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorName",
        "csName": "ColorName",
        "label": "ColorName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "orderNoMMS",
        "csName": "OrderNoMMS",
        "label": "OrderNoMMS",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "ordCategoryTypeMMS",
        "csName": "OrdCategoryTypeMMS",
        "label": "OrdCategoryTypeMMS",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "ordMonthMMS",
        "csName": "OrdMonthMMS",
        "label": "OrdMonthMMS",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "orderNoMMSDelivery",
        "csName": "OrderNoMMSDelivery",
        "label": "OrderNoMMSDelivery",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "ordCategoryTypeMMSDelivery",
        "csName": "OrdCategoryTypeMMSDelivery",
        "label": "OrdCategoryTypeMMSDelivery",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "ordMonthMMSDelivery",
        "csName": "OrdMonthMMSDelivery",
        "label": "OrdMonthMMSDelivery",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "engineNo",
        "csName": "EngineNo",
        "label": "EngineNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "keyNo",
        "csName": "KeyNo",
        "label": "KeyNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "vinYear",
        "csName": "VINYear",
        "label": "VINYear",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "refNo",
        "csName": "RefNo",
        "label": "RefNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "workOrderNo",
        "csName": "WorkOrderNo",
        "label": "WorkOrderNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "rd-req-invoices",
    "wave": "W11",
    "group": "Hợp đồng, Hóa đơn TCG & Giải chấp",
    "code": "RDReqInvoice",
    "title": "Đề nghị giao hồ sơ RD (RD_ReqInvoice)",
    "path": "/rd-req-invoices",
    "keyParam": "reqIvNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve"
    ],
    "filters": [
      {
        "name": "ReqIVNo",
        "label": "ReqIVNo",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "ReqIVStatus",
        "label": "ReqIVStatus",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "reqIVNo",
        "csName": "ReqIVNo",
        "label": "Số ĐN giao HS VAT RD",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "reqIVStatus",
        "label": "Trạng thái YC hồ sơ",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "dmReqStatus",
        "label": "TT Giải chấp liên kết",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo đề nghị",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate",
        "label": "Ngày duyệt",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy",
        "label": "Người duyệt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "rd-req-redeems",
    "wave": "W11",
    "group": "Hợp đồng, Hóa đơn TCG & Giải chấp",
    "code": "RDReqRedeem",
    "title": "Đề nghị giải chấp RD (RD_ReqRedeem)",
    "path": "/rd-req-redeems",
    "keyParam": "reqDmNo",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve"
    ],
    "filters": [
      {
        "name": "ReqDMNo",
        "label": "ReqDMNo",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "DMReqStatus",
        "label": "DMReqStatus",
        "type": "text"
      },
      {
        "name": "ApprovedDateFrom",
        "label": "ApprovedDateFrom",
        "type": "date"
      },
      {
        "name": "ApprovedDateTo",
        "label": "ApprovedDateTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "reqDMNo",
        "csName": "ReqDMNo",
        "label": "Số ĐN giải chấp RD",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dmReqStatus",
        "label": "Trạng thái giải chấp",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createdDate",
        "label": "Ngày đề nghị",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "approvedDate",
        "label": "Ngày duyệt giải chấp",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "approvedBy",
        "label": "Người duyệt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "vat-tcg-invoices",
    "wave": "W11",
    "group": "Hợp đồng, Hóa đơn TCG & Giải chấp",
    "code": "VATTCGInvoice",
    "title": "Hóa đơn VAT TCG (VAT_TCGInvoice)",
    "path": "/vat-tcg-invoices",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "TCGInvoiceCode",
        "label": "TCGInvoiceCode",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "TCGInvoiceDateFrom",
        "label": "TCGInvoiceDateFrom",
        "type": "date"
      },
      {
        "name": "TCGInvoiceDateTo",
        "label": "TCGInvoiceDateTo",
        "type": "date"
      },
      {
        "name": "TCGInvoiceNo",
        "label": "TCGInvoiceNo",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "tcgInvoiceCode",
        "csName": "TCGInvoiceCode",
        "label": "TCGInvoiceCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagisHTC",
        "csName": "FlagisHTC",
        "label": "FlagisHTC",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagNotCheckDocReq",
        "csName": "FlagNotCheckDocReq",
        "label": "FlagNotCheckDocReq",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "invoiceIDCode",
        "csName": "InvoiceIDCode",
        "label": "InvoiceIDCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "invoiceIDType",
        "csName": "InvoiceIDType",
        "label": "InvoiceIDType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sourceInvoiceCode",
        "csName": "SourceInvoiceCode",
        "label": "SourceInvoiceCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sourceInvoiceName",
        "csName": "SourceInvoiceName",
        "label": "SourceInvoiceName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "invoiceAdjType",
        "csName": "InvoiceAdjType",
        "label": "InvoiceAdjType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "refNo",
        "csName": "RefNo",
        "label": "RefNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "adj_DeleteReason",
        "csName": "Adj_DeleteReason",
        "label": "Adj_DeleteReason",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "VAT",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "donViBan",
        "csName": "DonViBan",
        "label": "DonViBan",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "donViBan_MaSoThue",
        "csName": "DonViBan_MaSoThue",
        "label": "DonViBan_MaSoThue",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "muaHang_Ten",
        "csName": "MuaHang_Ten",
        "label": "MuaHang_Ten",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "muaHang_DonVi",
        "csName": "MuaHang_DonVi",
        "label": "MuaHang_DonVi",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "muaHang_MST",
        "csName": "MuaHang_MST",
        "label": "MuaHang_MST",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "sto-transp-req-nbs",
    "wave": "W12",
    "group": "Kế hoạch SX, Quota & Chính sách",
    "code": "StoTranspReqNB",
    "title": "YCVT Nội bộ (Sto_TranspReqNB)",
    "path": "/sto-transp-req-nbs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [
      "approve",
      "reject"
    ],
    "filters": [
      {
        "name": "TranspReqNo",
        "label": "TranspReqNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "TranspReqDtlStatus",
        "label": "TranspReqDtlStatus",
        "type": "text"
      },
      {
        "name": "RefOrdNo",
        "label": "RefOrdNo",
        "type": "text"
      },
      {
        "name": "TransporterCode",
        "label": "TransporterCode",
        "type": "text"
      },
      {
        "name": "TranspReqType",
        "label": "TranspReqType",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "transpReqNo",
        "csName": "TranspReqNo",
        "label": "TranspReqNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": "HTCVN"
      },
      {
        "name": "transporterCode",
        "csName": "TransporterCode",
        "label": "TransporterCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "transporterName",
        "csName": "TransporterName",
        "label": "TransporterName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "transportContractNo",
        "csName": "TransportContractNo",
        "label": "TransportContractNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "fDealerCode",
        "csName": "FDealerCode",
        "label": "FDealerCode",
        "type": "text",
        "required": false,
        "defaultVal": "HTCVN"
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "sto-transp-req-ths",
    "wave": "W12",
    "group": "Kế hoạch SX, Quota & Chính sách",
    "code": "StoTranspReqTH",
    "title": "YCVT Thu hồi (Sto_TranspReqTH)",
    "path": "/sto-transp-req-ths",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [
      "approve",
      "reject"
    ],
    "filters": [
      {
        "name": "TranspReqNo",
        "label": "TranspReqNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "TranspReqDtlStatus",
        "label": "TranspReqDtlStatus",
        "type": "text"
      },
      {
        "name": "RefOrdNo",
        "label": "RefOrdNo",
        "type": "text"
      },
      {
        "name": "TransporterCode",
        "label": "TransporterCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "transpReqNo",
        "csName": "TranspReqNo",
        "label": "TranspReqNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "transporterCode",
        "csName": "TransporterCode",
        "label": "TransporterCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "transporterName",
        "csName": "TransporterName",
        "label": "TransporterName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "transportContractNo",
        "csName": "TransportContractNo",
        "label": "TransportContractNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "fDealerCode",
        "csName": "FDealerCode",
        "label": "FDealerCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "spl-sp-support-retails",
    "wave": "W12",
    "group": "Kế hoạch SX, Quota & Chính sách",
    "code": "SPLSPSupportRetail",
    "title": "Hỗ trợ bán lẻ (SPL_SPSupportRetail)",
    "path": "/spl-sp-support-retails",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "SPSRCode",
        "label": "SPSRCode",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "SPNo",
        "label": "SPNo",
        "type": "text"
      },
      {
        "name": "DateSupport",
        "label": "DateSupport",
        "type": "date"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "spsrCode",
        "label": "Mã chương trình HTBL",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "vin",
        "label": "Số VIN",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "modelCode",
        "label": "Mã Model",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "specCode",
        "label": "Mã Spec",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "spNo",
        "label": "Số phiếu chính sách",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "prDiscountNo",
        "label": "Số ĐN chiết khấu",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "amountSupport",
        "label": "Số tiền hỗ trợ",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "amountHTCAppr",
        "label": "HTV phê duyệt (VNĐ)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "htcInvoiceNo",
        "label": "Số HĐ HTC",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "dateSupport",
        "label": "Ngày hỗ trợ",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "hr-salesman-violates",
    "wave": "W12",
    "group": "Kế hoạch SX, Quota & Chính sách",
    "code": "HRSalesManViolate",
    "title": "Vi phạm NVBH (HR_SalesManViolate)",
    "path": "/hr-salesman-violates",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "SMHyundaiCode",
        "label": "SMHyundaiCode",
        "type": "text"
      },
      {
        "name": "SMName",
        "label": "SMName",
        "type": "text"
      },
      {
        "name": "IdentityCardNo",
        "label": "IdentityCardNo",
        "type": "text"
      },
      {
        "name": "SMPhoneNo",
        "label": "SMPhoneNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "ViolateNumber",
        "label": "ViolateNumber",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "smCode",
        "csName": "SMCode",
        "label": "SMCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "smHyundaiCode",
        "csName": "SMHyundaiCode",
        "label": "SMHyundaiCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "violateTypeId",
        "csName": "ViolateTypeId",
        "label": "ViolateTypeId",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "violateDateStart",
        "csName": "ViolateDateStart",
        "label": "ViolateDateStart",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "violateDateEnd",
        "csName": "ViolateDateEnd",
        "label": "ViolateDateEnd",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mng-quotas",
    "wave": "W12",
    "group": "Kế hoạch SX, Quota & Chính sách",
    "code": "MngQuota",
    "title": "Quản lý Quota (Mng_Quota)",
    "path": "/mng-quotas",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "SpecCode",
        "label": "SpecCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "qtyQuota",
        "csName": "QtyQuota",
        "label": "QtyQuota",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "md_DealerName",
        "csName": "md_DealerName",
        "label": "md_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcm_ModelCode",
        "csName": "mcm_ModelCode",
        "label": "mcm_ModelCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcm_ModelName",
        "csName": "mcm_ModelName",
        "label": "mcm_ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcs_SpecDescription",
        "csName": "mcs_SpecDescription",
        "label": "mcs_SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mng-device-cars",
    "wave": "W12",
    "group": "Kế hoạch SX, Quota & Chính sách",
    "code": "MngDeviceCar",
    "title": "Quản lý Thiết bị xe (Mng_Device_Car)",
    "path": "/mng-device-cars",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "InputInvoiceNo",
        "label": "InputInvoiceNo",
        "type": "text"
      },
      {
        "name": "DeviceTypeCode",
        "label": "DeviceTypeCode",
        "type": "text"
      },
      {
        "name": "InputInvoiceDateFrom",
        "label": "InputInvoiceDateFrom",
        "type": "date"
      },
      {
        "name": "InputInvoiceDateTo",
        "label": "InputInvoiceDateTo",
        "type": "date"
      },
      {
        "name": "StoreDateFrom",
        "label": "StoreDateFrom",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "vin",
        "csName": "VIN",
        "label": "VIN",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "deviceTypeCode",
        "csName": "DeviceTypeCode",
        "label": "DeviceTypeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorCode",
        "csName": "ColorCode",
        "label": "ColorCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorName",
        "csName": "ColorName",
        "label": "ColorName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "inputInvoiceNo",
        "csName": "InputInvoiceNo",
        "label": "InputInvoiceNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "inputInvoiceDate",
        "csName": "InputInvoiceDate",
        "label": "InputInvoiceDate",
        "type": "date",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mms-mnf-pl-orders",
    "wave": "W12",
    "group": "Kế hoạch SX, Quota & Chính sách",
    "code": "MMSMnfPlOrder",
    "title": "Kế hoạch Đặt hàng SX (MMS_MnfPl_Order)",
    "path": "/mms-mnf-pl-orders",
    "keyParam": "orderNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": true,
    "actions": [
      "approve"
    ],
    "filters": [
      {
        "name": "OrderNo",
        "label": "OrderNo",
        "type": "text"
      },
      {
        "name": "OrdMonth",
        "label": "OrdMonth",
        "type": "text"
      },
      {
        "name": "OrdType",
        "label": "OrdType",
        "type": "text"
      },
      {
        "name": "OrderStatus",
        "label": "OrderStatus",
        "type": "text"
      },
      {
        "name": "SpecCode",
        "label": "SpecCode",
        "type": "text"
      },
      {
        "name": "CreateDTimeFrom",
        "label": "CreateDTimeFrom",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "orderNo",
        "csName": "OrderNo",
        "label": "OrderNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "ordCategoryType",
        "csName": "OrdCategoryType",
        "label": "OrdCategoryType",
        "type": "text",
        "required": true,
        "defaultVal": "MTO"
      },
      {
        "name": "ordType",
        "csName": "OrdType",
        "label": "OrdType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "ordMonth",
        "csName": "OrdMonth",
        "label": "OrdMonth",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mms-qc-doc-reqs",
    "wave": "W12",
    "group": "Kế hoạch SX, Quota & Chính sách",
    "code": "MMSQCDocReq",
    "title": "Đề nghị giao HS QC (MMS_QC_DocReq)",
    "path": "/mms-qc-doc-reqs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [
      "approve",
      "cancel"
    ],
    "filters": [
      {
        "name": "DocReqNo",
        "label": "DocReqNo",
        "type": "text"
      },
      {
        "name": "DocReqStatus",
        "label": "DocReqStatus",
        "type": "text"
      },
      {
        "name": "DocReqDtlStatus",
        "label": "DocReqDtlStatus",
        "type": "text"
      },
      {
        "name": "VinReal",
        "label": "VinReal",
        "type": "text"
      },
      {
        "name": "OriginNo",
        "label": "OriginNo",
        "type": "text"
      },
      {
        "name": "FGFormNo",
        "label": "FGFormNo",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "docReqNo",
        "csName": "DocReqNo",
        "label": "Số YC giao HS QC MMS",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "docReqStatus",
        "label": "Trạng thái YC HS QC",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "apprDTime",
        "label": "Ngày duyệt",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "apprBy",
        "label": "Người duyệt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "luDTime",
        "label": "Ngày cập nhật MMS",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "luBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "dlr-ctm-visits",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "DlrCtmVisit",
    "title": "Khách hàng ghé thăm (DLR_CtmVisit)",
    "path": "/dlr-ctm-visits",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": true,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "Gender",
        "label": "Gender",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "VisitDateFrom",
        "label": "VisitDateFrom",
        "type": "date"
      },
      {
        "name": "VisitDateTo",
        "label": "VisitDateTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "ctmVisitCode",
        "csName": "CtmVisitCode",
        "label": "CtmVisitCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "gender",
        "csName": "Gender",
        "label": "Gender",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "rangeAgeCode",
        "csName": "RangeAgeCode",
        "label": "RangeAgeCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "visitDTime",
        "csName": "VisitDTime",
        "label": "VisitDTime",
        "type": "date",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "dlr-ctr-payment-types",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "DlrCtrPaymentType",
    "title": "Phương thức thanh toán (DlrCtr_PaymentType)",
    "path": "/dlr-ctr-payment-types",
    "keyParam": "dcpType",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DCPType",
        "label": "DCPType",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dcpType",
        "csName": "DCPType",
        "label": "Mã phương thức TT",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dcpTypeName",
        "csName": "DCPTypeName",
        "label": "Tên phương thức thanh toán",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "paymentCategory",
        "label": "Nhóm thanh toán",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hợp đồng đại lý B2B"
      },
      {
        "name": "settlementMode",
        "label": "Cơ chế tất toán",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Chuyển khoản / BLNH"
      },
      {
        "name": "id",
        "label": "Mã hệ thống",
        "type": "number",
        "readOnly": true
      }
    ]
  },
  {
    "id": "dlr-contract-form-prints",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "DlrContractFormPrints",
    "title": "DlrContractFormPrints",
    "path": "/dlr-contract-form-prints",
    "keyParam": "tempPrint",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "TempPrintType",
        "label": "TempPrintType",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "tempPrint",
        "csName": "TempPrint",
        "label": "TempPrint",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "tempPrintType",
        "csName": "TempPrintType",
        "label": "TempPrintType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "tempPrintName",
        "csName": "TempPrintName",
        "label": "TempPrintName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "tempPrintBody",
        "csName": "TempPrintBody",
        "label": "TempPrintBody",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "dls-log-car-svs",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "DLSLogCarSv",
    "title": "Nhật ký dịch vụ xe (DLS_LogCarSv)",
    "path": "/dls-log-car-svs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "DealNo",
        "label": "DealNo",
        "type": "text"
      },
      {
        "name": "CreatedDateTimeFrom",
        "label": "CreatedDateTimeFrom",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealNo",
        "csName": "DealNo",
        "label": "DealNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "carId",
        "csName": "CarId",
        "label": "CarId",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vin",
        "csName": "VIN",
        "label": "VIN",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "funcCode",
        "csName": "FuncCode",
        "label": "FuncCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "errCode",
        "csName": "ErrCode",
        "label": "ErrCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "hr-salesman-of-months",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "HRSalesManOfMonth",
    "title": "Chốt NVBH theo tháng (HR_SalesManOfMonth)",
    "path": "/hr-salesman-of-months",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "HRMonth",
        "label": "HRMonth",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "hrMonth",
        "csName": "HRMonth",
        "label": "Tháng chốt nhân sự (YYYY-MM)",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "qtySMWorking",
        "label": "Số NV đang làm việc",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "qtySMNoWorking",
        "label": "Số NV nghỉ việc",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "createdDateTime",
        "label": "Thời điểm chốt kỳ",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người chốt",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mng-report-data-months",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "MngReportDataMonth",
    "title": "Dữ liệu báo cáo tháng (Mng_ReportData_Month)",
    "path": "/mng-report-data-months",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "RptMonth",
        "label": "RptMonth",
        "type": "text"
      },
      {
        "name": "RptName",
        "label": "RptName",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "rptMonth",
        "csName": "RptMonth",
        "label": "Tháng báo cáo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "rptName",
        "csName": "RptName",
        "label": "Tên báo cáo tổng hợp",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "filePath",
        "csName": "FilePath",
        "label": "Đường dẫn tệp",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "filePathDtl",
        "csName": "FilePathDtl",
        "label": "Đường dẫn tệp chi tiết",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "autoID",
        "label": "Mã tự tăng",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "reportScope",
        "label": "Kỳ tổng hợp BI/DMS",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Báo cáo quản trị tháng"
      },
      {
        "name": "storageBucket",
        "label": "Kho lưu trữ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "DMS Archive"
      }
    ]
  },
  {
    "id": "st-min-inv-balances",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "StMinInvBalance",
    "title": "Định mức tồn tối thiểu (St_MinInvBalance)",
    "path": "/st-min-inv-balances",
    "keyParam": "stMinInvNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "FlagAllDealer",
        "label": "FlagAllDealer",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "stMinInvNo",
        "csName": "StMinInvNo",
        "label": "Số QĐ định mức tồn",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "totalQty",
        "csName": "TotalQty",
        "label": "Tổng định mức tồn",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagAllDealer",
        "csName": "FlagAllDealer",
        "label": "Áp dụng toàn đại lý",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo định mức",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "inactiveDTime",
        "label": "Ngày ngưng hiệu lực",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "sto-storage-transactions",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "StoStorageTransaction",
    "title": "Giao dịch kho VIN (Sto_StorageTransaction)",
    "path": "/sto-storage-transactions",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "RefNo",
        "label": "RefNo",
        "type": "text"
      },
      {
        "name": "RefType",
        "label": "RefType",
        "type": "text"
      },
      {
        "name": "StorageCode",
        "label": "StorageCode",
        "type": "text"
      },
      {
        "name": "StorageCodeTo",
        "label": "StorageCodeTo",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "vin",
        "csName": "VIN",
        "label": "VIN",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "refNo",
        "csName": "RefNo",
        "label": "RefNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "refType",
        "csName": "RefType",
        "label": "RefType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "storageCode",
        "csName": "StorageCode",
        "label": "StorageCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "storageCodeTo",
        "csName": "StorageCodeTo",
        "label": "StorageCodeTo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dTimeFrom",
        "csName": "DTimeFrom",
        "label": "DTimeFrom",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dTimeTo",
        "csName": "DTimeTo",
        "label": "DTimeTo",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "refNoTo",
        "csName": "RefNoTo",
        "label": "RefNoTo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "wo-schedules",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "WOSchedule",
    "title": "Kế hoạch sản xuất Work Order (WO_Schedule)",
    "path": "/wo-schedules",
    "keyParam": "createdDate",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "WorkOrderNo",
        "label": "WorkOrderNo",
        "type": "text"
      },
      {
        "name": "SpecCode",
        "label": "SpecCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "createdDate",
        "csName": "CreatedDate",
        "label": "Ngày kế hoạch",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "filePath",
        "csName": "FilePath",
        "label": "Đường dẫn tệp",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdBy",
        "label": "Người tạo lịch WO",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "plantScope",
        "label": "Nhà máy áp dụng",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTMV Ninh Bình"
      },
      {
        "name": "scheduleHorizon",
        "label": "Chu kỳ kế hoạch",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Tuần / Tháng"
      },
      {
        "name": "id",
        "label": "Mã lịch SX",
        "type": "number",
        "readOnly": true
      }
    ]
  },
  {
    "id": "map-sg-sos",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "MapSGSO",
    "title": "Phân quyền Nhóm - Chức năng (Map_SG_SO)",
    "path": "/map-sg-sos",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "GroupCode",
        "label": "GroupCode",
        "type": "text"
      },
      {
        "name": "ObjectCode",
        "label": "ObjectCode",
        "type": "text"
      },
      {
        "name": "BizUserType",
        "label": "BizUserType",
        "type": "text"
      },
      {
        "name": "so_ObjectType",
        "label": "so_ObjectType",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "groupCode",
        "label": "Mã nhóm quyền",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "sg_GroupName",
        "label": "Tên nhóm quyền",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "objectCode",
        "label": "Mã chức năng/màn hình",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "so_ObjectName",
        "label": "Tên chức năng",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "so_ObjectType",
        "label": "Loại đối tượng",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "so_ServiceCode",
        "label": "Dịch vụ / Module",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "so_FlagExecModal",
        "label": "Mở dạng Modal",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "so_FlagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "bizUserType",
        "label": "Loại User (HTV/ĐL)",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "map-sg-sus",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "MapSGSU",
    "title": "Phân quyền Nhóm - Người dùng (Map_SG_SU)",
    "path": "/map-sg-sus",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "GroupCode",
        "label": "GroupCode",
        "type": "text"
      },
      {
        "name": "UserCode",
        "label": "UserCode",
        "type": "text"
      },
      {
        "name": "PartnerCode",
        "label": "PartnerCode",
        "type": "text"
      },
      {
        "name": "sg_FlagActive",
        "label": "sg_FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "groupCode",
        "label": "Mã nhóm quyền",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "sg_GroupName",
        "label": "Tên nhóm quyền",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "userCode",
        "label": "Tên đăng nhập (UserCode)",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "su_UserName",
        "label": "Họ tên người dùng",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "partnerCode",
        "label": "Mã Đại lý / Đối tác",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "sg_FlagActive",
        "label": "Nhóm hoạt động",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "auto-mapvin-storage-rates",
    "wave": "W13",
    "group": "Vận hành Đại lý & MapVIN",
    "code": "AutoMapVINStorageRate",
    "title": "Tỷ lệ MapVIN theo kho (Auto_MapVIN_StorageRate)",
    "path": "/auto-mapvin-storage-rates",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "StorageCode",
        "label": "StorageCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "SpecCode",
        "label": "SpecCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "storageCode",
        "csName": "StorageCode",
        "label": "StorageCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorExtCode",
        "csName": "ColorExtCode",
        "label": "ColorExtCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorExtNameVN",
        "csName": "ColorExtNameVN",
        "label": "ColorExtNameVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mbtVal",
        "csName": "MBTVal",
        "label": "MBTVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mbVal",
        "csName": "MBVal",
        "label": "MBVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mtVal",
        "csName": "MTVal",
        "label": "MTVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mnVal",
        "csName": "MNVal",
        "label": "MNVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "auto-mapvin-distribution-sum-rates",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "AutoMapVINDistributionSumRate",
    "title": "Tỷ lệ phân bổ tổng hợp MapVIN (Auto_MapVIN_DistributionSumRate)",
    "path": "/auto-mapvin-distribution-sum-rates",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "SpecCode",
        "label": "SpecCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorExtCode",
        "csName": "ColorExtCode",
        "label": "ColorExtCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorExtNameVN",
        "csName": "ColorExtNameVN",
        "label": "ColorExtNameVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mbVal",
        "csName": "MBVal",
        "label": "MBVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mtVal",
        "csName": "MTVal",
        "label": "MTVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mnVal",
        "csName": "MNVal",
        "label": "MNVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "dlr-contract-dtl-his",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "DlrContractDtlHis",
    "title": "Lịch sử chi tiết hợp đồng bán lẻ (Dlr_ContractDtlHis)",
    "path": "/dlr-contract-dtl-his",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "DlrContractNo",
        "label": "DlrContractNo",
        "type": "text"
      },
      {
        "name": "DlrContractNoUser",
        "label": "DlrContractNoUser",
        "type": "text"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CreatedDateTo",
        "label": "CreatedDateTo",
        "type": "date"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dlrContractNo",
        "csName": "DlrContractNo",
        "label": "DlrContractNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dlrContractNoUser",
        "csName": "DlrContractNoUser",
        "label": "DlrContractNoUser",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "fullName",
        "csName": "FullName",
        "label": "FullName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "versionDTimeCurr",
        "csName": "VersionDTimeCurr",
        "label": "VersionDTimeCurr",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "updateBy",
        "csName": "UpdateBy",
        "label": "UpdateBy",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "userName",
        "csName": "UserName",
        "label": "UserName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorCode",
        "csName": "ColorCode",
        "label": "ColorCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorPairVn",
        "csName": "ColorPairVn",
        "label": "ColorPairVn",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorPairEn",
        "csName": "ColorPairEn",
        "label": "ColorPairEn",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "qty",
        "csName": "Qty",
        "label": "Qty",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "contractUpdateType",
        "csName": "ContractUpdateType",
        "label": "ContractUpdateType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dlvExpectedDate",
        "csName": "DlvExpectedDate",
        "label": "DlvExpectedDate",
        "type": "date",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "rq-banking-transactions",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "RQBankingTransactions",
    "title": "Yêu cầu giao dịch ngân hàng (RQ_BankingTransactions)",
    "path": "/rq-banking-transactions",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [
      "cancel"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "RQ_BankingTransNo",
        "label": "RQ_BankingTransNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "BankCode",
        "label": "BankCode",
        "type": "text"
      },
      {
        "name": "RefBankCode",
        "label": "RefBankCode",
        "type": "text"
      },
      {
        "name": "BkTransStatus",
        "label": "BkTransStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "rq_BankingTransNo",
        "csName": "RQ_BankingTransNo",
        "label": "RQ_BankingTransNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "md_DealerName",
        "csName": "MD_DealerName",
        "label": "MD_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "md_TaxCode",
        "csName": "MD_TaxCode",
        "label": "MD_TaxCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bankCode",
        "csName": "BankCode",
        "label": "BankCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mb_BankName",
        "csName": "MB_BankName",
        "label": "MB_BankName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bizResNumber",
        "csName": "BizResNumber",
        "label": "BizResNumber",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "rec-creta-fl-award-minutes",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "RecCretaFLAwardMinutes",
    "title": "Biên bản Creta FL (Rec_CretaFLAwardMinutes)",
    "path": "/rec-creta-fl-award-minutes",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": false,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject",
      "cancel"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "CretaFLAwardMinutesNo",
        "label": "CretaFLAwardMinutesNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "MemberCode",
        "label": "MemberCode",
        "type": "text"
      },
      {
        "name": "LicensePlate",
        "label": "LicensePlate",
        "type": "text"
      },
      {
        "name": "Status",
        "label": "Status",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "cretaFLAwardMinutesNo",
        "csName": "CretaFLAwardMinutesNo",
        "label": "Số BB Creta FL",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "Tên Đại lý",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "cretaFLAwardMinutesStatus",
        "label": "Trạng thái BB",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày lập BB",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người lập",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "app1DTime",
        "label": "Ngày duyệt 1",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "app2DTime",
        "label": "Ngày duyệt 2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "dlSignDTime",
        "label": "Ngày ĐL ký CKS",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "fileName",
        "label": "Tệp biên bản",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "rec-dl-confirm-tvbh-award-minutes",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "RecDLConfirmTVBHAwardMinutes",
    "title": "Biên bản ĐL xác nhận TVBH (Rec_DLConfirmTVBHAwardMinutes)",
    "path": "/rec-dl-confirm-tvbh-award-minutes",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": false,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject",
      "cancel"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DLConfirmTVBHAwardMinutesNo",
        "label": "DLConfirmTVBHAwardMinutesNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "SMName",
        "label": "SMName",
        "type": "text"
      },
      {
        "name": "SMPhoneNo",
        "label": "SMPhoneNo",
        "type": "text"
      },
      {
        "name": "IdentityCardNo",
        "label": "IdentityCardNo",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "dlConfirmTVBHAwardMinutesNo",
        "csName": "DLConfirmTVBHAwardMinutesNo",
        "label": "Số BB ĐL XN TVBH",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "Tên Đại lý",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dlConfirmTVBHAwardMinutesStatus",
        "label": "Trạng thái BB ĐL",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "app1DTime",
        "label": "Ngày duyệt 1",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "app2DTime",
        "label": "Ngày duyệt 2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "finishDTime",
        "label": "Ngày hoàn tất",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "fileName",
        "label": "Tệp biên bản ĐL",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "rec-htv-confirm-tvbh-award-minutes",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "RecHTVConfirmTVBHAwardMinutes",
    "title": "Biên bản HTV xác nhận TVBH (Rec_HTVConfirmTVBHAwardMinutes)",
    "path": "/rec-htv-confirm-tvbh-award-minutes",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": false,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject",
      "cancel"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "HTVConfirmTVBHAwardMinutesNo",
        "label": "HTVConfirmTVBHAwardMinutesNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "RefNo",
        "label": "RefNo",
        "type": "text"
      },
      {
        "name": "Status",
        "label": "Status",
        "type": "text"
      },
      {
        "name": "CreateDTimeFrom",
        "label": "CreateDTimeFrom",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "htvConfirmTVBHAwardMinutesNo",
        "csName": "HTVConfirmTVBHAwardMinutesNo",
        "label": "Số BB HTV XN TVBH",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "htvConfirmTVBHAwardMinutesStatus",
        "label": "Trạng thái BB HTV",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày lập BB",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người lập",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "app1DTime",
        "label": "Ngày duyệt C1",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "app1By",
        "label": "Người duyệt C1",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "app2DTime",
        "label": "Ngày duyệt C2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "finishDTime",
        "label": "Ngày hoàn tất",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "fileName",
        "label": "Tệp biên bản",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "rec-sale-award-minutes",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "RecSaleAwardMinutes",
    "title": "Biên bản trao thưởng bán hàng (Rec_SaleAwardMinutes)",
    "path": "/rec-sale-award-minutes",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": false,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "finish",
      "reject",
      "cancel"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "SaleAwardMinutesNo",
        "label": "SaleAwardMinutesNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "DocumentNo",
        "label": "DocumentNo",
        "type": "text"
      },
      {
        "name": "CarId",
        "label": "CarId",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "saleAwardMinutesNo",
        "csName": "SaleAwardMinutesNo",
        "label": "Số BB trao thưởng BH",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "Mã Đại lý",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "Tên Đại lý",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "saleAwardMinutesStatus",
        "label": "Trạng thái BB thưởng",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "appr1Date",
        "label": "Ngày duyệt 1",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "appr2Date",
        "label": "Ngày duyệt 2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "finishDate",
        "label": "Ngày hoàn tất",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "fileName",
        "label": "Tệp đính kèm",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-avms",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "PmtPaymentAVMS",
    "title": "Tổng hợp thanh toán AVM theo kỳ (Pmt_PaymentAVMS)",
    "path": "/pmt-payment-avms",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentAVMNo",
        "label": "PaymentAVMNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "Status",
        "label": "Status",
        "type": "text"
      },
      {
        "name": "HTVSignStatus",
        "label": "HTVSignStatus",
        "type": "text"
      },
      {
        "name": "TCMSSignStatus",
        "label": "TCMSSignStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentAVMNo",
        "csName": "PaymentAVMNo",
        "label": "Số phiếu TT AVM",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "Thuế VAT (%)",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "paymentAVMSNo",
        "label": "Số kỳ tổng hợp AVMS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "pmtPeriodStartDTime",
        "label": "Từ ngày kỳ TT",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "pmtPeriodEndDTime",
        "label": "Đến ngày kỳ TT",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "amountTotal",
        "label": "Tiền trước VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "vatAmountTotal",
        "label": "Tiền thuế VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-avmss",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "PmtPaymentAVM",
    "title": "Thanh toán thiết bị AVM (Pmt_PaymentAVM)",
    "path": "/pmt-payment-avmss",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentAVMSNo",
        "label": "PaymentAVMSNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "PmtPeriodStartDTime",
        "label": "PmtPeriodStartDTime",
        "type": "text"
      },
      {
        "name": "PmtPeriodEndDTime",
        "label": "PmtPeriodEndDTime",
        "type": "text"
      },
      {
        "name": "PmtPeriodFrom",
        "label": "PmtPeriodFrom",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentAVMSNo",
        "csName": "PaymentAVMSNo",
        "label": "Số kỳ tổng hợp AVM",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodStartDTime",
        "csName": "PmtPeriodStartDTime",
        "label": "Từ ngày kỳ TT",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodEndDTime",
        "csName": "PmtPeriodEndDTime",
        "label": "Đến ngày kỳ TT",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "Thuế VAT (%)",
        "type": "number",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "paymentAVMNo",
        "label": "Số chứng từ TT AVM",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "amountTotal",
        "label": "Giá trị thanh toán",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "paymentAVMStatus",
        "label": "Trạng thái phiếu",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "htvSignStatus",
        "label": "HTV ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "tcmsSignStatus",
        "label": "TCMS ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "app2DTime",
        "label": "Ngày duyệt 2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "fileName",
        "label": "Tệp đề nghị",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-avns",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "PmtPaymentAVNS",
    "title": "Tổng hợp thanh toán AVN theo kỳ (Pmt_PaymentAVNS)",
    "path": "/pmt-payment-avns",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentAVNNo",
        "label": "PaymentAVNNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "Status",
        "label": "Status",
        "type": "text"
      },
      {
        "name": "HTVSignStatus",
        "label": "HTVSignStatus",
        "type": "text"
      },
      {
        "name": "TCMSSignStatus",
        "label": "TCMSSignStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentAVNNo",
        "csName": "PaymentAVNNo",
        "label": "Số phiếu TT AVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "Thuế VAT (%)",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "paymentAVNSNo",
        "label": "Số phiếu TT AVNS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "amountTotal",
        "label": "Tiền trước VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "vatAmountTotal",
        "label": "Tiền thuế VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "paymentAVNSStatus",
        "label": "Trạng thái",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "htvSignStatus",
        "label": "HTV ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "tcmsSignStatus",
        "label": "TCMS ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "pmtPeriodStartDTime",
        "label": "Từ ngày kỳ",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "pmtPeriodEndDTime",
        "label": "Đến ngày kỳ",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-avnss",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "PmtPaymentAVN",
    "title": "Thanh toán thiết bị AVN (Pmt_PaymentAVN)",
    "path": "/pmt-payment-avnss",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentAVNSNo",
        "label": "PaymentAVNSNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "Status",
        "label": "Status",
        "type": "text"
      },
      {
        "name": "HTVSignStatus",
        "label": "HTVSignStatus",
        "type": "text"
      },
      {
        "name": "TCMSSignStatus",
        "label": "TCMSSignStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentAVNSNo",
        "csName": "PaymentAVNSNo",
        "label": "Số kỳ tổng hợp AVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodStartDTime",
        "csName": "PmtPeriodStartDTime",
        "label": "Từ ngày kỳ TT",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodEndDTime",
        "csName": "PmtPeriodEndDTime",
        "label": "Đến ngày kỳ TT",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "Thuế VAT (%)",
        "type": "number",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "paymentAVNNo",
        "label": "Số chứng từ TT AVN",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "amountTotal",
        "label": "Giá trị thanh toán",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "paymentAVNStatus",
        "label": "Trạng thái",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "htvSignStatus",
        "label": "HTV ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "tcmsSignStatus",
        "label": "TCMS ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "app2DTime",
        "label": "Ngày duyệt 2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "fileName",
        "label": "Tệp đề nghị",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-bds",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "PmtPaymentBD",
    "title": "Thanh toán bảo dưỡng (Pmt_PaymentBD)",
    "path": "/pmt-payment-bds",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentBDNo",
        "label": "PaymentBDNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "PmtMonth",
        "label": "PmtMonth",
        "type": "text"
      },
      {
        "name": "Status",
        "label": "Status",
        "type": "text"
      },
      {
        "name": "HTVSignStatus",
        "label": "HTVSignStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentBDNo",
        "csName": "PaymentBDNo",
        "label": "PaymentBDNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtMonth",
        "csName": "PmtMonth",
        "label": "PmtMonth",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodStartDTime",
        "csName": "PmtPeriodStartDTime",
        "label": "PmtPeriodStartDTime",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodEndDTime",
        "csName": "PmtPeriodEndDTime",
        "label": "PmtPeriodEndDTime",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "VAT",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-elbs",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "PmtPaymentELBS",
    "title": "Tổng hợp thanh toán ELB theo kỳ (Pmt_PaymentELBS)",
    "path": "/pmt-payment-elbs",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentELBNo",
        "label": "PaymentELBNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "Status",
        "label": "Status",
        "type": "text"
      },
      {
        "name": "HTVSignStatus",
        "label": "HTVSignStatus",
        "type": "text"
      },
      {
        "name": "TCMSSignStatus",
        "label": "TCMSSignStatus",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentELBNo",
        "csName": "PaymentELBNo",
        "label": "Số phiếu TT Tem NL",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "Thuế VAT (%)",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "paymentELBSNo",
        "label": "Số kỳ tổng hợp ELB",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "pmtPeriodStartDTime",
        "label": "Từ ngày kỳ TT",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "pmtPeriodEndDTime",
        "label": "Đến ngày kỳ TT",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "amountTotal",
        "label": "Tiền trước VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "vatAmountTotal",
        "label": "Tiền thuế VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-elbss",
    "wave": "W14",
    "group": "Thanh toán phụ kiện & Hoa hồng",
    "code": "PmtPaymentELB",
    "title": "Thanh toán dán Tem NL (Pmt_PaymentELB)",
    "path": "/pmt-payment-elbss",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentELBSNo",
        "label": "PaymentELBSNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "PmtPeriodStartDTime",
        "label": "PmtPeriodStartDTime",
        "type": "text"
      },
      {
        "name": "PmtPeriodEndDTime",
        "label": "PmtPeriodEndDTime",
        "type": "text"
      },
      {
        "name": "PmtPeriodFrom",
        "label": "PmtPeriodFrom",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentELBSNo",
        "csName": "PaymentELBSNo",
        "label": "Số kỳ tổng hợp Tem NL",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodStartDTime",
        "csName": "PmtPeriodStartDTime",
        "label": "Từ ngày kỳ TT",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodEndDTime",
        "csName": "PmtPeriodEndDTime",
        "label": "Đến ngày kỳ TT",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "Thuế VAT (%)",
        "type": "number",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "paymentELBNo",
        "label": "Số chứng từ TT Tem NL",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "amountTotal",
        "label": "Giá trị thanh toán",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "paymentELBStatus",
        "label": "Trạng thái phiếu",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "htvSignStatus",
        "label": "HTV ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "tcmsSignStatus",
        "label": "TCMS ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "app2DTime",
        "label": "Ngày duyệt 2",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "fileName",
        "label": "Tệp đề nghị",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "e-sign",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "ESign",
    "title": "Tệp ký số PDF (ESign)",
    "path": "/e-sign",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "BusinessCode",
        "label": "BusinessCode",
        "type": "text"
      },
      {
        "name": "SignStep",
        "label": "SignStep",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "fileName",
        "label": "Tên tệp PDF ký số",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "businessCode",
        "label": "Phân hệ nghiệp vụ",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "recordKey",
        "label": "Số chứng từ tham chiếu",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "signStep",
        "label": "Bước ký số",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "fileType",
        "label": "Loại tệp",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "fileDate",
        "label": "Ngày ký / tải lên",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "fileSizeBytes",
        "label": "Dung lượng (bytes)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "uploadBy",
        "label": "Người tải lên",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "uploadDTime",
        "label": "Thời điểm ký",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "invoice-temp-invoices",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "InvoiceTempInvoice",
    "title": "Mẫu hóa đơn điện tử (Invoice_TempInvoice)",
    "path": "/invoice-temp-invoices",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "tInvoiceCode",
        "csName": "TInvoiceCode",
        "label": "TInvoiceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "NetworkID",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "paymentMethodCode",
        "csName": "PaymentMethodCode",
        "label": "PaymentMethodCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "invoiceType",
        "csName": "InvoiceType",
        "label": "InvoiceType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "tInvoiceName",
        "csName": "TInvoiceName",
        "label": "TInvoiceName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "formNo",
        "csName": "FormNo",
        "label": "FormNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sign",
        "csName": "Sign",
        "label": "Sign",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "invoiceCode",
        "csName": "InvoiceCode",
        "label": "InvoiceCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "nntName",
        "csName": "NNTName",
        "label": "NNTName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "nntAddress",
        "csName": "NNTAddress",
        "label": "NNTAddress",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "nntPhone",
        "csName": "NNTPhone",
        "label": "NNTPhone",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "nntFax",
        "csName": "NNTFax",
        "label": "NNTFax",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "nntEmail",
        "csName": "NNTEmail",
        "label": "NNTEmail",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "nntWebsite",
        "csName": "NNTWebsite",
        "label": "NNTWebsite",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "nntAccNo",
        "csName": "NNTAccNo",
        "label": "NNTAccNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "nntBankName",
        "csName": "NNTBankName",
        "label": "NNTBankName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "pivot-khsx",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "PivotKHSX",
    "title": "Pivot KHSX theo tháng",
    "path": "/pivot-khsx",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "DateFrom",
        "label": "DateFrom",
        "type": "date"
      },
      {
        "name": "ShopCCCode",
        "label": "ShopCCCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "mnfplno",
        "csName": "MNFPLNO",
        "label": "MNFPLNO",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "shopcccode",
        "csName": "SHOPCCCODE",
        "label": "SHOPCCCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "linecode",
        "csName": "LINECODE",
        "label": "LINECODE",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "orderno",
        "csName": "ORDERNO",
        "label": "ORDERNO",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "speccode",
        "csName": "SPECCODE",
        "label": "SPECCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "lotno",
        "csName": "LOTNO",
        "label": "LOTNO",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "modelcode",
        "csName": "MODELCODE",
        "label": "MODELCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorcode",
        "csName": "COLORCODE",
        "label": "COLORCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "date",
        "csName": "DATE",
        "label": "DATE",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "qtyplan",
        "csName": "QTYPLAN",
        "label": "QTYPLAN",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mcs_specdescription",
        "csName": "MCS_SPECDESCRIPTION",
        "label": "MCS_SPECDESCRIPTION",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "vin_color_vn_combined",
        "csName": "VIN_COLOR_VN_COMBINED",
        "label": "VIN_COLOR_VN_COMBINED",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "monhtmnfidx",
        "csName": "MONHTMNFIDX",
        "label": "MONHTMNFIDX",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "REMARK",
        "label": "REMARK",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "pivot-mnf-summary",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "PivotMnfSummary",
    "title": "PivotMnfSummary",
    "path": "/pivot-mnf-summary",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "DateFrom",
        "label": "DateFrom",
        "type": "date"
      },
      {
        "name": "DateTo",
        "label": "DateTo",
        "type": "date"
      },
      {
        "name": "ShopCCCode",
        "label": "ShopCCCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "lotno",
        "csName": "LOTNO",
        "label": "LOTNO",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "shopcccode",
        "csName": "SHOPCCCODE",
        "label": "SHOPCCCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "orderno",
        "csName": "ORDERNO",
        "label": "ORDERNO",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "speccode",
        "csName": "SPECCODE",
        "label": "SPECCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specdescription",
        "csName": "SPECDESCRIPTION",
        "label": "SPECDESCRIPTION",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "modelcode",
        "csName": "MODELCODE",
        "label": "MODELCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelname",
        "csName": "MODELNAME",
        "label": "MODELNAME",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorcode",
        "csName": "COLORCODE",
        "label": "COLORCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colornamevn",
        "csName": "COLORNAMEVN",
        "label": "COLORNAMEVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "effdate",
        "csName": "EFFDATE",
        "label": "EFFDATE",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "qtymnf",
        "csName": "QTYMNF",
        "label": "QTYMNF",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "qtyplan",
        "csName": "QTYPLAN",
        "label": "QTYPLAN",
        "type": "number",
        "required": true,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "pivot-pdi",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "PivotPDI",
    "title": "Pivot PDI VIN",
    "path": "/pivot-pdi",
    "keyParam": "id",
    "canCreate": false,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "OrderNoMMSDelivery",
        "label": "OrderNoMMSDelivery",
        "type": "text"
      },
      {
        "name": "OrderNoMMS",
        "label": "OrderNoMMS",
        "type": "text"
      },
      {
        "name": "OrdCategoryTypeMMS",
        "label": "OrdCategoryTypeMMS",
        "type": "text"
      },
      {
        "name": "OrdMonthMMSDelivery",
        "label": "OrdMonthMMSDelivery",
        "type": "text"
      },
      {
        "name": "OrdCategoryTypeMMSDelivery",
        "label": "OrdCategoryTypeMMSDelivery",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "vin",
        "label": "Số khung VIN",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "modelCode",
        "label": "Mã Model",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "modelName",
        "label": "Tên Model",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "specCode",
        "label": "Mã Spec",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "specDescription",
        "label": "Mô tả Spec",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "colorCode",
        "label": "Mã màu",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "orderNoMMS",
        "label": "Đơn hàng SX MMS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "orderNoMMSDelivery",
        "label": "Đơn hàng giao MMS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "ordMonthMMSDelivery",
        "label": "Tháng giao MMS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "pdiStorageStatus",
        "label": "Trạng thái kho PDI",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "finishDTime",
        "label": "Ngày hoàn tất PDI",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "report-pivot-retail-contracts",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "ReportPivotRetailContract",
    "title": "Pivot thống kê HĐ bán lẻ",
    "path": "/report-pivot-retail-contracts",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "TypeReport",
        "label": "TypeReport",
        "type": "text"
      },
      {
        "name": "DateBegin",
        "label": "DateBegin",
        "type": "date"
      },
      {
        "name": "CreatedDateFrom",
        "label": "CreatedDateFrom",
        "type": "date"
      },
      {
        "name": "CountTuan",
        "label": "CountTuan",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "AreaCode",
        "label": "AreaCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "typeReport",
        "csName": "TypeReport",
        "label": "TypeReport",
        "type": "text",
        "required": true,
        "defaultVal": "1"
      },
      {
        "name": "dcdealercode",
        "csName": "DCDEALERCODE",
        "label": "DCDEALERCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealername",
        "csName": "DEALERNAME",
        "label": "DEALERNAME",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "speccode",
        "csName": "SPECCODE",
        "label": "SPECCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelcode",
        "csName": "MODELCODE",
        "label": "MODELCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorcode",
        "csName": "COLORCODE",
        "label": "COLORCODE",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specdescription",
        "csName": "SPECDESCRIPTION",
        "label": "SPECDESCRIPTION",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dlrcontractno",
        "csName": "DLRCONTRACTNO",
        "label": "DLRCONTRACTNO",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "tondauchuagiao",
        "csName": "TONDAUCHUAGIAO",
        "label": "TONDAUCHUAGIAO",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "phatsinhtrongky",
        "csName": "PHATSINHTRONGKY",
        "label": "PHATSINHTRONGKY",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "giaoxetrongky",
        "csName": "GIAOXETRONGKY",
        "label": "GIAOXETRONGKY",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "soluonghuy",
        "csName": "SOLUONGHUY",
        "label": "SOLUONGHUY",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "areacodedealer",
        "csName": "AREACODEDEALER",
        "label": "AREACODEDEALER",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "unitprice",
        "csName": "UNITPRICE",
        "label": "UNITPRICE",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createddate",
        "csName": "CREATEDDATE",
        "label": "CREATEDDATE",
        "type": "date",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "report-pivot-revenue-by-spec",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "ReportPivotRevenueBySpec",
    "title": "Pivot doanh thu theo Spec",
    "path": "/report-pivot-revenue-by-spec",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "RptYear",
        "label": "RptYear",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "rptYear",
        "csName": "RptYear",
        "label": "RptYear",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealercode",
        "csName": "DEALERCODE",
        "label": "DEALERCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealername",
        "csName": "DEALERNAME",
        "label": "DEALERNAME",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "modelcode",
        "csName": "MODELCODE",
        "label": "MODELCODE",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "actualspec",
        "csName": "ACTUALSPEC",
        "label": "ACTUALSPEC",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specdescription",
        "csName": "SPECDESCRIPTION",
        "label": "SPECDESCRIPTION",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "assemblystatus",
        "csName": "ASSEMBLYSTATUS",
        "label": "ASSEMBLYSTATUS",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "soluong_01",
        "csName": "SOLUONG_01",
        "label": "SOLUONG_01",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "tongdoanhthu_01",
        "csName": "TONGDOANHTHU_01",
        "label": "TONGDOANHTHU_01",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "soluong_02",
        "csName": "SOLUONG_02",
        "label": "SOLUONG_02",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "tongdoanhthu_02",
        "csName": "TONGDOANHTHU_02",
        "label": "TONGDOANHTHU_02",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "soluong_03",
        "csName": "SOLUONG_03",
        "label": "SOLUONG_03",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "tongdoanhthu_03",
        "csName": "TONGDOANHTHU_03",
        "label": "TONGDOANHTHU_03",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "soluong_04",
        "csName": "SOLUONG_04",
        "label": "SOLUONG_04",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "tongdoanhthu_04",
        "csName": "TONGDOANHTHU_04",
        "label": "TONGDOANHTHU_04",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "soluong_05",
        "csName": "SOLUONG_05",
        "label": "SOLUONG_05",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "tongdoanhthu_05",
        "csName": "TONGDOANHTHU_05",
        "label": "TONGDOANHTHU_05",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "soluong_06",
        "csName": "SOLUONG_06",
        "label": "SOLUONG_06",
        "type": "number",
        "required": true,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "pmt-payment-gps",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "PmtPaymentGPS",
    "title": "Thanh toán phí GPS (Pmt_PaymentGPS)",
    "path": "/pmt-payment-gps",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "cancel"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentGPSNo",
        "label": "PaymentGPSNo",
        "type": "text"
      },
      {
        "name": "PmtMonth",
        "label": "PmtMonth",
        "type": "text"
      },
      {
        "name": "Status",
        "label": "Status",
        "type": "text"
      },
      {
        "name": "CreateDateTimeFrom",
        "label": "CreateDateTimeFrom",
        "type": "date"
      },
      {
        "name": "CreateDateTimeTo",
        "label": "CreateDateTimeTo",
        "type": "date"
      }
    ],
    "fields": [
      {
        "name": "paymentGPSNo",
        "csName": "PaymentGPSNo",
        "label": "Số phiếu TT GPS",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtMonth",
        "csName": "PmtMonth",
        "label": "Tháng thanh toán",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "Thuế VAT (%)",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "amountTotal",
        "label": "Tiền trước VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "unitPriceVAT",
        "label": "Đơn giá có VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "totalAmountVAT",
        "label": "Tổng thanh toán VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "paymentGPSStatus",
        "label": "Trạng thái phiếu GPS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "htvSignStatus",
        "label": "HTV ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "tcmsSignStatus",
        "label": "TCMS ký CKS",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "createDateTime",
        "label": "Ngày lập",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-premiums",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "PmtPaymentPremiumS",
    "title": "Tổng hợp thanh toán Tem Premium (Pmt_PaymentPremiumS)",
    "path": "/pmt-payment-premiums",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject",
      "cancel"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentPremiumNo",
        "label": "PaymentPremiumNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "CreateDTimeFrom",
        "label": "CreateDTimeFrom",
        "type": "text"
      },
      {
        "name": "CreateDTimeTo",
        "label": "CreateDTimeTo",
        "type": "text"
      },
      {
        "name": "Status",
        "label": "Status",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentPremiumNo",
        "csName": "PaymentPremiumNo",
        "label": "Số phiếu TT Premium",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "Thuế VAT (%)",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "paymentPremiumSNo",
        "label": "Số kỳ tổng hợp Premium",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "pmtPeriodStartDTime",
        "label": "Từ ngày kỳ TT",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "pmtPeriodEndDTime",
        "label": "Đến ngày kỳ TT",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "amountTotal",
        "label": "Tiền trước VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "vatAmountTotal",
        "label": "Tiền thuế VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-premium-s",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "PmtPaymentPremiumS",
    "title": "Tổng hợp thanh toán Tem Premium (Pmt_PaymentPremiumS)",
    "path": "/pmt-payment-premium-s",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": false,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentPremiumSNo",
        "label": "PaymentPremiumSNo",
        "type": "text"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      },
      {
        "name": "CreateDTimeFrom",
        "label": "CreateDTimeFrom",
        "type": "text"
      },
      {
        "name": "CreateDTimeTo",
        "label": "CreateDTimeTo",
        "type": "text"
      },
      {
        "name": "PmtPeriodStartDTime",
        "label": "PmtPeriodStartDTime",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentPremiumSNo",
        "csName": "PaymentPremiumSNo",
        "label": "Số kỳ tổng hợp Premium",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodStartDTime",
        "csName": "PmtPeriodStartDTime",
        "label": "Từ ngày kỳ TT",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodEndDTime",
        "csName": "PmtPeriodEndDTime",
        "label": "Đến ngày kỳ TT",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "label": "Thuế suất VAT (%)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "amountTotal",
        "label": "Tiền trước VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "vatAmountTotal",
        "label": "Tiền thuế VAT",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "pmt-payment-storages",
    "wave": "W15",
    "group": "Ký số, Pivot & Danh mục lõi",
    "code": "PmtPaymentStorage",
    "title": "Thanh toán chi phí lưu kho (Pmt_PaymentStorage)",
    "path": "/pmt-payment-storages",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [
      "approve1",
      "approve2",
      "reject"
    ],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PaymentStorageNo",
        "label": "PaymentStorageNo",
        "type": "text"
      },
      {
        "name": "PmtMonth",
        "label": "PmtMonth",
        "type": "text"
      },
      {
        "name": "CreateDateTimeFrom",
        "label": "CreateDateTimeFrom",
        "type": "date"
      },
      {
        "name": "CreateDateTimeTo",
        "label": "CreateDateTimeTo",
        "type": "date"
      },
      {
        "name": "VIN",
        "label": "VIN",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "paymentStorageNo",
        "csName": "PaymentStorageNo",
        "label": "PaymentStorageNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "pmtMonth",
        "csName": "PmtMonth",
        "label": "PmtMonth",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodStartDTime",
        "csName": "PmtPeriodStartDTime",
        "label": "PmtPeriodStartDTime",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtPeriodEndDTime",
        "csName": "PmtPeriodEndDTime",
        "label": "PmtPeriodEndDTime",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "VAT",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-areas",
    "wave": "W15",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstArea",
    "title": "Danh mục khu vực (Mst_Area)",
    "path": "/mst-areas",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "Level",
        "label": "Level",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "areaCode",
        "csName": "AreaCode",
        "label": "AreaCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "areaName",
        "csName": "AreaName",
        "label": "AreaName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "areaRootCode",
        "csName": "AreaRootCode",
        "label": "AreaRootCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "level",
        "csName": "Level",
        "label": "Level",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-provinces",
    "wave": "W15",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstProvince",
    "title": "Danh mục tỉnh/thành (Mst_Province)",
    "path": "/mst-provinces",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "AreaCode",
        "label": "AreaCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "areaCode",
        "csName": "AreaCode",
        "label": "AreaCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "provinceName",
        "csName": "ProvinceName",
        "label": "ProvinceName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "countryCode",
        "label": "Quốc gia",
        "type": "text",
        "readOnly": true,
        "defaultVal": "VN"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Địa giới hành chính"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_Province · Tỉnh/Thành phố & Vùng"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-banks",
    "wave": "W15",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstBank",
    "title": "Danh mục ngân hàng (Mst_Bank)",
    "path": "/mst-banks",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "FlagPaymentBank",
        "label": "FlagPaymentBank",
        "type": "text"
      },
      {
        "name": "FlagMortageBank",
        "label": "FlagMortageBank",
        "type": "text"
      },
      {
        "name": "FlagMonitorBank",
        "label": "FlagMonitorBank",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "bankCode",
        "csName": "BankCode",
        "label": "BankCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "bankCodeParent",
        "csName": "BankCodeParent",
        "label": "BankCodeParent",
        "type": "text",
        "required": false,
        "defaultVal": "ALL"
      },
      {
        "name": "bankName",
        "csName": "BankName",
        "label": "BankName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "bankBUCode",
        "csName": "BankBUCode",
        "label": "BankBUCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagPaymentBank",
        "csName": "FlagPaymentBank",
        "label": "FlagPaymentBank",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "flagMortageBank",
        "csName": "FlagMortageBank",
        "label": "FlagMortageBank",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "flagMonitorBank",
        "csName": "FlagMonitorBank",
        "label": "FlagMonitorBank",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "PhoneNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "faxNo",
        "csName": "FaxNo",
        "label": "FaxNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "address",
        "csName": "Address",
        "label": "Address",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "picName",
        "csName": "PICName",
        "label": "PICName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "picPhoneNo",
        "csName": "PICPhoneNo",
        "label": "PICPhoneNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "picEmail",
        "csName": "PICEmail",
        "label": "PICEmail",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "provinceName",
        "csName": "ProvinceName",
        "label": "ProvinceName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "benBankCode",
        "csName": "BenBankCode",
        "label": "BenBankCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "numberOfGuaranteeExt",
        "csName": "NumberOfGuaranteeExt",
        "label": "NumberOfGuaranteeExt",
        "type": "number",
        "required": true,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-bank-accounts",
    "wave": "W15",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstBankAccount",
    "title": "Tài khoản ngân hàng (Mst_BankAccount)",
    "path": "/mst-bank-accounts",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "AccountNo",
        "label": "AccountNo",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "accountNo",
        "csName": "AccountNo",
        "label": "AccountNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "bankCode",
        "csName": "BankCode",
        "label": "BankCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "accountName",
        "csName": "AccountName",
        "label": "AccountName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagAccGrtClaim",
        "csName": "FlagAccGrtClaim",
        "label": "FlagAccGrtClaim",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "accountNoHTC",
        "csName": "AccountNoHTC",
        "label": "AccountNoHTC",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bankName",
        "csName": "BankName",
        "label": "BankName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-bank-dealers",
    "wave": "W15",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstBankDealer",
    "title": "Ngân hàng liên kết đại lý (Mst_BankDealer)",
    "path": "/mst-bank-dealers",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "BankCode",
        "label": "BankCode",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "FlagBankGrt",
        "label": "FlagBankGrt",
        "type": "text"
      },
      {
        "name": "FlagBankPmt",
        "label": "FlagBankPmt",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "bankCode",
        "csName": "BankCode",
        "label": "BankCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "bankName",
        "csName": "BankName",
        "label": "BankName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "flagBankGrt",
        "csName": "FlagBankGrt",
        "label": "FlagBankGrt",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "flagBankPmt",
        "csName": "FlagBankPmt",
        "label": "FlagBankPmt",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "bankBranchCode",
        "csName": "BankBranchCode",
        "label": "BankBranchCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bankBranchName",
        "csName": "BankBranchName",
        "label": "BankBranchName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "creditContractNo",
        "csName": "CreditContractNo",
        "label": "CreditContractNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "creditContractDate",
        "csName": "CreditContractDate",
        "label": "CreditContractDate",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "creditAmount",
        "csName": "CreditAmount",
        "label": "CreditAmount",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-amplitude-appr-ords",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstAmplitudeApprOrd",
    "title": "Biên độ duyệt đơn hàng (Mst_AmplitudeApprOrd)",
    "path": "/mst-amplitude-appr-ords",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "amplitudeOrdMax",
        "csName": "AmplitudeOrdMax",
        "label": "AmplitudeOrdMax",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "amplitudePlanMax",
        "csName": "AmplitudePlanMax",
        "label": "AmplitudePlanMax",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "md_DealerName",
        "csName": "md_DealerName",
        "label": "md_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcm_ModelName",
        "csName": "mcm_ModelName",
        "label": "mcm_ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-atmv-new-specs",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstATMVNewSpec",
    "title": "Map VIN Spec mới (Mst_ATMV_NewSpec)",
    "path": "/mst-atmv-new-specs",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "atmvnsCode",
        "csName": "ATMVNSCode",
        "label": "ATMVNSCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createDTime",
        "label": "Ngày tạo cấu hình",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Cấu hình MapVIN"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_ATMV_NewSpec · Spec ưu tiên mới"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-avms",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstAVM",
    "title": "Danh mục Camera AVM (Mst_AVM)",
    "path": "/mst-avms",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "avmCode",
        "csName": "AVMCode",
        "label": "AVMCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "avmName",
        "csName": "AVMName",
        "label": "AVMName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "deviceGroup",
        "label": "Nhóm thiết bị",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Camera AVM"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Thiết bị AVM"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_AVM · Camera toàn cảnh 360"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-avm-specs",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstAVMSpec",
    "title": "Ánh xạ AVM theo Spec (Mst_AVMSpec)",
    "path": "/mst-avm-specs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "avmCode",
        "csName": "AVMCode",
        "label": "AVMCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Thiết bị AVM theo Spec"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_AVMSpec · Ánh xạ AVM"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-avns",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstAVN",
    "title": "Danh mục màn hình AVN (Mst_AVN)",
    "path": "/mst-avns",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "avnCode",
        "csName": "AVNCode",
        "label": "AVNCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "avnName",
        "csName": "AVNName",
        "label": "AVNName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "avnCodeUser",
        "csName": "AVNCodeUser",
        "label": "AVNCodeUser",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Thiết bị AVN"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_AVN · Màn hình giải trí xe"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-cabin-certificates",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCabinCertificate",
    "title": "Giấy chứng nhận thùng (Mst_CabinCertificate)",
    "path": "/mst-cabin-certificates",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "cabinCertificateNo",
        "csName": "CabinCertificateNo",
        "label": "CabinCertificateNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "carType",
        "csName": "CarType",
        "label": "CarType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày cấp GCN",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người nhập",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hồ sơ Thùng xe"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_CabinCertificate · Phiếu xuất xưởng thùng"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-calendars",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCalendar",
    "title": "Lịch ngày làm việc (Mst_Calendar)",
    "path": "/mst-calendars",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "Year",
        "label": "Year",
        "type": "text"
      },
      {
        "name": "CalendarType",
        "label": "CalendarType",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "calendarType",
        "csName": "CalendarType",
        "label": "CalendarType",
        "type": "text",
        "required": false,
        "defaultVal": "WORKINGDAY"
      },
      {
        "name": "date",
        "csName": "Date",
        "label": "Date",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "statusValue",
        "csName": "StatusValue",
        "label": "StatusValue",
        "type": "text",
        "required": true,
        "defaultVal": "1"
      },
      {
        "name": "holidayRule",
        "label": "Quy tắc tính ngày phạt/BL",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Loại trừ ngày nghỉ lễ TTC"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Lịch hệ thống"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_Calendar · Lịch ngày làm việc / nghỉ lễ"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-car-allocations",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarAllocationByArea",
    "title": "Phân bổ xe theo miền (Mst_CarAllocationByArea)",
    "path": "/mst-car-allocations",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mbPercent",
        "csName": "MBPercent",
        "label": "MBPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mtPercent",
        "csName": "MTPercent",
        "label": "MTPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mnPercent",
        "csName": "MNPercent",
        "label": "MNPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-car-cancel-types",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarCancelType",
    "title": "Loại hủy xe (Mst_CarCancelType)",
    "path": "/mst-car-cancel-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "carCancelType",
        "csName": "CarCancelType",
        "label": "Loại hủy xe",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "carCancelTypeName",
        "csName": "CarCancelTypeName",
        "label": "CarCancelTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Nghiệp vụ Phân phối"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_CarCancelType · Phân loại hủy xe"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-car-colors",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarColor",
    "title": "Danh mục màu xe (Mst_CarColor)",
    "path": "/mst-car-colors",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "ColorCode",
        "label": "ColorCode",
        "type": "text"
      },
      {
        "name": "ColorExtNameVN",
        "label": "ColorExtNameVN",
        "type": "text"
      },
      {
        "name": "ColorIntNameVN",
        "label": "ColorIntNameVN",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorCode",
        "csName": "ColorCode",
        "label": "ColorCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorExtType",
        "csName": "ColorExtType",
        "label": "ColorExtType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorExtCode",
        "csName": "ColorExtCode",
        "label": "ColorExtCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorExtName",
        "csName": "ColorExtName",
        "label": "ColorExtName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorExtNameVN",
        "csName": "ColorExtNameVN",
        "label": "ColorExtNameVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorIntCode",
        "csName": "ColorIntCode",
        "label": "ColorIntCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorIntName",
        "csName": "ColorIntName",
        "label": "ColorIntName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorIntNameVN",
        "csName": "ColorIntNameVN",
        "label": "ColorIntNameVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorFee",
        "csName": "ColorFee",
        "label": "ColorFee",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-car-driver-tests",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarDriverTest",
    "title": "Xe lái thử đại lý (Mst_CarDriverTest)",
    "path": "/mst-car-driver-tests",
    "keyParam": "plateNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "drvTestPlateNo",
        "csName": "DrvTestPlateNo",
        "label": "DrvTestPlateNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorCode",
        "csName": "ColorCode",
        "label": "ColorCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "drvTestVIN",
        "csName": "DrvTestVIN",
        "label": "DrvTestVIN",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "drvTestEngineNo",
        "csName": "DrvTestEngineNo",
        "label": "DrvTestEngineNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "price",
        "csName": "Price",
        "label": "Price",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "amountSupport1",
        "csName": "AmountSupport1",
        "label": "AmountSupport1",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dateSupport1",
        "csName": "DateSupport1",
        "label": "DateSupport1",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "amountSupport2",
        "csName": "AmountSupport2",
        "label": "AmountSupport2",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dateSupport2",
        "csName": "DateSupport2",
        "label": "DateSupport2",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "claimNoSupport",
        "csName": "ClaimNoSupport",
        "label": "ClaimNoSupport",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "carDrvTestGPS",
        "csName": "CarDrvTestGPS",
        "label": "CarDrvTestGPS",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-card-types",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCardType",
    "title": "Loại giấy tờ tùy thân (Mst_CardType)",
    "path": "/mst-card-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "idCardType",
        "csName": "IDCardType",
        "label": "IDCardType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "idCardTypeName",
        "csName": "IDCardTypeName",
        "label": "IDCardTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày hiệu lực",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hồ sơ Khách hàng"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_CardType · Loại CCCD / Hộ chiếu / ĐKKD"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-car-invoices",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarInvoice",
    "title": "Cấu hình HĐ theo Spec (Mst_CarInvoice)",
    "path": "/mst-car-invoices",
    "keyParam": "specCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vehiclesType",
        "csName": "VehiclesType",
        "label": "VehiclesType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "numberOfSeats",
        "csName": "NumberOfSeats",
        "label": "NumberOfSeats",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "carType",
        "csName": "CarType",
        "label": "CarType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "VAT",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-car-models",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarModel",
    "title": "Danh mục dòng xe Model (Mst_CarModel)",
    "path": "/mst-car-models",
    "keyParam": "modelCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelProductionCode",
        "csName": "ModelProductionCode",
        "label": "ModelProductionCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "segmentType",
        "csName": "SegmentType",
        "label": "SegmentType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "quotaDate",
        "csName": "QuotaDate",
        "label": "QuotaDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagBusinessPlan",
        "csName": "FlagBusinessPlan",
        "label": "FlagBusinessPlan",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "imageUrl",
        "csName": "ImageUrl",
        "label": "Ảnh xe",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-car-ocns",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarOCN",
    "title": "Danh mục OCN xe (Mst_CarOCN)",
    "path": "/mst-car-ocns",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "Mã dòng xe",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "ocnCode",
        "csName": "OCNCode",
        "label": "OCNCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "ocnDescription",
        "csName": "OCNDescription",
        "label": "OCNDescription",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Thông số Kỹ thuật xe"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_CarOCN · Cấu hình Option Code (OCN)"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-car-prices",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarPrice",
    "title": "Bảng giá bán buôn xe (Mst_CarPrice)",
    "path": "/mst-car-prices",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "SpecCode",
        "label": "SpecCode",
        "type": "text"
      },
      {
        "name": "SOType",
        "label": "SOType",
        "type": "text"
      },
      {
        "name": "EffectiveDate",
        "label": "EffectiveDate",
        "type": "date"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "ColorCode",
        "label": "ColorCode",
        "type": "text"
      },
      {
        "name": "WSPriceGroupCode",
        "label": "WSPriceGroupCode",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "soType",
        "csName": "SOType",
        "label": "SOType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "effectiveDate",
        "csName": "EffectiveDate",
        "label": "EffectiveDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "unitPrice",
        "csName": "UnitPrice",
        "label": "UnitPrice",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorCode",
        "csName": "ColorCode",
        "label": "ColorCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "wsPriceGroupCode",
        "csName": "WSPriceGroupCode",
        "label": "WSPriceGroupCode",
        "type": "text",
        "required": false,
        "defaultVal": "ALL"
      },
      {
        "name": "productionYear",
        "csName": "ProductionYear",
        "label": "ProductionYear",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "wsPriceGroupName",
        "csName": "WSPriceGroupName",
        "label": "WSPriceGroupName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-car-specs",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarSpec",
    "title": "Đặc tả kỹ thuật xe (Mst_CarSpec)",
    "path": "/mst-car-specs",
    "keyParam": "specCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "SpecCode",
        "label": "SpecCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "SpecDescription",
        "label": "SpecDescription",
        "type": "text"
      },
      {
        "name": "AssemblyStatus",
        "label": "AssemblyStatus",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "rootSpec",
        "csName": "RootSpec",
        "label": "RootSpec",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "stdOptCode",
        "csName": "StdOptCode",
        "label": "StdOptCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "ocnCode",
        "csName": "OCNCode",
        "label": "OCNCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "ocnDescription",
        "csName": "OCNDescription",
        "label": "OCNDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "gradeCode",
        "csName": "GradeCode",
        "label": "GradeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "assemblyStatus",
        "csName": "AssemblyStatus",
        "label": "AssemblyStatus",
        "type": "text",
        "required": true,
        "defaultVal": "CKD"
      },
      {
        "name": "flagAmbulance",
        "csName": "FlagAmbulance",
        "label": "FlagAmbulance",
        "type": "text",
        "required": true,
        "defaultVal": "0"
      },
      {
        "name": "flagInvoiceFactory",
        "csName": "FlagInvoiceFactory",
        "label": "FlagInvoiceFactory",
        "type": "text",
        "required": true,
        "defaultVal": "1"
      },
      {
        "name": "numberOfSeats",
        "csName": "NumberOfSeats",
        "label": "NumberOfSeats",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "quotaDate",
        "csName": "QuotaDate",
        "label": "QuotaDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": true,
        "defaultVal": "1"
      },
      {
        "name": "unitPrice",
        "csName": "UnitPrice",
        "label": "UnitPrice",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagDepositPmt",
        "csName": "FlagDepositPmt",
        "label": "FlagDepositPmt",
        "type": "text",
        "required": true,
        "defaultVal": "0"
      },
      {
        "name": "originNo",
        "csName": "OriginNo",
        "label": "OriginNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "originName",
        "csName": "OriginName",
        "label": "OriginName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-car-std-opts",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCarStdOpt",
    "title": "Standard Option & Grade (Mst_CarStdOpt)",
    "path": "/mst-car-std-opts",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "StdOptCode",
        "label": "StdOptCode",
        "type": "text"
      },
      {
        "name": "StdOptDescription",
        "label": "StdOptDescription",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "stdOptCode",
        "csName": "StdOptCode",
        "label": "StdOptCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "gradeCode",
        "csName": "GradeCode",
        "label": "GradeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "stdOptDescription",
        "csName": "StdOptDescription",
        "label": "StdOptDescription",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "gradeDescription",
        "csName": "GradeDescription",
        "label": "GradeDescription",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-contract-update-types",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstContractUpdateType",
    "title": "Loại điều chỉnh HĐ (Mst_ContractUpdateType)",
    "path": "/mst-contract-update-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "contractUpdateType",
        "csName": "ContractUpdateType",
        "label": "ContractUpdateType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "contractUpdateTypeName",
        "csName": "ContractUpdateTypeName",
        "label": "ContractUpdateTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hợp đồng bán lẻ"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_ContractUpdateType · Lý do điều chỉnh HĐ"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-cost-types",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCostType",
    "title": "Danh mục loại chi phí (Mst_CostType)",
    "path": "/mst-cost-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "costTypeCode",
        "csName": "CostTypeCode",
        "label": "CostTypeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "costTypeName",
        "csName": "CostTypeName",
        "label": "CostTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Tài chính Kế toán"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_CostType · Phân loại chi phí vận chuyển/xe"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-ctm-range-ages",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCtmRangeAge",
    "title": "Khoảng độ tuổi KH (Mst_CtmRangeAge)",
    "path": "/mst-ctm-range-ages",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "rangeAgeCode",
        "csName": "RangeAgeCode",
        "label": "RangeAgeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "rangeAgeName",
        "csName": "RangeAgeName",
        "label": "RangeAgeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khách hàng & CSKH"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_CtmRangeAge · Phân khúc độ tuổi KH"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-ctr-cancel-type-dtls",
    "wave": "W16",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCtrCancelTypeDtl",
    "title": "Lý do hủy HĐ bán lẻ (Mst_CtrCancelTypeDtl)",
    "path": "/mst-ctr-cancel-type-dtls",
    "keyParam": "no",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "CtrCType",
        "label": "CtrCType",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "ctrCTDNo",
        "csName": "CtrCTDNo",
        "label": "CtrCTDNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "ctrCTDName",
        "csName": "CtrCTDName",
        "label": "CtrCTDName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "ctrCType",
        "csName": "CtrCType",
        "label": "CtrCType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mcct_CtrCTypeName",
        "csName": "mcct_CtrCTypeName",
        "label": "mcct_CtrCTypeName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-customer-bases",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCustomerBase",
    "title": "Nhóm khách hàng cơ sở (Mst_CustomerBase)",
    "path": "/mst-customer-bases",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "customerBaseCode",
        "csName": "CustomerBaseCode",
        "label": "CustomerBaseCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "customerBaseName",
        "csName": "CustomerBaseName",
        "label": "CustomerBaseName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLuBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khách hàng & CSKH"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_CustomerBase · Phân nhóm KH cơ sở"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-customer-types",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstCustomerType",
    "title": "Loại khách hàng (Mst_CustomerType)",
    "path": "/mst-customer-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "customerType",
        "csName": "CustomerType",
        "label": "CustomerType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "customerTypeName",
        "csName": "CustomerTypeName",
        "label": "CustomerTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khách hàng & CSKH"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_CustomerType · Cá nhân / Doanh nghiệp / Dự án"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-dealers",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDealer",
    "title": "Đại lý Hyundai (Mst_Dealer)",
    "path": "/mst-dealers",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "DealerName",
        "label": "DealerName",
        "type": "text"
      },
      {
        "name": "FlagAutoLXX",
        "label": "FlagAutoLXX",
        "type": "text"
      },
      {
        "name": "FlagAutoMapVIN",
        "label": "FlagAutoMapVIN",
        "type": "text"
      },
      {
        "name": "FlagAutoSOAppr",
        "label": "FlagAutoSOAppr",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerType",
        "csName": "DealerType",
        "label": "DealerType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "areaCode",
        "csName": "AreaCode",
        "label": "AreaCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "areaName",
        "csName": "AreaName",
        "label": "AreaName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "areaRootCode",
        "csName": "AreaRootCode",
        "label": "AreaRootCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "areaRootName",
        "csName": "AreaRootName",
        "label": "AreaRootName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "buCode",
        "csName": "BUCode",
        "label": "BUCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "buPattern",
        "csName": "BUPattern",
        "label": "BUPattern",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagDirect",
        "csName": "FlagDirect",
        "label": "FlagDirect",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "dealerScale",
        "csName": "DealerScale",
        "label": "DealerScale",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerPhoneNo",
        "csName": "DealerPhoneNo",
        "label": "DealerPhoneNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerFaxNo",
        "csName": "DealerFaxNo",
        "label": "DealerFaxNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "companyName",
        "csName": "CompanyName",
        "label": "CompanyName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "companyAddress",
        "csName": "CompanyAddress",
        "label": "CompanyAddress",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "showroomAddress",
        "csName": "ShowroomAddress",
        "label": "ShowroomAddress",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-dealer-inventory-thresholds",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDealerInventoryThreshold",
    "title": "Ngưỡng tồn kho ĐL (Mst_DealerInventoryThreshold)",
    "path": "/mst-dealer-inventory-thresholds",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "qty",
        "csName": "Qty",
        "label": "Qty",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "md_DealerName",
        "csName": "MD_DealerName",
        "label": "MD_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcm_ModelName",
        "csName": "MCM_ModelName",
        "label": "MCM_ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-dealer-sales",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDealerSale",
    "title": "Điểm bán hàng ĐL (Mst_DealerSale)",
    "path": "/mst-dealer-sales",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "DealerSaleCode",
        "label": "DealerSaleCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerSaleCode",
        "csName": "DealerSaleCode",
        "label": "DealerSaleCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerSaleName",
        "csName": "DealerSaleName",
        "label": "DealerSaleName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerSaleAddress",
        "csName": "DealerSaleAddress",
        "label": "DealerSaleAddress",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "provinceName",
        "csName": "ProvinceName",
        "label": "ProvinceName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "districtCode",
        "csName": "DistrictCode",
        "label": "DistrictCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "districtName",
        "csName": "DistrictName",
        "label": "DistrictName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerScale",
        "csName": "DealerScale",
        "label": "DealerScale",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-dealer-sales-group-types",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDealerSalesGroupType",
    "title": "Nhóm loại hình bán hàng (Mst_DealerSalesGroupType)",
    "path": "/mst-dealer-sales-group-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "salesGroupType",
        "csName": "SalesGroupType",
        "label": "SalesGroupType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "salesGroupTypeName",
        "csName": "SalesGroupTypeName",
        "label": "SalesGroupTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mạng lưới Đại lý"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_DealerSalesGroupType · Nhóm loại hình bán"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-dealer-sales-types",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDealerSalesType",
    "title": "Loại hình bán hàng ĐL (Mst_DealerSalesType)",
    "path": "/mst-dealer-sales-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "salesType",
        "csName": "SalesType",
        "label": "SalesType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "salesGroupType",
        "csName": "SalesGroupType",
        "label": "SalesGroupType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "salesTypeName",
        "csName": "SalesTypeName",
        "label": "SalesTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "salesTypeNameVN",
        "csName": "SalesTypeNameVN",
        "label": "SalesTypeNameVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "salesTypeDescription",
        "csName": "SalesTypeDescription",
        "label": "SalesTypeDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "salesTypeDescriptionVN",
        "csName": "SalesTypeDescriptionVN",
        "label": "SalesTypeDescriptionVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-dealer-types",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDealerType",
    "title": "Loại đại lý (Mst_DealerType)",
    "path": "/mst-dealer-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerType",
        "csName": "DealerType",
        "label": "DealerType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerTypeName",
        "csName": "DealerTypeName",
        "label": "DealerTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mạng lưới Đại lý"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_DealerType · Tiêu chuẩn Đại lý 1S/2S/3S"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-dealer-zones",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDealerZone",
    "title": "Phân vùng Đại lý (Mst_DealerZone)",
    "path": "/mst-dealer-zones",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "zoneCode",
        "csName": "ZoneCode",
        "label": "ZoneCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "md_DealerName",
        "csName": "MD_DealerName",
        "label": "MD_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mz_ZoneName",
        "csName": "MZ_ZoneName",
        "label": "MZ_ZoneName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-delay-transports",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDelayTransports",
    "title": "Thời gian trễ vận chuyển (Mst_DelayTransports)",
    "path": "/mst-delay-transports",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "storageCode",
        "csName": "StorageCode",
        "label": "StorageCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "storageName",
        "csName": "StorageName",
        "label": "StorageName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "delayTransport",
        "csName": "DelayTransport",
        "label": "DelayTransport",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-departments",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDepartment",
    "title": "Phòng ban (Mst_Department)",
    "path": "/mst-departments",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "DepartmentCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "departmentName",
        "csName": "DepartmentName",
        "label": "DepartmentName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "departmentDesc",
        "csName": "DepartmentDesc",
        "label": "DepartmentDesc",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Tổ chức & Nhân sự"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_Department · Phòng ban Đại lý/HTV"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-device-price-specs",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDevicePriceSpec",
    "title": "Đơn giá thiết bị theo Spec (Mst_DevicePrice_Spec)",
    "path": "/mst-device-price-specs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "deviceTypeCode",
        "csName": "DeviceTypeCode",
        "label": "DeviceTypeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "deviceCode",
        "csName": "DeviceCode",
        "label": "DeviceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "effectiveDate",
        "csName": "EffectiveDate",
        "label": "EffectiveDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "deviceName",
        "csName": "DeviceName",
        "label": "DeviceName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "price",
        "csName": "Price",
        "label": "Price",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vat",
        "csName": "VAT",
        "label": "VAT",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "priceVAT",
        "csName": "PriceVAT",
        "label": "PriceVAT",
        "type": "number",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-device-types",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDeviceType",
    "title": "Loại thiết bị (Mst_DeviceType)",
    "path": "/mst-device-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "deviceTypeCode",
        "csName": "DeviceTypeCode",
        "label": "DeviceTypeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "deviceTypeName",
        "csName": "DeviceTypeName",
        "label": "DeviceTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Thiết bị & Phụ kiện"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_DeviceType · AVN / AVM / GPS / Tem NL"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-device-type-specs",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDeviceTypeSpec",
    "title": "Thiết bị theo Spec (Mst_DeviceType_Spec)",
    "path": "/mst-device-type-specs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "deviceTypeCode",
        "csName": "DeviceTypeCode",
        "label": "DeviceTypeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "deviceTypeName",
        "csName": "DeviceTypeName",
        "label": "DeviceTypeName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-discounts",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDiscount",
    "title": "Tỷ lệ Chiết khấu & Phạt (Mst_Discount)",
    "path": "/mst-discounts",
    "keyParam": "effectiveDate",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "effectiveDate",
        "csName": "EffectiveDate",
        "label": "EffectiveDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "effectiveDateEnd",
        "csName": "EffectiveDateEnd",
        "label": "EffectiveDateEnd",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "discountPercent",
        "csName": "DiscountPercent",
        "label": "DiscountPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "penaltyPercent",
        "csName": "PenaltyPercent",
        "label": "PenaltyPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "fnExpPercent",
        "csName": "FnExpPercent",
        "label": "FnExpPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pmtDsTCGPercent",
        "csName": "PmtDsTCGPercent",
        "label": "PmtDsTCGPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "penaltyPercentTCKT",
        "csName": "PenaltyPercentTCKT",
        "label": "PenaltyPercentTCKT",
        "type": "number",
        "required": true,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-districts",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDistrict",
    "title": "Quận / Huyện (Mst_District)",
    "path": "/mst-districts",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "districtCode",
        "csName": "DistrictCode",
        "label": "DistrictCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "districtName",
        "csName": "DistrictName",
        "label": "DistrictName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Địa giới hành chính"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_District · Quận/Huyện trực thuộc Tỉnh/TP"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-doat-conditions",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstDOATCondition",
    "title": "Điều kiện tạo LXX tự động (Mst_DOATCondition)",
    "path": "/mst-doat-conditions",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "doatConditionCode",
        "csName": "DOATConditionCode",
        "label": "DOATConditionCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "effDateStart",
        "csName": "EffDateStart",
        "label": "EffDateStart",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "effDateEnd",
        "csName": "EffDateEnd",
        "label": "EffDateEnd",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagCQEndDate",
        "csName": "FlagCQEndDate",
        "label": "FlagCQEndDate",
        "type": "date",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "flagTaxPaymentDate",
        "csName": "FlagTaxPaymentDate",
        "label": "FlagTaxPaymentDate",
        "type": "date",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "flagPtmCoc",
        "csName": "FlagPtmCoc",
        "label": "FlagPtmCoc",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "flagModel",
        "csName": "FlagModel",
        "label": "FlagModel",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "valFrom",
        "csName": "ValFrom",
        "label": "ValFrom",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "valTo",
        "csName": "ValTo",
        "label": "ValTo",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagDutyComplete",
        "csName": "FlagDutyComplete",
        "label": "FlagDutyComplete",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "dutyCompleteValFrom",
        "csName": "DutyCompleteValFrom",
        "label": "DutyCompleteValFrom",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dutyCompleteValTo",
        "csName": "DutyCompleteValTo",
        "label": "DutyCompleteValTo",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-email-staff-warnings",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstEmailStaffWarning",
    "title": "Email cảnh báo nhân viên (Mst_EmailStaffWarning)",
    "path": "/mst-email-staff-warnings",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "emailSWCode",
        "csName": "EmailSWCode",
        "label": "EmailSWCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "emailSWValue",
        "csName": "EmailSWValue",
        "label": "EmailSWValue",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Cảnh báo Hệ thống"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_EmailStaffWarning · Danh sách nhận cảnh báo"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-form-business-supports",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstFormBusinessSupport",
    "title": "Hình thức hỗ trợ kinh doanh (Mst_FormBusinessSupport)",
    "path": "/mst-form-business-supports",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "formBusinessSupportCode",
        "csName": "FormBusinessSupportCode",
        "label": "FormBusinessSupportCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "formBusinessSupportName",
        "csName": "FormBusinessSupportName",
        "label": "FormBusinessSupportName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Chính sách Bán hàng"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_FormBusinessSupport · Hình thức hỗ trợ KD"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-insurance-companies",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstInsuranceCompany",
    "title": "Công ty bảo hiểm (Mst_InsuranceCompany)",
    "path": "/mst-insurance-companies",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "insCompanyCode",
        "csName": "InsCompanyCode",
        "label": "InsCompanyCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "insCompanyName",
        "csName": "InsCompanyName",
        "label": "InsCompanyName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bizUserType",
        "csName": "BizUserType",
        "label": "BizUserType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-insurance-fees",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstInsuranceFee",
    "title": "Phí bảo hiểm vận chuyển (Mst_InsuranceFee)",
    "path": "/mst-insurance-fees",
    "keyParam": "contractNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "insuranceContractNo",
        "csName": "InsuranceContractNo",
        "label": "InsuranceContractNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "insurancePercent",
        "csName": "InsurancePercent",
        "label": "InsurancePercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "effStartDate",
        "csName": "EffStartDate",
        "label": "EffStartDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Bảo hiểm & Vận tải"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_InsuranceFee · Tỷ lệ phí BH vận chuyển xe"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-insurance-types",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstInsuranceType",
    "title": "Loại hình bảo hiểm (Mst_InsuranceType)",
    "path": "/mst-insurance-types",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "insCompanyCode",
        "csName": "InsCompanyCode",
        "label": "InsCompanyCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "insTypeCode",
        "csName": "InsTypeCode",
        "label": "InsTypeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "effectiveDate",
        "csName": "EffectiveDate",
        "label": "EffectiveDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "insTypeName",
        "csName": "InsTypeName",
        "label": "InsTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "rate",
        "csName": "Rate",
        "label": "Rate",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-inventory-costs",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstInventoryCost",
    "title": "Chi phí lưu kho theo Model (Mst_InventoryCost)",
    "path": "/mst-inventory-costs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "costTypeCode",
        "csName": "CostTypeCode",
        "label": "CostTypeCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "costTypeName",
        "csName": "CostTypeName",
        "label": "CostTypeName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "storageCode",
        "csName": "StorageCode",
        "label": "StorageCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "storageName",
        "csName": "StorageName",
        "label": "StorageName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-invoice-ids",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstInvoiceID",
    "title": "Ký hiệu hóa đơn (Mst_InvoiceID)",
    "path": "/mst-invoice-ids",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "InvoiceIDType",
        "label": "InvoiceIDType",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "invoiceIDCode",
        "csName": "InvoiceIDCode",
        "label": "InvoiceIDCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "invoiceIDType",
        "csName": "InvoiceIDType",
        "label": "InvoiceIDType",
        "type": "text",
        "required": true,
        "defaultVal": "HTC"
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày phát hành ký hiệu",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hóa đơn VAT HTC"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_InvoiceID · Ký hiệu mẫu hóa đơn điện tử"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-invoice-setups",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstInvoiceSetup",
    "title": "Thiết lập xuất hóa đơn theo Model (Mst_InvoiceSetup)",
    "path": "/mst-invoice-setups",
    "keyParam": "modelCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "Mã dòng xe",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagInvoiceHTMV",
        "csName": "FlagInvoiceHTMV",
        "label": "FlagInvoiceHTMV",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "flagInvoiceTCG",
        "csName": "FlagInvoiceTCG",
        "label": "FlagInvoiceTCG",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hóa đơn VAT HTC"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_InvoiceSetup · Pháp nhân xuất HĐ theo Model"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-maintain-tasks",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstMaintainTask",
    "title": "Công việc bảo dưỡng (Mst_MaintainTask)",
    "path": "/mst-maintain-tasks",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "mtnTkCode",
        "csName": "MtnTkCode",
        "label": "MtnTkCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mtnTkName",
        "csName": "MtnTkName",
        "label": "MtnTkName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mtnTkType",
        "csName": "MtnTkType",
        "label": "MtnTkType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Dịch vụ & PDI"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_MaintainTask · Hạng mục bảo dưỡng lưu kho"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-maintain-task-items",
    "wave": "W17",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstMaintainTaskItem",
    "title": "Hạng mục bảo dưỡng (Mst_MaintainTaskItem)",
    "path": "/mst-maintain-task-items",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "mtnTkCode",
        "csName": "MtnTkCode",
        "label": "MtnTkCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mtnTkItemCode",
        "csName": "MtnTkItemCode",
        "label": "MtnTkItemCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mtnTkItemName",
        "csName": "MtnTkItemName",
        "label": "MtnTkItemName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "viewIdx",
        "csName": "ViewIdx",
        "label": "ViewIdx",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-map-vin-supply-distribution-sums",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstMapVINSupplyDistributionSum",
    "title": "Tổng hợp cung ứng phân phối VIN (Mst_MapVINSupplyDistributionSum)",
    "path": "/mst-map-vin-supply-distribution-sums",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "spdbsCode",
        "csName": "SPDBSCode",
        "label": "SPDBSCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "spdbsName",
        "csName": "SPDBSName",
        "label": "SPDBSName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Cấu hình MapVIN"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_MapVINSupplyDistributionSum"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-marriages",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstMarriage",
    "title": "Tình trạng hôn nhân (Mst_Marriage)",
    "path": "/mst-marriages",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "marriageCode",
        "csName": "MarriageCode",
        "label": "MarriageCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Description",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khách hàng & CSKH"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_Marriage · Tình trạng hôn nhân KH"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-min-inventories",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstMinInventory",
    "title": "Tồn kho tối thiểu (Mst_MinInventory)",
    "path": "/mst-min-inventories",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "qtyInv",
        "csName": "QtyInv",
        "label": "QtyInv",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-mng-rate-ton-kho-ban-hangs",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstMngRateTonKhoBanHang",
    "title": "Ngưỡng tồn kho bán hàng (Mst_MngRateTonKhoBanHang)",
    "path": "/mst-mng-rate-ton-kho-ban-hangs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "nguongBH",
        "csName": "NguongBH",
        "label": "NguongBH",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "md_DealerName",
        "csName": "md_DealerName",
        "label": "md_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcm_ModelName",
        "csName": "mcm_ModelName",
        "label": "mcm_ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-org-cks",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstOrgCKS",
    "title": "Chữ ký số tổ chức (OrgCKS) (Mst_OrgCKS)",
    "path": "/mst-org-cks",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "orgCKSNumber",
        "csName": "OrgCKSNumber",
        "label": "OrgCKSNumber",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "orgCKSOrg",
        "csName": "OrgCKSOrg",
        "label": "OrgCKSOrg",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "effDTimeStart",
        "csName": "EffDTimeStart",
        "label": "EffDTimeStart",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "effDTimeEnd",
        "csName": "EffDTimeEnd",
        "label": "EffDTimeEnd",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "subject",
        "csName": "Subject",
        "label": "Subject",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "nntFullName",
        "csName": "NNTFullName",
        "label": "NNTFullName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      }
    ]
  },
  {
    "id": "mst-param-pdis",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstParamPDI",
    "title": "Tham số hệ thống PDI (Mst_ParamPDI)",
    "path": "/mst-param-pdis",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "paramCode",
        "csName": "ParamCode",
        "label": "ParamCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "paramValue",
        "csName": "ParamValue",
        "label": "ParamValue",
        "type": "text",
        "required": true,
        "defaultVal": "0"
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Dịch vụ & PDI"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_ParamPDI · Tham số quy trình PDI"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-parts",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstPart",
    "title": "Vật tư phụ tùng (Mst_Part)",
    "path": "/mst-parts",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "partCode",
        "csName": "PartCode",
        "label": "PartCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "partName",
        "csName": "PartName",
        "label": "PartName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "partNameFS",
        "csName": "PartNameFS",
        "label": "PartNameFS",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "partDesc",
        "csName": "PartDesc",
        "label": "PartDesc",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "partUnitCodeStd",
        "csName": "PartUnitCodeStd",
        "label": "PartUnitCodeStd",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "partUnitCodeDefault",
        "csName": "PartUnitCodeDefault",
        "label": "PartUnitCodeDefault",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-payment-types",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstPaymentType",
    "title": "Hình thức thanh toán (Mst_PaymentType)",
    "path": "/mst-payment-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "paymentType",
        "csName": "PaymentType",
        "label": "PaymentType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "paymentTypeName",
        "csName": "PaymentTypeName",
        "label": "PaymentTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Tài chính Kế toán"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_PaymentType · Tiền mặt / Chuyển khoản / BLNH"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-plants",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstPlant",
    "title": "Nhà máy sản xuất (Mst_Plant)",
    "path": "/mst-plants",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "plantCode",
        "csName": "PlantCode",
        "label": "PlantCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "plantName",
        "csName": "PlantName",
        "label": "PlantName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Sản xuất & Nhà máy"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_Plant · Nhà máy HTMV / Cảng nhập khẩu"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-point-regis",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstPointRegis",
    "title": "Điểm giao nhận xe đăng ký (Mst_PointRegis)",
    "path": "/mst-point-regis",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "pointRegisCode",
        "csName": "PointRegisCode",
        "label": "PointRegisCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "pointRegisName",
        "csName": "PointRegisName",
        "label": "PointRegisName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mapLongitude",
        "csName": "MapLongitude",
        "label": "MapLongitude",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mapLatitude",
        "csName": "MapLatitude",
        "label": "MapLatitude",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "radius",
        "csName": "Radius",
        "label": "Radius",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "md_DealerName",
        "csName": "md_DealerName",
        "label": "md_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-ports",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstPort",
    "title": "Cảng biển (Mst_Port)",
    "path": "/mst-ports",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "portCode",
        "csName": "PortCode",
        "label": "PortCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "portName",
        "csName": "PortName",
        "label": "PortName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "portAddress",
        "csName": "PortAddress",
        "label": "PortAddress",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "portType",
        "csName": "PortType",
        "label": "PortType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-port-types",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstPortType",
    "title": "Loại cảng (Mst_PortType)",
    "path": "/mst-port-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "portType",
        "csName": "PortType",
        "label": "PortType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "portTypeName",
        "csName": "PortTypeName",
        "label": "PortTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Xuất nhập khẩu"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_PortType · Cảng biển nhập xe CBU/CKD"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-positions",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstPosition",
    "title": "Chức vụ nhân sự (Mst_Position)",
    "path": "/mst-positions",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "positionCode",
        "csName": "PositionCode",
        "label": "PositionCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "positionDesc",
        "csName": "PositionDesc",
        "label": "PositionDesc",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Tổ chức & Nhân sự"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_Position · Chức danh TVBH / GĐBH / Kế toán"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-qualifications",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstQualification",
    "title": "Trình độ chuyên môn (Mst_Qualification)",
    "path": "/mst-qualifications",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "qualificationCode",
        "csName": "QualificationCode",
        "label": "QualificationCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "qualificationName",
        "csName": "QualificationName",
        "label": "QualificationName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Tổ chức & Nhân sự"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_Qualification · Trình độ học vấn nhân sự"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-quotas",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstQuota",
    "title": "Chương trình Quota nâng cấp ĐH (Mst_Quota)",
    "path": "/mst-quotas",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "SOApprDateFrom",
        "label": "SOApprDateFrom",
        "type": "date"
      },
      {
        "name": "SOApprDateTo",
        "label": "SOApprDateTo",
        "type": "date"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "quotaCode",
        "csName": "QuotaCode",
        "label": "QuotaCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "quotaName",
        "csName": "QuotaName",
        "label": "QuotaName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCondition",
        "csName": "ModelCondition",
        "label": "ModelCondition",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelPromotion",
        "csName": "ModelPromotion",
        "label": "ModelPromotion",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCodeCondition",
        "csName": "SpecCodeCondition",
        "label": "SpecCodeCondition",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCodePromotion",
        "csName": "SpecCodePromotion",
        "label": "SpecCodePromotion",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "qtyCondition",
        "csName": "QtyCondition",
        "label": "QtyCondition",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "qtyPromotion",
        "csName": "QtyPromotion",
        "label": "QtyPromotion",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "soApprDateFrom",
        "csName": "SOApprDateFrom",
        "label": "SOApprDateFrom",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "soApprDateToInit",
        "csName": "SOApprDateToInit",
        "label": "SOApprDateToInit",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "soApprDateTo",
        "csName": "SOApprDateTo",
        "label": "SOApprDateTo",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "md_DealerName",
        "csName": "md_DealerName",
        "label": "md_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcm1_ModelNameCondition",
        "csName": "mcm1_ModelNameCondition",
        "label": "mcm1_ModelNameCondition",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcm2_ModelNamePromotion",
        "csName": "mcm2_ModelNamePromotion",
        "label": "mcm2_ModelNamePromotion",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcs1_SpecDescriptionCondition",
        "csName": "mcs1_SpecDescriptionCondition",
        "label": "mcs1_SpecDescriptionCondition",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcs2_SpecDescriptionPromotion",
        "csName": "mcs2_SpecDescriptionPromotion",
        "label": "mcs2_SpecDescriptionPromotion",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-rate-appr-order-model-maxes",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstRateApprOrderModelMax",
    "title": "Tỷ lệ duyệt ĐH tối đa (Mst_RateApprOrderModelMax)",
    "path": "/mst-rate-appr-order-model-maxes",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "rateApprMax",
        "csName": "RateApprMax",
        "label": "RateApprMax",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "md_DealerName",
        "csName": "md_DealerName",
        "label": "md_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mcm_ModelName",
        "csName": "mcm_ModelName",
        "label": "mcm_ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-registration-infos",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstRegistrationInfo",
    "title": "Thông tin đăng ký xe (Mst_RegistrationInfo)",
    "path": "/mst-registration-infos",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "registYear",
        "csName": "RegistYear",
        "label": "RegistYear",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "provinceName",
        "csName": "ProvinceName",
        "label": "ProvinceName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "qty",
        "csName": "Qty",
        "label": "Qty",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "registPercent",
        "csName": "RegistPercent",
        "label": "RegistPercent",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "totalAmount",
        "csName": "TotalAmount",
        "label": "TotalAmount",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-req-invoice-types",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstReqInvoiceType",
    "title": "Loại ĐN xuất hóa đơn (Mst_ReqInvoiceType)",
    "path": "/mst-req-invoice-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "reqInvoiceType",
        "csName": "ReqInvoiceType",
        "label": "ReqInvoiceType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "reqInvoiceTypeName",
        "csName": "ReqInvoiceTypeName",
        "label": "ReqInvoiceTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hóa đơn VAT HTC"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_ReqInvoiceType · Loại đề nghị xuất HĐ"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-salesman-certificates",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstSalesManCertificate",
    "title": "Chứng chỉ NVBH (Mst_SalesManCertificate)",
    "path": "/mst-salesman-certificates",
    "keyParam": "smCerNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "DepartmentCode",
        "label": "DepartmentCode",
        "type": "text"
      },
      {
        "name": "SMType",
        "label": "SMType",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "smCerNo",
        "csName": "SMCerNo",
        "label": "SMCerNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "smCode",
        "csName": "SMCode",
        "label": "SMCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "smHyundaiCode",
        "csName": "SMHyundaiCode",
        "label": "SMHyundaiCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "smName",
        "csName": "SMName",
        "label": "SMName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "DepartmentCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "smType",
        "csName": "SMType",
        "label": "SMType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "certificateCode",
        "csName": "CertificateCode",
        "label": "CertificateCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "certificateName",
        "csName": "CertificateName",
        "label": "CertificateName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "effStartCertificate",
        "csName": "EffStartCertificate",
        "label": "EffStartCertificate",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "effEndCertificate",
        "csName": "EffEndCertificate",
        "label": "EffEndCertificate",
        "type": "date",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-salesman-types",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstSalesManType",
    "title": "Loại nhân viên bán hàng (Mst_SalesManType)",
    "path": "/mst-salesman-types",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "DepartmentCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "smType",
        "csName": "SMType",
        "label": "SMType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "smTypeName",
        "csName": "SMTypeName",
        "label": "SMTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagEmail",
        "csName": "FlagEmail",
        "label": "FlagEmail",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-salesman-type-certificates",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstSalesManTypeCertificate",
    "title": "Chứng chỉ theo loại NVBH (Mst_SalesManTypeCertificate)",
    "path": "/mst-salesman-type-certificates",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "departmentCode",
        "csName": "DepartmentCode",
        "label": "DepartmentCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "smType",
        "csName": "SMType",
        "label": "SMType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "certificateCode",
        "csName": "CertificateCode",
        "label": "CertificateCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "certificateName",
        "csName": "CertificateName",
        "label": "CertificateName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-sales-order-types",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstSalesOrderType",
    "title": "Loại đơn đặt hàng (Mst_SalesOrderType)",
    "path": "/mst-sales-order-types",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "soType",
        "csName": "SOType",
        "label": "SOType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "soTypeName",
        "csName": "SOTypeName",
        "label": "SOTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "label": "Hiệu lực",
        "type": "text",
        "readOnly": true,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTimeUTC",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Đặt hàng Bán buôn"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_SalesOrderType · Kế hoạch (U) / Đột xuất"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-sales-policies",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstSalesPolicy",
    "title": "Chính sách bán hàng (Mst_SalesPolicy)",
    "path": "/mst-sales-policies",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "spCode",
        "csName": "SPCode",
        "label": "SPCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "spName",
        "csName": "SPName",
        "label": "SPName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "sop_p01",
        "csName": "SOP_P01",
        "label": "SOP_P01",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sop_p02",
        "csName": "SOP_P02",
        "label": "SOP_P02",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sop_p03",
        "csName": "SOP_P03",
        "label": "SOP_P03",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sop_p11",
        "csName": "SOP_P11",
        "label": "SOP_P11",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sop_p12",
        "csName": "SOP_P12",
        "label": "SOP_P12",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sop_p13",
        "csName": "SOP_P13",
        "label": "SOP_P13",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sou_p01",
        "csName": "SOU_P01",
        "label": "SOU_P01",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sou_p02",
        "csName": "SOU_P02",
        "label": "SOU_P02",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sou_p03",
        "csName": "SOU_P03",
        "label": "SOU_P03",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sou_p11",
        "csName": "SOU_P11",
        "label": "SOU_P11",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sou_p12",
        "csName": "SOU_P12",
        "label": "SOU_P12",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sou_p13",
        "csName": "SOU_P13",
        "label": "SOU_P13",
        "type": "text",
        "required": false,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-setting-run-jobs",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstSettingRunJob",
    "title": "Cấu hình chạy Job (Mst_SettingRunJob)",
    "path": "/mst-setting-run-jobs",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "jobCode",
        "csName": "JobCode",
        "label": "JobCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "jobName",
        "csName": "JobName",
        "label": "JobName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hệ thống & Tích hợp"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_SettingRunJob · Cấu hình tác vụ nền"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-source-invoices",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstSourceInvoice",
    "title": "Nguồn xuất hóa đơn (Mst_SourceInvoice)",
    "path": "/mst-source-invoices",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "sourceInvoiceCode",
        "csName": "SourceInvoiceCode",
        "label": "SourceInvoiceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "networkID",
        "csName": "NetworkID",
        "label": "NetworkID",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "sourceInvoiceName",
        "csName": "SourceInvoiceName",
        "label": "SourceInvoiceName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-storages",
    "wave": "W18",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstStorage",
    "title": "Kho bãi xe (Mst_Storage)",
    "path": "/mst-storages",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "StorageType",
        "label": "StorageType",
        "type": "text"
      },
      {
        "name": "FlagInventoryCost",
        "label": "FlagInventoryCost",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "storageCode",
        "csName": "StorageCode",
        "label": "StorageCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "storageName",
        "csName": "StorageName",
        "label": "StorageName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "storageAddress",
        "csName": "StorageAddress",
        "label": "StorageAddress",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "storageType",
        "csName": "StorageType",
        "label": "StorageType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagInventoryCost",
        "csName": "FlagInventoryCost",
        "label": "FlagInventoryCost",
        "type": "text",
        "required": false,
        "defaultVal": "0"
      }
    ]
  },
  {
    "id": "mst-storage-area-rates",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstStorageAreaRate",
    "title": "Tỷ lệ cầu map kho theo vùng miền (Mst_StorageAreaRate)",
    "path": "/mst-storage-area-rates",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "StorageCode",
        "label": "StorageCode",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "storageCode",
        "csName": "StorageCode",
        "label": "StorageCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorExtCode",
        "csName": "ColorExtCode",
        "label": "ColorExtCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorExtNameVN",
        "csName": "ColorExtNameVN",
        "label": "ColorExtNameVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mbtVal",
        "csName": "MBTVal",
        "label": "MBTVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mbVal",
        "csName": "MBVal",
        "label": "MBVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mtVal",
        "csName": "MTVal",
        "label": "MTVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mnVal",
        "csName": "MNVal",
        "label": "MNVal",
        "type": "number",
        "required": true,
        "defaultVal": ""
      }
    ]
  },
  {
    "id": "mst-storage-globals",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstStorageGlobal",
    "title": "Kho toàn cầu theo Model (Mst_StorageGlobal)",
    "path": "/mst-storage-globals",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "storageCode",
        "csName": "StorageCode",
        "label": "StorageCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "storageName",
        "csName": "StorageName",
        "label": "StorageName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-sys-config-invoices",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstSysConfigInvoice",
    "title": "Cấu hình hóa đơn điện tử QInvoice (Mst_SysConfigInvoice)",
    "path": "/mst-sys-config-invoices",
    "keyParam": "dealerCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "mst",
        "csName": "MST",
        "label": "MST",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "userCodeInvoice",
        "csName": "UserCodeInvoice",
        "label": "UserCodeInvoice",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "userPassInvoice",
        "csName": "UserPassInvoice",
        "label": "UserPassInvoice",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "orgIDInvoice",
        "csName": "OrgIDInvoice",
        "label": "OrgIDInvoice",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "networkIDInvoice",
        "csName": "NetworkIDInvoice",
        "label": "NetworkIDInvoice",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "tInvoiceCode",
        "csName": "TInvoiceCode",
        "label": "TInvoiceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-tcg-car-prices",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstTCGCarPrice",
    "title": "Bảng giá xe TCG (Mst_TCGCarPrice)",
    "path": "/mst-tcg-car-prices",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "SOType",
        "label": "SOType",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "soType",
        "csName": "SOType",
        "label": "SOType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "effectiveDate",
        "csName": "EffectiveDate",
        "label": "EffectiveDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "unitPrice",
        "csName": "UnitPrice",
        "label": "UnitPrice",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-tcg-car-sale-prices",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstTCGCarSalePrice",
    "title": "Giá bán xe TCG (Mst_TCGCarSalePrice)",
    "path": "/mst-tcg-car-sale-prices",
    "keyParam": "specCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "unitPrice",
        "csName": "UnitPrice",
        "label": "UnitPrice",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Bảng giá Xe"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_TCGCarSalePrice · Giá bán chuẩn TCG"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-trainings",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstTraining",
    "title": "Khóa đào tạo (Mst_Training)",
    "path": "/mst-trainings",
    "keyParam": "trainingCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "TrainingUserCode",
        "label": "TrainingUserCode",
        "type": "text"
      },
      {
        "name": "TrainingName",
        "label": "TrainingName",
        "type": "text"
      },
      {
        "name": "TrainingDepartment",
        "label": "TrainingDepartment",
        "type": "text"
      },
      {
        "name": "DealerCode",
        "label": "DealerCode",
        "type": "text"
      },
      {
        "name": "Trainer",
        "label": "Trainer",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "trainingCode",
        "csName": "TrainingCode",
        "label": "TrainingCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "trainingUserCode",
        "csName": "TrainingUserCode",
        "label": "TrainingUserCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "trainingName",
        "csName": "TrainingName",
        "label": "TrainingName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "trainingDepartment",
        "csName": "TrainingDepartment",
        "label": "TrainingDepartment",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "trainingDepartmentName",
        "csName": "TrainingDepartmentName",
        "label": "TrainingDepartmentName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "dealerCode",
        "csName": "DealerCode",
        "label": "DealerCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "dealerName",
        "csName": "DealerName",
        "label": "DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "trainer",
        "csName": "Trainer",
        "label": "Trainer",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "trainerName",
        "csName": "TrainerName",
        "label": "TrainerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "trainerTypeName",
        "csName": "TrainerTypeName",
        "label": "TrainerTypeName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "description",
        "csName": "Description",
        "label": "Description",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-training-dtls",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstTrainingDtl",
    "title": "Chi tiết đào tạo nhân sự (Mst_TrainingDtl)",
    "path": "/mst-training-dtls",
    "keyParam": "trainingDtlCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "TrainingCode",
        "label": "TrainingCode",
        "type": "text"
      },
      {
        "name": "SMHyundaiCode",
        "label": "SMHyundaiCode",
        "type": "text"
      },
      {
        "name": "OrganizeDate",
        "label": "OrganizeDate",
        "type": "date"
      },
      {
        "name": "SMName",
        "label": "SMName",
        "type": "text"
      },
      {
        "name": "TrainingName",
        "label": "TrainingName",
        "type": "text"
      }
    ],
    "fields": [
      {
        "name": "trainingDtlCode",
        "csName": "TrainingDtlCode",
        "label": "TrainingDtlCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "trainingCode",
        "csName": "TrainingCode",
        "label": "TrainingCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "smHyundaiCode",
        "csName": "SMHyundaiCode",
        "label": "SMHyundaiCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "smCode",
        "csName": "SMCode",
        "label": "SMCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "formalityTraining",
        "csName": "FormalityTraining",
        "label": "FormalityTraining",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "organizeDate",
        "csName": "OrganizeDate",
        "label": "OrganizeDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "place",
        "csName": "Place",
        "label": "Place",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "resultIn",
        "csName": "ResultIn",
        "label": "ResultIn",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "resultOut",
        "csName": "ResultOut",
        "label": "ResultOut",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "ms_SMName",
        "csName": "MS_SMName",
        "label": "MS_SMName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "md_DealerCode",
        "csName": "MD_DealerCode",
        "label": "MD_DealerCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "md_DealerName",
        "csName": "MD_DealerName",
        "label": "MD_DealerName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-transporters",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstTransporter",
    "title": "Đơn vị vận tải (Mst_Transporter)",
    "path": "/mst-transporters",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "transporterCode",
        "csName": "TransporterCode",
        "label": "TransporterCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "transporterName",
        "csName": "TransporterName",
        "label": "TransporterName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "transportContractNo",
        "csName": "TransportContractNo",
        "label": "TransportContractNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "address",
        "csName": "Address",
        "label": "Address",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "phoneNo",
        "csName": "PhoneNo",
        "label": "PhoneNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "faxNo",
        "csName": "FaxNo",
        "label": "FaxNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "directorFullName",
        "csName": "DirectorFullName",
        "label": "DirectorFullName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "directorPhoneNo",
        "csName": "DirectorPhoneNo",
        "label": "DirectorPhoneNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "contactorFullName",
        "csName": "ContactorFullName",
        "label": "ContactorFullName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "contactorPhoneNo",
        "csName": "ContactorPhoneNo",
        "label": "ContactorPhoneNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "bizUserType",
        "csName": "BizUserType",
        "label": "BizUserType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-transporter-cars",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstTransporterCar",
    "title": "Xe chuyên chở ĐVVT (Mst_TransporterCar)",
    "path": "/mst-transporter-cars",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "TransporterCode",
        "label": "TransporterCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "transporterCode",
        "csName": "TransporterCode",
        "label": "TransporterCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "plateNo",
        "csName": "PlateNo",
        "label": "PlateNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Vận tải & Logistics"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_TransporterCar · Xe lồng ĐVVT"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-transporter-drivers",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstTransporterDriver",
    "title": "Tài xế ĐVVT (Mst_TransporterDriver)",
    "path": "/mst-transporter-drivers",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "TransporterCode",
        "label": "TransporterCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "transporterCode",
        "csName": "TransporterCode",
        "label": "TransporterCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "driverId",
        "csName": "DriverId",
        "label": "DriverId",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "driverFullName",
        "csName": "DriverFullName",
        "label": "DriverFullName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "driverLicenseNo",
        "csName": "DriverLicenseNo",
        "label": "DriverLicenseNo",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "driverPhoneNo",
        "csName": "DriverPhoneNo",
        "label": "DriverPhoneNo",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-unit-price-avns",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstUnitPriceAVN",
    "title": "Đơn giá đầu AVN (Mst_UnitPriceAVN)",
    "path": "/mst-unit-price-avns",
    "keyParam": "avnCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "avnCode",
        "csName": "AVNCode",
        "label": "AVNCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "avnCodeUser",
        "csName": "AVNCodeUser",
        "label": "AVNCodeUser",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "avnName",
        "csName": "AVNName",
        "label": "AVNName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "unitPrice",
        "csName": "UnitPrice",
        "label": "UnitPrice",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-unit-price-gps",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstUnitPriceGPS",
    "title": "Đơn giá thiết bị GPS (Mst_UnitPriceGPS)",
    "path": "/mst-unit-price-gps",
    "keyParam": "contractNo",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "contractNo",
        "csName": "ContractNo",
        "label": "Số hợp đồng ngoại",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "unitPrice",
        "csName": "UnitPrice",
        "label": "UnitPrice",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "effStartDate",
        "csName": "EffStartDate",
        "label": "EffStartDate",
        "type": "date",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Thiết bị & Phụ kiện"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_UnitPriceGPS · Đơn giá thiết bị định vị GPS"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-up-avm-specs",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstUPAVMSpec",
    "title": "Đơn giá AVM theo Spec (Mst_UPAVMSpec)",
    "path": "/mst-up-avm-specs",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "avmCode",
        "csName": "AVMCode",
        "label": "AVMCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "unitPrice",
        "csName": "UnitPrice",
        "label": "UnitPrice",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-vin-production-year-actuals",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstVINProductionYearActual",
    "title": "Năm SX thực tế theo ký tự VIN (Mst_VINProductionYear_Actual)",
    "path": "/mst-vin-production-year-actuals",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "assemblyStatus",
        "csName": "AssemblyStatus",
        "label": "AssemblyStatus",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "vinCharacters",
        "csName": "VINCharacters",
        "label": "VINCharacters",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "productionYear",
        "csName": "ProductionYear",
        "label": "ProductionYear",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Thông số Kỹ thuật xe"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_VINProductionYear_Actual · Ký tự thứ 10 VIN"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-warranty-expires",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstWarrantyExpires",
    "title": "Thời hạn bảo hành theo Model (Mst_WarrantyExpires)",
    "path": "/mst-warranty-expires",
    "keyParam": "modelCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "warrantyExpires",
        "csName": "WarrantyExpires",
        "label": "WarrantyExpires",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "warrantyKM",
        "csName": "WarrantyKM",
        "label": "WarrantyKM",
        "type": "number",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "mcm_ModelName",
        "csName": "mcm_ModelName",
        "label": "mcm_ModelName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "createdDate",
        "label": "Ngày tạo",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "createdBy",
        "label": "Người tạo",
        "type": "text",
        "readOnly": true
      }
    ]
  },
  {
    "id": "mst-ws-price-groups",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstWSPriceGroup",
    "title": "Nhóm giá bán buôn/sỉ (Mst_WSPriceGroup)",
    "path": "/mst-ws-price-groups",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "wsPriceGroupCode",
        "csName": "WSPriceGroupCode",
        "label": "WSPriceGroupCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "wsPriceGroupName",
        "csName": "WSPriceGroupName",
        "label": "WSPriceGroupName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Ghi chú",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Bảng giá Xe"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_WSPriceGroup · Nhóm giá bán buôn theo ĐL"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-ws-price-group-provinces",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstWSPriceGroupProvince",
    "title": "Nhóm giá bán sỉ theo Tỉnh/TP (Mst_WSPriceGroupProvince)",
    "path": "/mst-ws-price-group-provinces",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "wsPriceGroupCode",
        "csName": "WSPriceGroupCode",
        "label": "WSPriceGroupCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "wsPriceGroupName",
        "csName": "WSPriceGroupName",
        "label": "WSPriceGroupName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "provinceName",
        "csName": "ProvinceName",
        "label": "ProvinceName",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "remark",
        "csName": "Remark",
        "label": "Remark",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mst-zones",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstZone",
    "title": "Phân vùng thị trường HTV (Mst_Zone)",
    "path": "/mst-zones",
    "keyParam": "code",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "zoneCode",
        "csName": "ZoneCode",
        "label": "ZoneCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "zoneName",
        "csName": "ZoneName",
        "label": "ZoneName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mạng lưới Đại lý"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_Zone · Phân vùng thị trường Bắc/Trung/Nam"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mms-mst-car-colors",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MMSMstCarColor",
    "title": "Màu xe đồng bộ MMS (MMS_MstCarColor)",
    "path": "/mms-mst-car-colors",
    "keyParam": "id",
    "canCreate": true,
    "canEdit": false,
    "canDelete": false,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "colorCode",
        "csName": "ColorCode",
        "label": "ColorCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "color_VN_Combined",
        "csName": "Color_VN_Combined",
        "label": "Color_VN_Combined",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "color_EN_Combined",
        "csName": "Color_EN_Combined",
        "label": "Color_EN_Combined",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorExtNameVN",
        "csName": "ColorExtNameVN",
        "label": "ColorExtNameVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorIntNameVN",
        "csName": "ColorIntNameVN",
        "label": "ColorIntNameVN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorExtNameEN",
        "csName": "ColorExtNameEN",
        "label": "ColorExtNameEN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "colorIntNameEN",
        "csName": "ColorIntNameEN",
        "label": "ColorIntNameEN",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mms-mst-car-models",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MMSMstCarModel",
    "title": "Model xe đồng bộ MMS (MMS_MstCarModel)",
    "path": "/mms-mst-car-models",
    "keyParam": "modelCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "ModelCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelProductionCode",
        "csName": "ModelProductionCode",
        "label": "ModelProductionCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "modelType",
        "csName": "ModelType",
        "label": "ModelType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "modelName",
        "csName": "ModelName",
        "label": "ModelName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "segmentType",
        "csName": "SegmentType",
        "label": "SegmentType",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagUseSteelXLR",
        "csName": "FlagUseSteelXLR",
        "label": "FlagUseSteelXLR",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagUseElectric",
        "csName": "FlagUseElectric",
        "label": "FlagUseElectric",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "FlagActive",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      }
    ]
  },
  {
    "id": "mms-mst-car-specs",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MMSMstCarSpec",
    "title": "Spec xe đồng bộ MMS (MMS_MstCarSpec)",
    "path": "/mms-mst-car-specs",
    "keyParam": "specCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "ModelCode",
        "label": "ModelCode",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "specCode",
        "csName": "SpecCode",
        "label": "SpecCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "specDescription",
        "csName": "SpecDescription",
        "label": "SpecDescription",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "modelCode",
        "csName": "ModelCode",
        "label": "Mã dòng xe",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Đồng bộ MMS"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "MMS_MstCarSpec · Đặc tả xe đồng bộ nhà máy MMS"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mms-mst-mnf-pl-order-types",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MMSMstMnfPlOrderType",
    "title": "Loại đơn hàng KHSX MMS (MMS_MstMnfPlOrderType)",
    "path": "/mms-mst-mnf-pl-order-types",
    "keyParam": "ordType",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "ordType",
        "csName": "OrdType",
        "label": "OrdType",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "ordTypeName",
        "csName": "OrdTypeName",
        "label": "OrdTypeName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Đồng bộ MMS"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "MMS_MstMnfPlOrderType · Loại KHSX MMS"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "ztemp-mst-provinces",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "ZTempMstProvince",
    "title": "Tỉnh/Thành phố (ZTemp) (ZTemp_MstProvince)",
    "path": "/ztemp-mst-provinces",
    "keyParam": "provinceCode",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "provinceCode",
        "csName": "ProvinceCode",
        "label": "ProvinceCode",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "areaCode",
        "csName": "AreaCode",
        "label": "AreaCode",
        "type": "text",
        "required": false,
        "defaultVal": ""
      },
      {
        "name": "provinceName",
        "csName": "ProvinceName",
        "label": "ProvinceName",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Địa giới hành chính"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "ZTemp_MstProvince · Dữ liệu chuyển đổi Tỉnh/TP"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  },
  {
    "id": "mst-loai-thungs",
    "wave": "W19",
    "group": "Danh mục hệ thống (Mst/MMS)",
    "code": "MstLoaiThung",
    "title": "Danh mục Loại thùng xe (Mst_LoaiThung)",
    "path": "/mst-loai-thungs",
    "keyParam": "loaiThung",
    "canCreate": true,
    "canEdit": true,
    "canDelete": true,
    "hasExport": false,
    "actions": [],
    "filters": [
      {
        "name": "KeyWord",
        "label": "KeyWord",
        "type": "text"
      },
      {
        "name": "FlagActive",
        "label": "FlagActive",
        "type": "text"
      },
      {
        "name": "PageIndex",
        "label": "PageIndex",
        "type": "number"
      }
    ],
    "fields": [
      {
        "name": "loaiThung",
        "csName": "LoaiThung",
        "label": "LoaiThung",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "tenLoaiThung",
        "csName": "TenLoaiThung",
        "label": "TenLoaiThung",
        "type": "text",
        "required": true,
        "defaultVal": ""
      },
      {
        "name": "flagActive",
        "csName": "FlagActive",
        "label": "Trạng thái (1=HL)",
        "type": "text",
        "required": false,
        "defaultVal": "1"
      },
      {
        "name": "logLUDateTime",
        "label": "Cập nhật cuối",
        "type": "date",
        "readOnly": true
      },
      {
        "name": "logLUBy",
        "label": "Người cập nhật",
        "type": "text",
        "readOnly": true
      },
      {
        "name": "id",
        "label": "Mã bản ghi (ID)",
        "type": "number",
        "readOnly": true
      },
      {
        "name": "masterDomain",
        "label": "Nhóm danh mục",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Hồ sơ Thùng xe"
      },
      {
        "name": "dataStandard",
        "label": "Chuẩn đối chiếu 2023.3",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Mst_LoaiThung · Thùng kín / Mui bạt / Lửng / Đông lạnh"
      },
      {
        "name": "syncScope",
        "label": "Phạm vi đồng bộ",
        "type": "text",
        "readOnly": true,
        "defaultVal": "HTV & Mạng lưới Đại lý"
      },
      {
        "name": "validationMode",
        "label": "Kiểm tra ràng buộc",
        "type": "text",
        "readOnly": true,
        "defaultVal": "Khóa duy nhất theo Org"
      }
    ]
  }
];

// =====================================================================
// P0-8 + P1: Việt hóa 100%, sửa keyParam, khôi phục thao tác, khai báo Details[]
// =====================================================================

/** Từ điển tên trường (khóa đã chuẩn hóa: chữ thường, bỏ ký tự đặc biệt) → nhãn tiếng Việt */
const VI_EXACT = {
  retrieveorderno: 'Số lệnh thu hồi', dealercode: 'Mã đại lý', dealercodeinput: 'Mã đại lý', dealer: 'Đại lý',
  bankbillmnno: 'Số biên bản hối phiếu', bankbilldate: 'Ngày lập hối phiếu', bankbillrecivedate: 'Ngày nhận hối phiếu',
  autoid: 'Mã tự động', caissuer: 'Đơn vị cấp chứng thư số (CA)', casubject: 'Chủ thể chứng thư số',
  fnexppercent: 'Tỷ lệ chi phí tài chính (%)', pmtdstcgpercent: 'Tỷ lệ chiết khấu thanh toán TCG (%)',
  vehiclestype: 'Loại phương tiện', numberofseats: 'Số chỗ ngồi', businessplancode: 'Mã kế hoạch kinh doanh',
  htcstaffincharge: 'Nhân viên HTC phụ trách', productionmonth: 'Tháng sản xuất', pmtmonth: 'Kỳ thanh toán (Tháng)',
  pmtmonthview: 'Tháng hiển thị thanh toán', transportinsno: 'Số chứng từ bảo hiểm vận tải',
  paymentbdno: 'Số chứng từ thanh toán BD', arearootcode: 'Mã vùng gốc', flagautopl: 'Tự động tạo Packing List',
  ordcategorytype: 'Phân loại danh mục đơn hàng', ordtype: 'Loại đơn đặt hàng', ordmonth: 'Tháng đơn hàng',
  pmtperiodstartdtime: 'Ngày bắt đầu kỳ thanh toán', pmtperiodenddtime: 'Ngày kết thúc kỳ thanh toán',
  termprevfrom: 'Kỳ hạn trước (từ ngày)', termprevto: 'Kỳ hạn trước (đến ngày)',
  modelcode: 'Mã dòng xe', speccode: 'Mã phiên bản', colorcode: 'Mã màu', deliveryorderno: 'Số lệnh xuất xe',
  guaranteeno: 'Số bảo lãnh', grtno: 'Số bảo lãnh', dealno: 'Số hợp đồng bán lẻ', invoiceno: 'Số hóa đơn',
  fromdate: 'Từ ngày', todate: 'Đến ngày', flagactive: 'Trạng thái hoạt động', createby: 'Người tạo',
  createdby: 'Người tạo', createdtime: 'Thời điểm tạo', createdate: 'Ngày tạo', createddate: 'Ngày tạo',
  vin: 'Số VIN', vinno: 'Số VIN', carid: 'Mã xe', keyword: 'Từ khóa', status: 'Trạng thái', remark: 'Ghi chú',
  pageindex: 'Trang', pagesize: 'Số dòng/trang', flagdatawh: 'Nguồn dữ liệu kho', onlyshortage: 'Chỉ hiện xe thiếu',
  flaghtc: 'Loại HTC/HTV', flagishtc: 'Loại HTC/HTV', socode: 'Mã đơn đặt hàng', sono: 'Số đơn đặt hàng',
  zonecode: 'Mã vùng', areacode: 'Mã khu vực', storagecode: 'Mã kho', storagecodeto: 'Kho đến',
  storagecodecurrent: 'Kho hiện tại', bankcode: 'Mã ngân hàng', mortagebankcode: 'Ngân hàng thế chấp',
  bank: 'Ngân hàng', transportercode: 'Mã đơn vị vận tải', provincecode: 'Mã tỉnh/thành', districtcode: 'Mã quận/huyện',
  logludatetime: 'Cập nhật cuối', logluby: 'Người cập nhật cuối', orgid: 'Đơn vị', id: 'Mã',
  tdatefrom: 'Từ ngày', tdateto: 'Đến ngày', tdate: 'Ngày báo cáo', planmonth: 'Tháng kế hoạch',
  rptyear: 'Năm báo cáo', rptdatestart: 'Từ ngày', rptdateend: 'Đến ngày', reporttype: 'Loại báo cáo',
  typereport: 'Loại báo cáo', ttcstatus: 'Trạng thái phạt', cptcstatus: 'Trạng thái CPTC',
  prstatus: 'Trạng thái dự kiến', flagearlycancel: 'Hủy sớm', flagconfirmtkng: 'Xác nhận TKNG',
  grtpaidstatus: 'Trạng thái đóng bảo lãnh', guaranteetype: 'Loại bảo lãnh', transpreqno: 'Số yêu cầu vận tải',
  storearcbno: 'Số điều chuyển đóng thùng',
  tcginvoicecode: 'Số hóa đơn xuất xưởng', drtcglistcode: 'Mã bảng kê giấy tờ', cbreqno: 'Số yêu cầu đóng thùng',
  storagerearrangeno: 'Số điều chuyển kho',
  // Bổ sung đầy đủ các cột báo cáo tổng hợp (Rpt_BaoCaoMoi & 89 báo cáo quản trị)
  ccdealercode: 'Mã đại lý', ccdealername: 'Tên đại lý', ccflagmapvin: 'Đã gán số khung',
  ososocode: 'Số đơn đặt hàng', osodapproveddate: 'Ngày duyệt đơn hàng', osodapprovedmonth: 'Tháng duyệt đơn hàng',
  cvcolorextcode: 'Mã màu ngoại thất', cvcolorextnamevn: 'Màu ngoại thất',
  cvcolorintcode: 'Mã màu nội thất', cvcolorintnamevn: 'Màu nội thất',
  cvcolorcode: 'Mã màu xe', cvcolorname: 'Tên màu xe', cvproductionmonth: 'Tháng sản xuất',
  cvspeccode: 'Mã phiên bản xe', cvspecdescription: 'Mô tả phiên bản xe', cvvin: 'Số khung xe',
  cvactualspec: 'Phiên bản thực tế', cvcodate: 'Ngày cấp xuất xưởng',
  unitpriceactual: 'Đơn giá thực tế', pmgdguaranteevalue: 'Giá trị bảo lãnh',
  dutydaysdeliveryenddate: 'Số ngày hoàn thành nghĩa vụ giao xe',
  colphatsinhtrongky: 'Phát sinh trong kỳ', colthang: 'Tháng', coltoncuoichuagiao: 'Tồn cuối chưa giao', coltuan: 'Tuần',
  conphaithu: 'Còn phải thu', amounttotalttc: 'Tổng tiền phạt chậm',
  acgradecode: 'Mã hạng xe', acgradedescription: 'Mô tả hạng xe',
  acocncode: 'Mã cấu hình tùy chọn', acocndescription: 'Mô tả cấu hình tùy chọn',
  acspecdescription: 'Mô tả phiên bản', acstdoptcode: 'Mã tùy chọn tiêu chuẩn', acstdoptdescription: 'Mô tả tùy chọn tiêu chuẩn',
  actualspec: 'Phiên bản thực tế', assemblystatus: 'Trạng thái lắp ráp', confirmstatus: 'Trạng thái xác nhận',
  atmvno: 'Số chứng từ vận chuyển', atmvtype: 'Loại vận chuyển', bankcodemonitor: 'Ngân hàng giám sát',
  bankguaranteeno: 'Số bảo lãnh ngân hàng', bankname: 'Tên ngân hàng',
  carcancelby: 'Người hủy xe', carcanceldate: 'Ngày hủy xe', carcancelremark: 'Lý do hủy xe', carcanceltype: 'Loại hủy xe',
  carqty: 'Số lượng xe', cildinvoiceno: 'Số hóa đơn bán xe', coconlycompleteddate: 'Ngày hoàn tất hồ sơ xuất xưởng',
  colorcoderoot: 'Mã màu gốc', colorname: 'Tên màu xe', coyear: 'Năm sản xuất',
  ctdcddealercontractnouser: 'Số hợp đồng đại lý', ctplcreatedby: 'Người lập phiếu vận chuyển',
  ctplcreateddate: 'Ngày lập phiếu vận chuyển', ctplportcode: 'Cảng nhập khẩu',
  ctplshippingdatestart: 'Ngày khởi hành tàu', ctplshippingdateend: 'Ngày tàu cập cảng',
  ctplshippingdateendexpected: 'Ngày dự kiến cập cảng', customsclearancedate: 'Ngày thông quan hải quan',
  cdoddeliveryenddate: 'Ngày hoàn tất giao xe', cdoddeliveryenddate1: 'Ngày hoàn tất giao xe đợt 1', cdoddeliveryenddate2: 'Ngày hoàn tất giao xe đợt 2',
  cdoddeliveryoutdate: 'Ngày xuất kho giao xe', cdoddeliveryoutdate1: 'Ngày xuất kho đợt 1',
  cdoddeliverystartdate: 'Ngày bắt đầu giao xe', cdoddeliverystartdate1: 'Ngày bắt đầu giao xe đợt 1',
  cdodstoragecode: 'Kho xuất xe', cdodstoragecode1: 'Kho xuất xe đợt 1',
  cdoexpecteddatedf: 'Ngày giao dự kiến mặc định', cdoexpecteddatepm: 'Ngày giao dự kiến thanh toán',
  areacodecus: 'Mã khu vực khách hàng', areanamecus: 'Khu vực khách hàng',
  areacodedealer: 'Mã khu vực đại lý', areanamedealer: 'Khu vực đại lý',
  changeby: 'Người thay đổi', changedate: 'Ngày thay đổi',
}

/** Từ điển từ đơn (dịch từng thành phần của tên trường theo camelCase & chuỗi viết liền) */
const VI_WORDS = {
  dealer: 'đại lý', model: 'dòng xe', spec: 'phiên bản', color: 'màu', car: 'xe', vin: 'số khung', delivery: 'giao xe',
  order: 'đơn hàng', sales: 'bán hàng', sale: 'bán hàng', deal: 'hợp đồng bán lẻ', invoice: 'hóa đơn', guarantee: 'bảo lãnh',
  payment: 'thanh toán', pay: 'thanh toán', bank: 'ngân hàng', storage: 'kho', transporter: 'đơn vị vận tải',
  transport: 'vận tải', transp: 'vận tải', req: 'yêu cầu', request: 'yêu cầu', retrieve: 'thu hồi', create: 'tạo', created: 'tạo',
  update: 'cập nhật', updated: 'cập nhật', approve: 'duyệt', approved: 'duyệt', cancel: 'hủy', cancelled: 'hủy', reject: 'từ chối',
  customer: 'khách hàng', contract: 'hợp đồng', declaration: 'tờ khai', plan: 'kế hoạch', retail: 'bán lẻ', province: 'tỉnh/thành',
  district: 'quận/huyện', zone: 'vùng', area: 'khu vực', staff: 'nhân viên', amount: 'số tiền', price: 'giá', qty: 'số lượng',
  quantity: 'số lượng', total: 'tổng', flag: 'đã', active: 'hoạt động', status: 'trạng thái', type: 'loại', name: 'tên',
  code: 'mã', no: 'số', number: 'số', date: 'ngày', time: 'thời gian', datetime: 'thời điểm', dtime: 'thời điểm', by: 'người',
  from: 'từ', to: 'đến', start: 'bắt đầu', end: 'kết thúc', expected: 'dự kiến', actual: 'thực tế', remark: 'ghi chú',
  reason: 'lý do', note: 'ghi chú', first: 'đầu', last: 'cuối', current: 'hiện tại', init: 'ban đầu', id: 'mã', key: 'khóa',
  org: 'đơn vị', log: 'nhật ký', user: 'người dùng', group: 'nhóm', object: 'đối tượng', phone: 'điện thoại', address: 'địa chỉ',
  email: 'thư điện tử', tax: 'thuế', vat: 'thuế GTGT', term: 'kỳ hạn', day: 'ngày', days: 'số ngày', month: 'tháng', year: 'năm', report: 'báo cáo',
  rpt: 'báo cáo', pivot: 'tổng hợp', detail: 'chi tiết', details: 'chi tiết', list: 'danh sách', ref: 'tham chiếu',
  engine: 'số máy', plate: 'biển số', driver: 'lái xe', test: 'thử', visit: 'thăm', insurance: 'bảo hiểm', ins: 'bảo hiểm',
  company: 'công ty', loan: 'vay', mortage: 'thế chấp', mortgage: 'thế chấp', document: 'giấy tờ', doc: 'giấy tờ',
  profile: 'hồ sơ', quota: 'hạn mức', policy: 'chính sách', discount: 'chiết khấu', fee: 'phí', money: 'tiền', income: 'thu',
  salesman: 'tư vấn bán hàng', sm: 'tư vấn bán hàng', input: 'nhập', output: 'xuất', out: 'xuất', in: 'nhập', only: 'chỉ', shortage: 'thiếu', wh: 'kho', data: 'dữ liệu',
  page: 'trang', index: 'chỉ số', size: 'kích thước', packing: 'đóng gói', shipping: 'vận chuyển', port: 'cảng', country: 'quốc gia',
  currency: 'tiền tệ', branch: 'chi nhánh', department: 'phòng ban', position: 'chức vụ', certificate: 'chứng chỉ',
  training: 'đào tạo', param: 'tham số', device: 'thiết bị', insp: 'kiểm tra', pdi: 'kiểm tra giao xe', rearrange: 'điều chuyển', cb: 'đóng thùng',
  tcg: 'nhà máy', htc: 'tổng công ty', htv: 'tổng công ty', dl: 'đại lý', dlr: 'đại lý', hq: 'trụ sở', md: 'đại lý', nb: 'nội bộ', th: 'thu hồi', dt: 'đóng thùng',
  issue: 'phát hành', retrieveinv: 'thu hồi', paid: 'đã thanh toán', unpaid: 'chưa thanh toán', penalty: 'phạt', delay: 'chậm',
  interest: 'lãi', rate: 'tỷ lệ', balance: 'số dư', stock: 'tồn kho', inventory: 'tồn kho', min: 'tối thiểu', max: 'tối đa',
  seq: 'thứ tự', sort: 'sắp xếp', level: 'cấp', is: '', has: '', lu: 'cập nhật cuối', network: 'mạng lưới',
  unit: 'đơn vị', value: 'giá trị', duty: 'nghĩa vụ', ext: 'ngoại thất', int: 'nội thất', vn: 'tiếng Việt',
  map: 'gán', description: 'mô tả', desc: 'mô tả', grade: 'hạng', std: 'tiêu chuẩn', opt: 'tùy chọn', ocn: 'cấu hình',
  confirm: 'xác nhận', assembly: 'lắp ráp', completed: 'hoàn tất', complete: 'hoàn tất', customs: 'hải quan', clearance: 'thông quan',
  monitor: 'giám sát', root: 'gốc', change: 'thay đổi', production: 'sản xuất', remain: 'còn lại', remaining: 'còn lại',
  debt: 'công nợ', debit: 'nợ', credit: 'có', sum: 'tổng', count: 'số lượng', percent: 'phần trăm', pct: 'tỷ lệ',
  target: 'mục tiêu', kpi: 'chỉ tiêu', score: 'điểm', rating: 'đánh giá', point: 'điểm', points: 'điểm',
  week: 'tuần', quarter: 'quý', period: 'kỳ', due: 'đến hạn', overdue: 'quá hạn', late: 'trễ hạn',
  warehouse: 'kho', depot: 'bãi xe', showroom: 'cửa hàng', workshop: 'xưởng', service: 'dịch vụ', warranty: 'bảo hành',
  buyer: 'người mua', seller: 'người bán', owner: 'chủ xe', contact: 'liên hệ', mobile: 'di động',
  gps: 'định vị', lat: 'vĩ độ', lng: 'kinh độ', location: 'vị trí', place: 'địa điểm', city: 'thành phố',
  sign: 'ký', signed: 'đã ký', send: 'gửi', sent: 'đã gửi', receive: 'nhận', received: 'đã nhận',
  check: 'kiểm tra', checked: 'đã kiểm tra', verify: 'xác thực', verified: 'đã xác thực',
  open: 'mở', close: 'đóng', closed: 'đã đóng', lock: 'khóa', locked: 'đã khóa',
  old: 'cũ', new: 'mới', prev: 'trước', next: 'tiếp theo', other: 'khác', all: 'tất cả',
  cus: 'khách hàng', grt: 'bảo lãnh', pmt: 'thanh toán', ord: 'đơn hàng', ctr: 'hợp đồng', inv: 'hóa đơn',
  so: 'đơn hàng', do: 'lệnh xuất', pl: 'bảng kê', bl: 'bảo lãnh', hd: 'hợp đồng', kh: 'khách hàng',
}
const VI_SORTED_KEYS = Object.keys(VI_WORDS).filter(k => k.length >= 2).sort((a, b) => b.length - a.length)
const SQL_ALIAS_PREFIXES = ['ctdcd', 'osod', 'cdod', 'pmgd', 'ctpl', 'cild', 'oso', 'cdo', 'pmg', 'col', 'mst', 'dlr', 'rpt', 'cc', 'cv', 'ac']

function splitConcatenatedLower(word) {
  let s = word
  // Strip known SQL table alias prefix when followed by recognizable words
  for (const pref of SQL_ALIAS_PREFIXES) {
    if (s.length > pref.length + 3 && s.startsWith(pref)) {
      const rest = s.slice(pref.length)
      if (VI_SORTED_KEYS.some(k => rest.startsWith(k))) {
        s = rest
        break
      }
    }
  }
  const out = []
  let i = 0
  while (i < s.length) {
    let matched = ''
    for (const k of VI_SORTED_KEYS) {
      if (s.startsWith(k, i)) {
        matched = k
        break
      }
    }
    if (matched) {
      out.push(matched)
      i += matched.length
    } else {
      // Skip stray single digits/letters from legacy SQL suffixes (e.g., ...date1)
      if (/[0-9]/.test(s[i])) {
        let num = ''
        while (i < s.length && /[0-9]/.test(s[i])) { num += s[i]; i++ }
        out.push(num)
      } else {
        i += 1
      }
    }
  }
  return out
}

/** Danh từ trung tâm: nếu đứng cuối tên trường sẽ được đưa lên đầu (Dealer Code → Mã đại lý) */
const VI_HEAD = new Set(['code', 'no', 'number', 'date', 'name', 'status', 'type', 'amount', 'qty', 'quantity', 'price', 'value', 'remark', 'by', 'datetime', 'dtime', 'time', 'id', 'reason', 'note', 'description', 'desc', 'days', 'month', 'year'])

export function viFieldLabel(key) {
  if (key === null || key === undefined) return ''
  const raw = String(key).trim()
  if (!raw) return ''
  // Nhãn đã có dấu/khoảng trắng tiếng Việt → giữ nguyên
  if (/[\sÀ-ỹ]/.test(raw)) return raw
  const norm = raw.toLowerCase().replace(/[^a-z0-9]/g, '')
  if (VI_EXACT[norm]) return VI_EXACT[norm]
  let tokens = raw
    .replace(/DTime/g, 'DateTime')
    .replace(/([a-z0-9])([A-Z])/g, '$1 $2')
    .replace(/([A-Z]+)([A-Z][a-z])/g, '$1 $2')
    .split(/[\s_\-]+/).filter(Boolean).map(t => t.toLowerCase())
  if (tokens.length === 0) return 'Thông tin'

  // Tách tiếp các chuỗi viết liền không viết hoa (vd: ccdealercode, osodapproveddate, dutydaysdeliveryenddate)
  const expanded = []
  for (const tok of tokens) {
    if (VI_WORDS[tok] !== undefined) {
      expanded.push(tok)
    } else if (/^[a-z0-9]{4,}$/.test(tok)) {
      const sub = splitConcatenatedLower(tok)
      if (sub.length > 0) expanded.push(...sub)
    }
  }
  tokens = expanded.length > 0 ? expanded : tokens

  let range = ''
  const lastTok = tokens[tokens.length - 1]
  if (tokens.length > 1 && (lastTok === 'from' || lastTok === 'to')) {
    range = lastTok === 'from' ? ' (từ)' : ' (đến)'
    tokens = tokens.slice(0, -1)
  } else if (tokens.length > 1 && (tokens[0] === 'from' || tokens[0] === 'to')) {
    range = tokens[0] === 'from' ? ' (từ)' : ' (đến)'
    tokens = tokens.slice(1)
  }
  const tr = (t) => {
    if (VI_WORDS[t] !== undefined) return VI_WORDS[t]
    if (/^[0-9]+$/.test(t)) return t
    return ''
  }
  let parts
  const last = tokens[tokens.length - 1]
  if (tokens.length > 1 && VI_HEAD.has(last)) {
    parts = [tr(last), ...tokens.slice(0, -1).map(tr)]
  } else {
    parts = tokens.map(tr)
  }
  // Loại bỏ từ trùng liền kề (vd: "mã mã đại lý")
  const dedup = []
  for (const p of parts.filter(Boolean)) {
    if (dedup[dedup.length - 1] !== p) dedup.push(p)
  }
  const s = dedup.join(' ').trim()
  if (!s) return 'Thông tin chi tiết'
  return s.charAt(0).toUpperCase() + s.slice(1) + range
}

/** Định dạng giá trị ô dữ liệu báo cáo sang tiếng Việt thân thiện (trạng thái, cờ Có/Không, ngày tháng, tiền tệ) */
export function viCellValue(colKey, rawVal) {
  if (rawVal === null || rawVal === undefined || rawVal === '') return '—'
  const k = String(colKey || '').toLowerCase()
  if (typeof rawVal === 'boolean') return rawVal ? 'Có' : 'Không'
  const s = String(rawVal).trim()
  if (!s) return '—'
  if (/flag|is[a-z]/.test(k)) {
    if (s === '1' || s.toUpperCase() === 'Y' || s.toLowerCase() === 'true') return 'Có'
    if (s === '0' || s.toUpperCase() === 'N' || s.toLowerCase() === 'false') return 'Không'
  }
  if (/status/.test(k)) return String(viStatus(s))
  if (/^\d{4}-\d{2}-\d{2}T/.test(s)) {
    const d = new Date(s)
    if (!Number.isNaN(d.getTime())) {
      const dd = String(d.getDate()).padStart(2, '0')
      const mm = String(d.getMonth() + 1).padStart(2, '0')
      return `${dd}/${mm}/${d.getFullYear()}`
    }
  }
  if (typeof rawVal === 'number' && /price|value|amount|money|total|debt|fee|phaithu/.test(k)) {
    return rawVal.toLocaleString('vi-VN')
  }
  return s
}

/** Nhãn nút thao tác tiếng Việt */
export const VI_ACTION_LABELS = {
  approve: 'Duyệt', approve1: 'Duyệt cấp 1', approve2: 'Duyệt cấp 2', reject: 'Từ chối', cancel: 'Hủy',
  finish: 'Hoàn tất', release: 'Phát hành', revoke: 'Thu hồi', delete: 'Xóa', issue: 'Phát hành', retrieve: 'Thu hồi',
  cancel1: 'Hủy cấp 1', cancel2: 'Hủy cấp 2', confirm: 'Xác nhận', submit: 'Gửi duyệt', close: 'Đóng',
}
export function viActionLabel(act) {
  const k = String(act ?? '').trim()
  return VI_ACTION_LABELS[k] || VI_ACTION_LABELS[k.toLowerCase()] || viFieldLabel(k)
}

/** Huy hiệu trạng thái tiếng Việt */
export const VI_STATUS_LABELS = {
  P: 'Nháp', DRAFT: 'Nháp', N: 'Mới tạo', A: 'Đã duyệt', APPROVED: 'Đã duyệt', A1: 'Đã duyệt cấp 1', A2: 'Đã duyệt cấp 2',
  FNS: 'Hoàn tất', FINISHED: 'Hoàn tất', C: 'Đã hủy', CANCELLED: 'Đã hủy', CANCELED: 'Đã hủy', R: 'Từ chối', REJECTED: 'Từ chối',
}
export function viStatus(v) {
  if (v === null || v === undefined || v === '') return v
  const s = String(v).trim()
  return VI_STATUS_LABELS[s] || VI_STATUS_LABELS[s.toUpperCase()] || s
}

const DETAIL_VIN_FIELDS = [
  { name: 'vin', label: 'Số VIN', type: 'text', required: true },
  { name: 'carId', label: 'Mã xe', type: 'text' },
  { name: 'modelCode', label: 'Mã dòng xe', type: 'text' },
  { name: 'specCode', label: 'Mã phiên bản', type: 'text' },
  { name: 'colorCode', label: 'Mã màu', type: 'text' },
  { name: 'price', label: 'Giá', type: 'number' },
  { name: 'remark', label: 'Ghi chú', type: 'text' },
]

;(function applyP08Patch() {
  // 1) Sửa khóa chính backend cho 5 phân hệ (+ Hóa đơn TCG) đang sai keyParam
  const KEY_FIX = {
    'sto-rearrange-cbs': 'stoRearCBNo',
    'sto-transp-req-dts': 'transpReqNo',
    'sto-transp-req-nbs': 'transpReqNo',
    'sto-transp-req-ths': 'transpReqNo',
    'car-doc-req-tcg': 'drtcgListCode',
    'vat-tcg-invoices': 'tcgInvoiceCode',
  }
  // 2) 24 màn chứng từ Master-Detail ban giao: nhập Details[] / Cars[]
  const DETAIL_IDS = new Set([
    'sto-car-retrieves', 'sto-transp-req-ths', 'sto-transp-req-nbs', 'sto-transp-req-dts',
    'sto-storage-rearranges', 'sto-cb-reqs', 'vat-tcg-invoices', 'pmt-grt-claims',
    'car-doc-req-tcg', 'car-invoice-lists', 'car-test-cars', 'car-transport-minutes',
    'config-mapvin-car-input', 'pmt-grt-claim-exts', 'req-payment-discounts', 'dlr-pdi-requests',
    'sto-rearrange-cbs', 'ord-performance-invoices', 'ord-order-plan-htmvs',
    'rd-req-invoices', 'rd-req-redeems', 'mms-qc-doc-reqs',
    'dlr-contracts', 'dlr-contract-cancels',
  ])
  const CARS_DETAIL_IDS = new Set(['dlr-contracts', 'dlr-contract-cancels'])
  const WRAP_ARRAY_IDS = new Set(['spl-sp-support-retails'])
  for (const m of CATALOG_REGISTRY) {
    if (KEY_FIX[m.id]) m.keyParam = KEY_FIX[m.id]
    if (!Array.isArray(m.actions)) m.actions = []
    if (!Array.isArray(m.filters)) m.filters = []
    if (!Array.isArray(m.fields)) m.fields = []
    if (DETAIL_IDS.has(m.id)) {
      m.hasDetails = true
      m.detailKey = CARS_DETAIL_IDS.has(m.id) ? 'cars' : 'details'
      m.detailFields = DETAIL_VIN_FIELDS.map(f => ({ ...f }))
    }
    if (WRAP_ARRAY_IDS.has(m.id)) {
      m.wrapAsArray = true
    }
    // Việt hóa 100% nhãn bộ lọc + cột
    for (const fl of m.filters) {
      if (!fl.label || fl.label === fl.name || /^[A-Za-z0-9_]+$/.test(fl.label)) fl.label = viFieldLabel(fl.name)
    }
    for (const f of m.fields) {
      if (!f.label || f.label === f.name || /^[A-Za-z0-9_]+$/.test(f.label)) f.label = viFieldLabel(f.name)
    }
  }
  // 3) Khôi phục nút thao tác
  const inv = CATALOG_REGISTRY.find(x => x.id === 'vat-tcg-invoices')
  if (inv) {
    inv.actions = ['release', 'revoke']
    inv.canDelete = false // không cho xóa trực tiếp hóa đơn đã phát hành; dùng Thu hồi
    inv.actionApi = { release: 'issue', revoke: 'retrieve' }
  }
  const ret = CATALOG_REGISTRY.find(x => x.id === 'sto-car-retrieves')
  if (ret) {
    ret.actions = ['approve', 'reject']
    ret.actionApi = { reject: 'approve?reject=true' }
  }
})()
