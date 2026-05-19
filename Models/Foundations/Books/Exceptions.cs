using System;

namespace BookStore.Api.Models.Foundations.Books.Exceptions
{
	public class NullBookException : Exception
	{
		public NullBookException()
			: base(message: "Book is null.")
		{ }
	}

	public class InvalidBookException : Exception
	{
		public InvalidBookException()
			: base(message: "Invalid book. Please correct the errors and try again.")
		{ }

		public System.Collections.IDictionary Data => base.Data;

		public void UpsertDataList(string key, string ValueTask)
		{
			if (Data.Contains(key))
			{
				Data[key] = ValueTask;
			}
			else
			{
				Data.Add(key, ValueTask);
			}
		}

		public void ThrowIfContainsErrors()
		{
			if (Data.Count > 0)
			{
				throw this;
			}
		}
	}

	public class BookValidationException : Exception
	{
		public BookValidationException(Exception innerException)
			: base(message: "Book validation error occurred, fix the errors and try again.",
				  innerException)
		{ }
	}

	public class BookDependencyValidationException : Exception
	{
		public BookDependencyValidationException(Exception innerException)
			: base(message: "Book dependency validation error occurred, fix the errors and try again.",
				  innerException)
		{ }
	}

	public class InvalidBookReferenceException : Exception
	{
		public InvalidBookReferenceException(Exception innerException)
			: base(message: "Invalid book reference error occurred.",
				  innerException)
		{ }
	}

	public class AlreadyExistsBookException : Exception
	{
		public AlreadyExistsBookException(Exception innerException)
			: base(message: "Book already exists.",
				  innerException)
		{ }
	}

	public class BookDependencyException : Exception
	{
		public BookDependencyException(Exception innerException)
			: base(message: "Book dependency error occurred, contact support.",
				  innerException)
		{ }
	}

	public class FailedBookServiceException : Exception
	{
		public FailedBookServiceException(Exception innerException)
			: base(message: "Failed book service error occurred, contact support.",
				  innerException)
		{ }
	}

	public class BookServiceException : Exception
	{
		public BookServiceException(Exception innerException)
			: base(message: "Book service error occurred, contact support.",
				  innerException)
		{ }
	}
}