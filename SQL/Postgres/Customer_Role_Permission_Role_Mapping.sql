SELECT 
  CR."Id", 
  CR."Name" AS "Role Name", 
  CUST."FirstName" || ' ' || CUST."FirstName" AS "Full Name", 
  CUST."Username", 
  CR."TaxDisplayType", 
  CR."Active", 
  CR."IsSystemRole", 
  CR."SystemName", 
  CR."OrderTotalMinimum", 
  CR."OrderTotalMaximum"
FROM public."CustomerRole" CR
INNER JOIN public."CustomerRoleMapping" CRM ON CRM."CustomerRoleId" = CR."Id"
INNER JOIN public."Customer" CUST ON CRM."CustomerId" = CUST."Id"
INNER JOIN public."PermissionRoleMapping" PRM ON PRM."CustomerRoleId" = CR."Id"
INNER JOIN public."PermissionRecord" PR ON PRM."PermissionRecordId" = PR."Id"