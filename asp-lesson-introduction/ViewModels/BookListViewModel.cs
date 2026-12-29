using asp_lesson_introduction.Dtos;
using asp_lesson_introduction.Models;

namespace asp_lesson_introduction.ViewModels;

public record BookListViewModel(List<BookDto> Books, string? Author);