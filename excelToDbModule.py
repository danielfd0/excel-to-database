import pandas as pd
import sqlite3

def excelToDB(excelPath, dbPath):
	def pandas_type_to_sqlite(dtype):
		if 'int' in str(dtype):
			return 'INTEGER'
		elif 'float' in str(dtype):
			return 'REAL'
		elif 'datetime' in str(dtype):
			return 'TEXT'
		else:
			return 'TEXT'

	con=None;
	try:
		con=sqlite3.connect(dbPath)
		cursor=con.cursor()

		sheets=pd.read_excel(excelPath, sheet_name=None)

		for sheet_name, df in sheets.items():
			columns=[]
			for col in df.columns:
				sqlite_type=pandas_type_to_sqlite(df[col].dtype)
				columns.append(f'"{col}" {sqlite_type}')

			create_query=f"""
			CREATE TABLE IF NOT EXISTS {sheet_name}(
				id INTEGER PRIMARY KEY AUTOINCREMENT,
				{', '.join(columns)}
			);
			"""
			cursor.execute(create_query)
			df.to_sql(sheet_name, con, if_exists='append', index=False)

		con.commit()
		return "Succeeded";

	except Exception as e:
		return f"Error: {str(e)}"

	finally:
			if con is not None:
				con.close();
