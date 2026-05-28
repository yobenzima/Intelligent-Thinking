SELECT C."Name", C."ISO", C."A3", C."A2", C."DialingCodes", PR."Id", PR."CountryId", PR."Code", PR."Name"
	FROM public."Province" PR INNER JOIN public."Country" C ON C."Id" = PR."CountryId";