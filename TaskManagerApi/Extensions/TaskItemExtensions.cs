using System;
using System.Collections.Generic;
using System.Text;

using TaskManagerApi.Models;

namespace TaskManagerApi.Extensions;

public static class TaskItemExtensions
{
    public static IEnumerable<TaskItem> FilterByStatus(
        this IEnumerable<TaskItem> tasks,
        bool isCompleted)
    {
        return tasks.Where(t => t.IsCompleted == isCompleted);
    }

    public static IEnumerable<TaskItem> SortByPriorityDescending(
        this IEnumerable<TaskItem> tasks)
    {
        return tasks.OrderByDescending(t => t.Priority);
    }
}
