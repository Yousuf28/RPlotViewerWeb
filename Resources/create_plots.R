# create_plots.R
# This script creates ggplot2 plots and saves them as PNG files

# Load required library
library(ggplot2)

# Get command line arguments
args <- commandArgs(trailingOnly = TRUE)

# Check if arguments are provided
if (length(args) != 2) {
  stop("Usage: Rscript create_plots.R <plot_type> <output_file_path>", call. = FALSE)
}

plot_type <- args[1]
output_file <- args[2]

cat("Creating plot type:", plot_type, "\n")
cat("Output file:", output_file, "\n")

# Create the plot based on plot type
if (plot_type == "bar") {
  # Bar chart - Count of Vehicles by Class
  p <- ggplot(data = mpg, aes(x = class, fill = class)) +
    geom_bar() +
    labs(title = "Count of Vehicles by Class",
         x = "Vehicle Class",
         y = "Count") +
    theme_minimal() +
    theme(legend.position = "none")

} else if (plot_type == "boxplot") {
  # Boxplot - Highway MPG by Vehicle Class
  p <- ggplot(data = mpg, aes(x = class, y = hwy, fill = class)) +
    geom_boxplot() +
    labs(title = "Highway MPG by Vehicle Class",
         x = "Vehicle Class",
         y = "Highway MPG") +
    theme_minimal() +
    theme(axis.text.x = element_text(angle = 45, hjust = 1),
          legend.position = "none")

} else {
  stop(paste("Unknown plot type:", plot_type), call. = FALSE)
}

# Save the plot to PNG file
# Using higher resolution for better quality
ggsave(
  filename = output_file,
  plot = p,
  width = 10,
  height = 6,
  dpi = 150,
  bg = "white"
)

cat("Plot saved successfully to:", output_file, "\n")
